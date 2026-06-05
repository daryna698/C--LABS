using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums; 
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF
{
    public partial class SecretaryWindow : Window
    {
        private readonly ICaseService _caseService;

        public SecretaryWindow(ICaseService caseService)
        {
            InitializeComponent();
            _caseService = caseService;
            LoadTasks();
        }

        private async void LoadTasks()
        {
            var cases = await _caseService.GetAllCasesAsync();
            TasksGrid.ItemsSource = cases.OrderByDescending(c => c.RegistrationDate).ToList();
        }

        // --- НАВІГАЦІЯ (БОКОВЕ МЕНЮ) ---
        private void btnIncoming_Click(object sender, RoutedEventArgs e)
        {
            // Показуємо таблицю, ховаємо календар
            TasksGrid.Visibility = Visibility.Visible;
            ScheduleGrid.Visibility = Visibility.Collapsed;

            // Змінюємо кольори кнопок (візуальний ефект)
            btnIncoming.Background = Brushes.White;
            btnIncoming.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#009688"));

            btnSchedule.Background = Brushes.Transparent;
            btnSchedule.Foreground = Brushes.White;

            lblPageTitle.Text = "Вхідні справи";
        }

        private void btnSchedule_Click(object sender, RoutedEventArgs e)
        {
            // Показуємо календар, ховаємо таблицю
            TasksGrid.Visibility = Visibility.Collapsed;
            ScheduleGrid.Visibility = Visibility.Visible;

            // Змінюємо кольори
            btnSchedule.Background = Brushes.White;
            btnSchedule.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#009688"));

            btnIncoming.Background = Brushes.Transparent;
            btnIncoming.Foreground = Brushes.White;

            lblPageTitle.Text = "Розклад засідань";
        }

        // --- ОБРОБКА СПРАВИ ---
        private void btnProcess_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is LegalCase legalCase)
            {
                // Запитуємо підтвердження
                var result = MessageBox.Show($"Призначити справу {legalCase.CaseNumber} до слухання?",
                                             "Обробка справи",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Змінюємо статус
                    legalCase.Status = CaseStatus.Hearing;

                    MessageBox.Show("Статус змінено на 'Hearing' (Слухання).\nТепер суддя побачить цю справу.", "Успіх");

                    // Оновлюємо таблицю, щоб побачити зміни
                    TasksGrid.Items.Refresh();
                }
            }
        }

        private void btnSummons_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is LegalCase legalCase)
            {
                MessageBox.Show($"🖨️ ПОВІСТКА ЗГЕНЕРОВАНА\n\nКому: Учасникам справи {legalCase.CaseNumber}\nСуд: Апеляційний суд\nСтатус: Відправлено", "Друк");
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            App.ServiceProvider.GetRequiredService<LoginWindow>().Show();
            Close();
        }
    }
}