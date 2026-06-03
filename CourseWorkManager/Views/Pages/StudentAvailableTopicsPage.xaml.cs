using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;
using CourseWorkManager.Services;
using CourseWorkManager.Domain;

namespace CourseWorkManager.Views.Pages
{
    public partial class StudentAvailableTopicsPage : Page
    {
        private LogService _logService = new LogService();

        // Список для зберігання всіх завантажених тем (щоб фільтрувати без повторних запитів до БД)
        private List<CourseWork> _allTopics = new List<CourseWork>();

        public StudentAvailableTopicsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                // Вантажимо тільки вільні теми (де StudentId == null)
                _allTopics = db.CourseWorks
                    .Include(c => c.Teacher)
                    .Where(c => c.StudentId == null)
                    .ToList();

                AvailableTopicsGrid.ItemsSource = _allTopics;
            }
        }

        // Пошук (фільтрація)
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = TxtSearch.Text.ToLower();

            var filteredList = _allTopics.Where(t =>
                t.Title.ToLower().Contains(filter) ||
                (t.Teacher != null && t.Teacher.FullName.ToLower().Contains(filter))
            ).ToList();

            AvailableTopicsGrid.ItemsSource = filteredList;
        }

        private void Button_SelectTopic_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag == null) return;

            int topicId = (int)btn.Tag;
            int studentId = App.CurrentUser.Id;

            using (var db = new AppDbContext())
            {
                // Перевірка: чи студент вже має тему?
                bool alreadyHasTopic = db.CourseWorks.Any(c => c.StudentId == studentId);
                if (alreadyHasTopic)
                {
                    MessageBox.Show("Ви вже обрали тему! Не можна брати дві одночасно. Перейдіть у вкладку 'Моя Курсова'.");
                    return;
                }

                var topic = db.CourseWorks.FirstOrDefault(c => c.Id == topicId);

                if (topic != null)
                {
                    // Бронюємо тему
                    topic.StudentId = studentId;
                    topic.Status = "В роботі";

                    db.SaveChanges();

                    _logService.AddLog(App.CurrentUser.Login, $"Обрано тему: {topic.Title}");
                    MessageBox.Show($"Ви успішно обрали тему: {topic.Title}");

                    LoadData(); // Оновлюємо таблицю (тема зникне зі списку вільних)
                }
            }
        }
    }
}