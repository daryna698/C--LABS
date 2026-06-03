using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows; // Додано для MessageBox та RoutedEventArgs
using System.Windows.Controls;
using System.Windows.Media;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;
using CourseWorkManager.Services; // Переконайтеся, що тут ваш ReportService
using static CourseWorkManager.Services.PdfReportService; // Розкоментуйте, якщо ReportFilterType в окремому файлі

namespace CourseWorkManager.Views.Pages
{
    public partial class StudentDashboardPage : Page
    {
        public StudentDashboardPage()
        {
            InitializeComponent();
            LoadGreeting();
            LoadQuote();
            LoadEvents();
        }

        private void LoadGreeting()
        {
            var hour = DateTime.Now.Hour;
            string timeGreeting;

            if (hour >= 5 && hour < 12) timeGreeting = "Доброго ранку";
            else if (hour >= 12 && hour < 18) timeGreeting = "Добрий день";
            else timeGreeting = "Добрий вечір";

            // Отримуємо ім'я користувача
            if (App.CurrentUser != null)
            {
                string userName = App.CurrentUser.FullName ?? App.CurrentUser.Login;

                // Спробуємо взяти тільки ім'я
                if (!string.IsNullOrEmpty(userName) && userName.Contains(" "))
                {
                    var parts = userName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1)
                        userName = parts[1]; // Беремо друге слово (зазвичай Ім'я)
                    else
                        userName = parts[0];
                }

                TxtGreeting.Text = $"{timeGreeting}, {userName}!";
            }
        }

        private void LoadQuote()
        {
            string[] quotes = {
                "Успіх — це сума невеликих зусиль, що повторюються з дня в день.",
                "Не чекай на натхнення. Почни працювати, і воно прийде.",
                "Найкращий спосіб передбачити майбутнє — створити його.",
                "Кожна помилка — це крок до успіху.",
                "Навчання — це скарб, який слідуватиме за своїм власником всюди.",
                "Код пишеться головою, а не руками.",
                "Маленький прогрес щодня з часом дає великі результати.",
                "Те, що сьогодні складно, завтра стане твоєю перевагою.",
                "Кожен рядок коду — це крок до майстерності.",
                "Навички ростуть там, де є практика.",
                "Справжній прогрес починається за межами зони комфорту.",
                "Помилки — це не поразка, а зворотний зв’язок.",
                "Краще зробити сьогодні на 10%, ніж відкласти на ніколи.",
                "Знання накопичуються повільно, але працюють завжди.",
                "Результат приходить до тих, хто доводить справи до кінця.",
                "Ти не повинен знати все — достатньо вчитися постійно.",
                "Навіть одна година продуктивної роботи має значення.",
                "Майбутній професіонал народжується з наполегливого студента.",
                "Код, який не працює, теж навчає.",
                "Поступовість завжди перемагає поспіх.",
                "Сьогоднішні зусилля — це завтрашні можливості."
            };

            var random = new Random();
            TxtQuote.Text = quotes[random.Next(quotes.Length)];
        }

        private void LoadEvents()
        {
            var events = new List<CalendarEvent>();

            // 1. Консультація (найближчий четвер)
            DateTime nextConsultation = GetNextWeekday(DateTime.Now, DayOfWeek.Thursday);

            events.Add(new CalendarEvent
            {
                Title = "Консультація з курсової",
                Description = "Кабінет 204 або Zoom. Обговорення прогресу.",
                Date = nextConsultation,
                Time = "14:00",
                ColorCode = "#1976D2" // Синій
            });

            // 2. Отримуємо дані з БД
            using (var db = new AppDbContext())
            {
                if (App.CurrentUser != null)
                {
                    var myWork = db.CourseWorks.FirstOrDefault(c => c.StudentId == App.CurrentUser.Id);

                    // ПЕРЕВІРКА: Робота є І дедлайн встановлено (не null)
                    if (myWork != null && myWork.Deadline.HasValue)
                    {
                        // Перетворюємо DateTime? у DateTime
                        DateTime finalDate = myWork.Deadline.Value;

                        // Дедлайн здачі
                        events.Add(new CalendarEvent
                        {
                            Title = "Дедлайн подачі роботи",
                            Description = $"Тема: {myWork.Title}",
                            Date = finalDate,
                            Time = "23:59",
                            ColorCode = "#D32F2F" // Червоний
                        });

                        // Попередній перегляд (за 7 днів до дедлайну)
                        events.Add(new CalendarEvent
                        {
                            Title = "Попередній перегляд",
                            Description = "Перевірка оформлення та структури.",
                            Date = finalDate.AddDays(-7),
                            Time = "10:00",
                            ColorCode = "#FFA000" // Помаранчевий
                        });
                    }
                    else if (myWork == null)
                    {
                        // Якщо теми немає взагалі
                        events.Add(new CalendarEvent
                        {
                            Title = "Вибір теми",
                            Description = "Необхідно обрати тему курсової роботи!",
                            Date = DateTime.Now.AddDays(1),
                            Time = "Терміново",
                            ColorCode = "#D32F2F"
                        });
                    }
                }
            }

            // 3. Сортуємо події по даті
            EventsList.ItemsSource = events.OrderBy(e => e.Date).ToList();
        }

        private DateTime GetNextWeekday(DateTime start, DayOfWeek day)
        {
            int daysToAdd = ((int)day - (int)start.DayOfWeek + 7) % 7;
            if (daysToAdd == 0) daysToAdd = 7;
            return start.AddDays(daysToAdd);
        }

        // ==========================================
        //         ЛОГІКА ДЛЯ КНОПКИ PDF ЗВІТУ
        // ==========================================

        // 1. Відкриття меню при кліку на кнопку "Згенерувати звіт"
        private void Button_GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn != null && btn.ContextMenu != null)
            {
                // Прив'язуємо меню до кнопки і відкриваємо його
                btn.ContextMenu.PlacementTarget = btn;
                btn.ContextMenu.IsOpen = true;
            }
        }

        // 2. Генерація ПОВНОГО звіту (Всі роботи)
        private void MenuItem_ReportFull_Click(object sender, RoutedEventArgs e)
        {
            GenerateReportSafely(ReportFilterType.All);
        }

        // 3. Генерація звіту ТІЛЬКИ З ОЦІНКАМИ
        private void MenuItem_ReportGraded_Click(object sender, RoutedEventArgs e)
        {
            GenerateReportSafely(ReportFilterType.GradedOnly);
        }

        // Допоміжний метод для виклику сервісу з обробкою помилок
        private void GenerateReportSafely(ReportFilterType filterType)
        {
            try
            {
                var service = new PdfReportService(); // Створюємо екземпляр сервісу
                service.GenerateReport(filterType);

                // Повідомлення про успіх (зазвичай GenerateReport сам відкриває PDF або діалог, але про всяк випадок)
                MessageBox.Show("Звіт успішно сформовано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при створенні звіту: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // Клас для відображення в списку
    public class CalendarEvent
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public string ColorCode { get; set; }

        public string Day => Date.Day.ToString();
        public string Month => Date.ToString("MMM");
    }
}