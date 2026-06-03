using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;

namespace CourseWorkManager.Views.Pages
{
    public partial class TeacherTopicsPage : Page
    {
        public TeacherTopicsPage()
        {
            InitializeComponent();
            LoadTopics();
        }

        private void LoadTopics()
        {
            using (var db = new AppDbContext())
            {
                var topics = db.CourseWorks
                    .Include(cw => cw.Student)
                    .Where(cw => cw.TeacherId == App.CurrentUser.Id)
                    .OrderByDescending(cw => cw.Id) // Сортування, щоб нові були зверху
                    .ToList();

                TopicsGrid.ItemsSource = topics;
            }
        }

        private void Button_AddTopic_Click(object sender, RoutedEventArgs e)
        {
            // Викликаємо вікно додавання
            AddTopicWindow addWindow = new AddTopicWindow();

            if (addWindow.ShowDialog() == true)
            {
                LoadTopics();
            }
        }
        private void Button_Edit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;

            using (var db = new AppDbContext())
            {
                var topic = db.CourseWorks.Find(id);
                if (topic != null)
                {
                    // Передаємо тему в конструктор вікна
                    AddTopicWindow editWindow = new AddTopicWindow(topic);

                    if (editWindow.ShowDialog() == true)
                    {
                        LoadTopics(); // Оновлюємо таблицю після змін
                    }
                }
            }
        }

        private void Button_Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTopics();
        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Видалити тему?", "Увага", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = (int)((Button)sender).Tag;
                using (var db = new AppDbContext())
                {
                    var topic = db.CourseWorks.Find(id);
                    if (topic != null)
                    {
                        if (topic.StudentId != null)
                        {
                            MessageBox.Show("Неможливо видалити тему, яку вже обрав студент.");
                            return;
                        }
                        db.CourseWorks.Remove(topic);
                        db.SaveChanges();
                    }
                }
                LoadTopics();
            }
        }
        private void Button_BulkAdd_Click(object sender, RoutedEventArgs e)
        {
            var bulkWindow = new Views.Windows.BulkAddTopicsWindow();
            if (bulkWindow.ShowDialog() == true)
            {
                LoadTopics(); // Оновити таблицю
            }
        }
    }
}