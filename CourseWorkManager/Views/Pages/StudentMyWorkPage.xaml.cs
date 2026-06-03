using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
// Чітко розділяємо кольори для інтерфейсу і для PDF
using WpfMedia = System.Windows.Media;
using Microsoft.Win32;
using CourseWorkManager.Database;

// Підключаємо QuestPDF зручно
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CourseWorkManager.Views.Pages
{
    public partial class StudentMyWorkPage : Page
    {
        private CourseWorkManager.Domain.CourseWork _currentWork;
        private readonly int _studentId = App.CurrentUser.Id;

        public StudentMyWorkPage()
        {
            InitializeComponent();
            LoadWorkData();
        }

        // --- ЗАВАНТАЖЕННЯ ДАНИХ (БЕЗ ЗМІН) ---
        private void LoadWorkData()
        {
            using (var db = new AppDbContext())
            {
                _currentWork = db.CourseWorks.FirstOrDefault(cw => cw.StudentId == _studentId);

                if (_currentWork == null)
                {
                    txtTopicTitle.Text = "Тема не обрана";
                    ActionsPanel.Visibility = Visibility.Collapsed;
                    return;
                }

                txtTopicTitle.Text = _currentWork.Title;

                var teacher = db.Users.FirstOrDefault(u => u.Id == _currentWork.TeacherId);
                txtTeacherName.Text = teacher != null ? $"Науковий керівник: {teacher.FullName}" : "Керівник не призначений";

                txtDeadlineInfo.Text = _currentWork.Deadline.HasValue ? _currentWork.Deadline.Value.ToString("dd.MM.yyyy") : "Не встановлено";

                LoadFiles(_currentWork.FilePath);

                if (!string.IsNullOrWhiteSpace(_currentWork.TeacherComment))
                {
                    txtTeacherComment.Text = _currentWork.TeacherComment;
                    txtTeacherComment.FontStyle = FontStyles.Normal;
                }

                UpdateStatusUI(_currentWork.Status, _currentWork.Grade ?? 0, _currentWork.SubmissionDate);
            }
        }

        // --- ІНТЕРФЕЙС (WPF) ---
        private void UpdateStatusUI(string status, int grade, DateTime? submissionDate)
        {
            // Використовуємо WpfMedia, щоб не плутати з PDF кольорами
            var greenColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#2E7D32");
            var greenBgColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#E8F5E9");
            var yellowColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#EF6C00");
            var yellowBgColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#FFF3E0");
            var blueColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#1565C0");
            var blueBgColor = (WpfMedia.Color)WpfMedia.ColorConverter.ConvertFromString("#E3F2FD");

            // Пензлі для інтерфейсу
            var greenText = new WpfMedia.SolidColorBrush(greenColor);
            var greenBg = new WpfMedia.SolidColorBrush(greenBgColor);
            var yellowText = new WpfMedia.SolidColorBrush(yellowColor);
            var yellowBg = new WpfMedia.SolidColorBrush(yellowBgColor);
            var blueText = new WpfMedia.SolidColorBrush(blueColor);
            var blueBg = new WpfMedia.SolidColorBrush(blueBgColor);

            if (grade > 0)
            {
                GradeProgressBar.Value = grade;
                txtGrade.Text = grade.ToString();
                txtGrade.Foreground = greenText;
            }
            else
            {
                GradeProgressBar.Value = 0;
                txtGrade.Text = "--";
                txtGrade.Foreground = WpfMedia.Brushes.Gray;
            }

            // Показуємо кнопку тільки якщо є оцінка
            btnDownloadReview.Visibility = (grade > 0 || status == "Оцінено") ? Visibility.Visible : Visibility.Collapsed;

            // Блокування кнопок
            bool isLocked = (status == "Оцінено" || status == "На перевірці" || status == "Прийнято" || grade > 0);
            ActionsPanel.Visibility = isLocked ? Visibility.Collapsed : Visibility.Visible;
            LockedBadge.Visibility = isLocked ? Visibility.Visible : Visibility.Collapsed;
            btnSubmit.IsEnabled = !isLocked && UploadedFilesList.ItemsSource != null;

            // Банер статусу
            if (status == "Оцінено" || status == "Прийнято" || grade > 0)
                SetBanner(greenBg, greenText, "ОЦІНЕНО", MaterialDesignThemes.Wpf.PackIconKind.CheckDecagram);
            else if (status == "На перевірці")
                SetBanner(yellowBg, yellowText, "НА ПЕРЕВІРЦІ", MaterialDesignThemes.Wpf.PackIconKind.ClockCheckOutline);
            else
                SetBanner(blueBg, blueText, "В РОБОТІ (ЧЕРНЕТКА)", MaterialDesignThemes.Wpf.PackIconKind.Pencil);

            // Дата здачі
            PanelSubmissionDate.Visibility = submissionDate.HasValue ? Visibility.Visible : Visibility.Collapsed;
            if (submissionDate.HasValue)
                txtSubmissionDate.Text = $"Здано: {submissionDate:dd.MM.yyyy HH:mm}";
        }

        private void SetBanner(WpfMedia.Brush bg, WpfMedia.Brush fg, string text, MaterialDesignThemes.Wpf.PackIconKind icon)
        {
            StatusBanner.Background = bg;
            StatusBanner.BorderBrush = fg;
            txtStatusTitle.Text = text;
            txtStatusTitle.Foreground = fg;
            StatusIcon.Kind = icon;
            StatusIcon.Foreground = fg;
            IconDate.Foreground = fg;
            txtSubmissionDate.Foreground = fg;
        }

        // --- РОБОТА З ФАЙЛАМИ ---
        private void LoadFiles(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                txtNoFiles.Visibility = Visibility.Visible;
                UploadedFilesList.ItemsSource = null;
                return;
            }

            var files = Directory.GetFiles(path).Select(f => new { FileName = Path.GetFileName(f) }).ToList();
            txtNoFiles.Visibility = files.Any() ? Visibility.Collapsed : Visibility.Visible;
            UploadedFilesList.ItemsSource = files.Any() ? files : null;
        }

        private void BtnUpload_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Multiselect = true };
            if (dlg.ShowDialog() == true)
            {
                string destFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CourseWorks", _currentWork.Id.ToString());
                if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

                foreach (string file in dlg.FileNames)
                {
                    File.Copy(file, Path.Combine(destFolder, Path.GetFileName(file)), true);
                }

                using (var db = new AppDbContext())
                {
                    var work = db.CourseWorks.FirstOrDefault(w => w.Id == _currentWork.Id);
                    if (work != null) { work.FilePath = destFolder; db.SaveChanges(); }
                }
                LoadWorkData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Видалити всі файли?", "Очищення", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                if (!string.IsNullOrEmpty(_currentWork.FilePath) && Directory.Exists(_currentWork.FilePath))
                {
                    foreach (FileInfo file in new DirectoryInfo(_currentWork.FilePath).GetFiles()) file.Delete();
                }
                LoadWorkData();
            }
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Здати роботу на перевірку? Зміни будуть заблоковані.", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var work = db.CourseWorks.FirstOrDefault(w => w.Id == _currentWork.Id);
                    if (work != null)
                    {
                        work.Status = "На перевірці";
                        work.SubmissionDate = DateTime.Now;
                        db.SaveChanges();
                    }
                }
                LoadWorkData();
                MessageBox.Show("Роботу успішно надіслано!", "Успіх");
            }
        }

        // --- ГЕНЕРАЦІЯ PDF (QUESTPDF) ---
        private void BtnDownloadReview_Click(object sender, RoutedEventArgs e)
        {
            if (_currentWork == null || _currentWork.Grade == null) return;

            SaveFileDialog dlg = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"Висновок_{_currentWork.Title}.pdf" };

            if (dlg.ShowDialog() == true)
            {
                GenerateReviewPdf(dlg.FileName);
            }
        }

        private void GenerateReviewPdf(string filePath)
        {
            try
            {
                // Дані для звіту
                string studentName = App.CurrentUser?.FullName ?? "Невідомий студент";
                string teacherName = txtTeacherName.Text.Replace("Науковий керівник: ", "");
                int grade = _currentWork.Grade ?? 0;

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        // Налаштування сторінки
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre); // Відступи 2 см
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial")); // Шрифт Arial

                        page.Content().Column(column =>
                        {
                            // 1. ЗАГОЛОВОК
                            column.Item().Text("ВИСНОВОК").SemiBold().FontSize(16).AlignCenter();
                            column.Item().Text("керівника практики від закладу вищої освіти").FontSize(12).AlignCenter();
                            column.Item().PaddingBottom(20);

                            // 2. ІНФОРМАЦІЯ ПРО СТУДЕНТА
                            column.Item().Text(text =>
                            {
                                text.Span("Здобувач освіти: ");
                                text.Span(studentName).SemiBold();
                            });
                            column.Item().Text(text =>
                            {
                                text.Span("Тема роботи: ");
                                text.Span($"«{_currentWork.Title}»").SemiBold();
                            });
                            column.Item().Text(text =>
                            {
                                text.Span("Керівник: ");
                                text.Span(teacherName).SemiBold();
                            });
                            column.Item().PaddingBottom(20);

                            // 3. ТАБЛИЦЯ ОЦІНОК
                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                // Шапка
                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Бали (100)");
                                    header.Cell().Element(CellStyle).Text("ECTS");
                                    header.Cell().Element(CellStyle).Text("Нац. шкала");
                                });

                                // Дані
                                table.Cell().Element(CellStyle).Text(grade.ToString());
                                table.Cell().Element(CellStyle).Text(GetECTS(grade));
                                table.Cell().Element(CellStyle).Text(GetNationalScale(grade));
                            });

                            column.Item().PaddingTop(30);

                            // 4. ПІДПИС
                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text(t =>
                                {
                                    t.Span("Керівник роботи: ___________________  ");
                                    t.Span(teacherName).FontSize(10).Italic();
                                });
                            });

                            column.Item().PaddingTop(10);
                            column.Item().Text($"Дата: {DateTime.Now:dd.MM.yyyy}");
                        });

                        // Номери сторінок внизу
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                    });
                })
                .GeneratePdf(filePath);

                MessageBox.Show("PDF успішно збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Стиль для комірок таблиці (щоб не дублювати код)
        private static IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Background(Colors.Grey.Lighten4)
                .Padding(5)
                .AlignCenter();
        }

        // Допоміжні методи конвертації оцінок
        private string GetECTS(int grade) =>
            grade >= 90 ? "A" : grade >= 82 ? "B" : grade >= 74 ? "C" : grade >= 64 ? "D" : grade >= 60 ? "E" : grade >= 35 ? "FX" : "F";

        private string GetNationalScale(int grade) =>
            grade >= 90 ? "Відмінно" : grade >= 74 ? "Добре" : grade >= 60 ? "Задовільно" : "Незадовільно";
    }
}