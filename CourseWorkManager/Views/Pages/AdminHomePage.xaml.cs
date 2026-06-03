using System;
using System.Linq;
using System.Windows.Controls;
using LiveCharts; // <--- Додати
using LiveCharts.Wpf; // <--- Додати
using CourseWorkManager.Database;
using CourseWorkManager.Entities;

namespace CourseWorkManager.Views.Pages
{
    public partial class AdminHomePage : Page
    {
        public AdminHomePage()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            using (var db = new AppDbContext())
            {
                // 1. Завантажуємо загальні цифри
                int students = db.Users.Count(u => u.Role == UserRole.Student);
                int topics = db.CourseWorks.Count();

                // Рахуємо середній бал тільки там, де він виставлений
                double avgGrade = 0;
                var gradedWorks = db.CourseWorks.Where(c => c.Grade != null).ToList();
                if (gradedWorks.Any())
                {
                    avgGrade = gradedWorks.Average(c => c.Grade.Value);
                }

                // Виводимо цифри на картки
                txtStudentCount.Text = students.ToString();
                txtTopicCount.Text = topics.ToString();
                txtAvgGrade.Text = avgGrade.ToString("F1"); // F1 означає одна цифра після коми (напр. 85.5)

                // 2. Готуємо дані для графіка (Кількість по статусах)
                int freeTopics = db.CourseWorks.Count(c => c.StudentId == null);
                int inProgress = db.CourseWorks.Count(c => c.Status == "В роботі" || c.Status == "На перевірці");
                int completed = db.CourseWorks.Count(c => c.Status == "Прийнято");
                int returned = db.CourseWorks.Count(c => c.Status == "Повернуто");

                // Якщо база пуста - показуємо напис
                if (topics == 0)
                {
                    StatusChart.Visibility = System.Windows.Visibility.Collapsed;
                    txtNoData.Visibility = System.Windows.Visibility.Visible;
                }
                else
                {
                    StatusChart.Visibility = System.Windows.Visibility.Visible;
                    txtNoData.Visibility = System.Windows.Visibility.Collapsed;

                    // Заповнюємо колекцію для графіка
                    SeriesCollection series = new SeriesCollection();

                    if (freeTopics > 0)
                        series.Add(new PieSeries { Title = "Вільні", Values = new ChartValues<int> { freeTopics }, DataLabels = true, Fill = System.Windows.Media.Brushes.Gray });

                    if (inProgress > 0)
                        series.Add(new PieSeries { Title = "В роботі", Values = new ChartValues<int> { inProgress }, DataLabels = true, Fill = System.Windows.Media.Brushes.Orange });

                    if (completed > 0)
                        series.Add(new PieSeries { Title = "Зараховано", Values = new ChartValues<int> { completed }, DataLabels = true, Fill = System.Windows.Media.Brushes.Green });

                    if (returned > 0)
                        series.Add(new PieSeries { Title = "На доопрацюванні", Values = new ChartValues<int> { returned }, DataLabels = true, Fill = System.Windows.Media.Brushes.Red });

                    StatusChart.Series = series;
                }
            }
        }
    }
}