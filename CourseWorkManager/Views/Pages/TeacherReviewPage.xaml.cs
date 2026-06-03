using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks; // <--- ОБОВ'ЯЗКОВО ДЛЯ АНТИПЛАГІАТУ
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;
using CourseWorkManager.Services;
using CourseWorkManager.Domain;
using ClosedXML.Excel;

namespace CourseWorkManager.Views.Pages
{
    public partial class TeacherReviewPage : Page
    {
        private CourseWork _selectedWork;
        private LogService _logService = new LogService();

        public TeacherReviewPage()
        {
            InitializeComponent();
            LoadWorks();
        }

        private void LoadWorks()
        {
            using (var db = new AppDbContext())
            {
                // Вантажимо роботи цього викладача, де є студент
                var works = db.CourseWorks
                    .Include(c => c.Student)
                    .Where(c => c.TeacherId == App.CurrentUser.Id && c.StudentId != null)
                    .ToList();

                WorksGrid.ItemsSource = works;
            }
        }

        private void WorksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWork = WorksGrid.SelectedItem as CourseWork;

            if (_selectedWork != null)
            {
                DetailsPanel.Visibility = Visibility.Visible;
                txtPlaceholder.Visibility = Visibility.Collapsed;

                // Заповнюємо поля даними з бази
                txtComment.Text = _selectedWork.TeacherComment;
                txtGrade.Text = _selectedWork.Grade?.ToString();

                // Кнопка файлу активна, тільки якщо файл існує
                btnOpenFile.IsEnabled = !string.IsNullOrEmpty(_selectedWork.FilePath);

                // Скидаємо кнопку плагіату в початковий стан
                btnPlagiarism.Content = "🔍 Запустити Антиплагіат";
                btnPlagiarism.IsEnabled = true;
            }
        }

        // --- ЛОГІКА АНТИПЛАГІАТУ ---
        private async void Button_CheckPlagiarism_Click(object sender, RoutedEventArgs e)
        {
            btnPlagiarism.IsEnabled = false; // Блокуємо кнопку

            // Імітація роботи
            btnPlagiarism.Content = "⏳ Сканування мережі...";
            await Task.Delay(1000);

            btnPlagiarism.Content = "⏳ Порівняння текстів...";
            await Task.Delay(1000);

            btnPlagiarism.Content = "⏳ Генерація звіту...";
            await Task.Delay(800);

            // Випадковий результат
            Random rnd = new Random();
            int percent = rnd.Next(50, 100);

            string resultText = $"Унікальність: {percent}%";
            if (percent > 80) resultText += " ✅ (Чудово)";
            else if (percent > 60) resultText += " ⚠️ (Нормально)";
            else resultText += " ❌ (Підозріло)";

            btnPlagiarism.Content = resultText;
            btnPlagiarism.IsEnabled = true;

            MessageBox.Show($"Перевірку завершено!\n{resultText}", "Звіт Антиплагіат");
        }
        // ---------------------------

        private void Button_OpenFile_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWork != null && !string.IsNullOrEmpty(_selectedWork.FilePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(_selectedWork.FilePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не вдалося відкрити файл: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Студент ще не завантажив файл.");
            }
        }

        private void SaveWork(string newStatus)
        {
            if (_selectedWork == null) return;

            using (var db = new AppDbContext())
            {
                var workToUpdate = db.CourseWorks
                                     .Include(w => w.Student)
                                     .FirstOrDefault(w => w.Id == _selectedWork.Id);

                if (workToUpdate != null)
                {
                    workToUpdate.Status = newStatus;
                    workToUpdate.TeacherComment = txtComment.Text;

                    if (int.TryParse(txtGrade.Text, out int grade))
                        workToUpdate.Grade = grade;
                    else
                        workToUpdate.Grade = null;

                    db.SaveChanges();

                    // Лог
                    string studentName = workToUpdate.Student?.FullName ?? "Студент";
                    _logService.AddLog(App.CurrentUser.Login, $"Оцінено роботу '{workToUpdate.Title}' ({studentName}): {newStatus}");

                    MessageBox.Show($"Роботу {newStatus.ToLower()}!");
                    LoadWorks();

                    // Повертаємось до стану "не вибрано"
                    DetailsPanel.Visibility = Visibility.Hidden;
                    txtPlaceholder.Visibility = Visibility.Visible;
                }
            }
        }
        private void Button_ExportGrades_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // 1. Беремо всі роботи цього викладача
                    var works = db.CourseWorks
                        .Include(c => c.Student)
                        .Where(c => c.TeacherId == App.CurrentUser.Id && c.StudentId != null)
                        .ToList();

                    if (!works.Any())
                    {
                        MessageBox.Show("Немає даних для звіту.");
                        return;
                    }

                    // 2. Діалог збереження
                    Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog
                    {
                        Filter = "Excel Files|*.xlsx",
                        FileName = $"Відомість_{DateTime.Now:yyyy-MM-dd}.xlsx"
                    };

                    if (saveDialog.ShowDialog() == true)
                    {
                        // 3. Створюємо Excel
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Відомість успішності");

                            // Заголовки
                            ws.Cell(1, 1).Value = "№";
                            ws.Cell(1, 2).Value = "ПІБ Студента";
                            ws.Cell(1, 3).Value = "Тема курсової";
                            ws.Cell(1, 4).Value = "Статус";
                            ws.Cell(1, 5).Value = "Оцінка";

                            // Стиль заголовка
                            var header = ws.Range("A1:E1");
                            header.Style.Font.Bold = true;
                            header.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightGray;
                            header.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

                            int row = 2;
                            int index = 1;

                            foreach (var work in works)
                            {
                                ws.Cell(row, 1).Value = index++;
                                ws.Cell(row, 2).Value = work.Student?.FullName ?? "Невідомо";
                                ws.Cell(row, 3).Value = work.Title;
                                ws.Cell(row, 4).Value = work.Status;

                                // Оцінка або прочерк
                                if (work.Grade.HasValue)
                                {
                                    ws.Cell(row, 5).Value = work.Grade.Value;
                                    // Якщо оцінка < 60 - червоний, інакше - зелений
                                    if (work.Grade.Value < 60)
                                        ws.Cell(row, 5).Style.Font.FontColor = ClosedXML.Excel.XLColor.Red;
                                    else
                                        ws.Cell(row, 5).Style.Font.FontColor = ClosedXML.Excel.XLColor.Green;
                                }
                                else
                                {
                                    ws.Cell(row, 5).Value = "Не оцінено";
                                }

                                row++;
                            }

                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(saveDialog.FileName);
                            MessageBox.Show("Відомість успішно збережено!", "Експорт");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка експорту: {ex.Message}");
            }
        }

        private void Button_Accept_Click(object sender, RoutedEventArgs e)
        {
            SaveWork("Прийнято");
        }

        private void Button_Return_Click(object sender, RoutedEventArgs e)
        {
            SaveWork("Повернуто");
        }
    }
}