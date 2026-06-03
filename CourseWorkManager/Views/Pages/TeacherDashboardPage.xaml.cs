using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media; // Для кольорів
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;

namespace CourseWorkManager.Views.Pages
{
    public partial class TeacherDashboardPage : Page
    {
        public TeacherDashboardPage()
        {
            InitializeComponent();
            LoadStats();
        }

        private void LoadStats()
        {
            using (var db = new AppDbContext())
            {
                // Беремо всі роботи викладача, де є студент
                var works = db.CourseWorks
                    .Include(cw => cw.Student)
                    .Where(cw => cw.TeacherId == App.CurrentUser.Id && cw.StudentId != null)
                    .ToList();

                // 1. ЗАПОВНЮЄМО КАРТКИ
                TxtTotal.Text = works.Count.ToString();
                TxtSubmitted.Text = works.Count(w => w.Status != "В процесі" && w.Status != "Вільна").ToString();
                TxtGraded.Text = works.Count(w => w.Grade != null).ToString();

                // Рахуємо "боржників" (статус "В процесі" і дедлайн минув, АБО немає оцінки)
                // Для спрощення: ті, хто не здав роботу, а дедлайн вже близько (тут можна налаштувати логіку)
                TxtDebtors.Text = works.Count(w => w.Status == "В процесі").ToString();


                // 2. ФОРМУЄМО СПИСОК ДЛЯ ТАБЛИЦІ
                var reportList = new List<DashboardItem>();

                foreach (var w in works)
                {
                    var item = new DashboardItem
                    {
                        StudentName = w.Student?.FullName ?? "Невідомо",
                        TopicTitle = w.Title,
                        GradeDisplay = w.Grade.HasValue ? w.Grade.ToString() : "-"
                    };

                    // Логіка статусів "Як у Мудлі"
                    if (w.Status == "Прийнято" || w.Status == "На перевірці")
                    {
                        // Припустимо, якщо дата здачі існує
                        if (w.SubmissionDate.HasValue)
                        {
                            // Тут можна порівняти з Deadline, якщо воно є у Topic. 
                            // Поки що просто пишемо "Здано"
                            item.SubmissionStatus = $"Здано {w.SubmissionDate:dd.MM}";
                            item.StatusColor = Brushes.Green;
                        }
                        else
                        {
                            item.SubmissionStatus = "Здано (без дати)";
                            item.StatusColor = Brushes.Green;
                        }
                    }
                    else if (w.Status == "Повернуто")
                    {
                        item.SubmissionStatus = "Повернуто на доопр.";
                        item.StatusColor = Brushes.OrangeRed;
                    }
                    else
                    {
                        item.SubmissionStatus = "Не здано";
                        item.StatusColor = Brushes.Red;
                    }

                    reportList.Add(item);
                }

                StatsGrid.ItemsSource = reportList;
            }
        }

        // Допоміжний клас для відображення
        public class DashboardItem
        {
            public string StudentName { get; set; }
            public string TopicTitle { get; set; }
            public string SubmissionStatus { get; set; } // Текст: "Вчасно", "Запізнення"
            public Brush StatusColor { get; set; }       // Колір тексту
            public string GradeDisplay { get; set; }
        }
    }
}