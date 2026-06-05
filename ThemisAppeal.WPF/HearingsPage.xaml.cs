using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ThemisAppeal.Services.Interfaces;
using ThemisAppeal.Domain.Entities; 

namespace ThemisAppeal.WPF.Pages
{
    public partial class HearingsPage : Page
    {
        private readonly IBookingService _bookingService;
        private readonly IJudgeService _judgeService;

        public HearingsPage(IBookingService bookingService, IJudgeService judgeService)
        {
            InitializeComponent();
            _bookingService = bookingService;
            _judgeService = judgeService;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadHearings();
        }

        private async Task LoadHearings()
        {
            try
            {
                var hearings = await _bookingService.GetAllHearingsAsync();
                HearingsGrid.ItemsSource = hearings;

                if (FindName("txtCount") is TextBlock txtCount)
                {
                    txtCount.Text = $"({hearings.Count})";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private async void btnAddHearing_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddHearingWindow(_bookingService, _judgeService);

            if (addWindow.ShowDialog() == true)
            {
                await LoadHearings();
            }
        }

        // === ДОДАНИЙ МЕТОД ДЛЯ КНОПКИ "ДЕТАЛІ" ===
        private void btnInfo_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var hearing = button.DataContext as Hearing;

            if (hearing != null)
            {
                string info = $"📄 ДЕТАЛІ ЗАСІДАННЯ\n" +
                              $"-------------------\n" +
                              $"Справа: {hearing.LegalCase?.CaseNumber ?? "Н/Д"}\n" +
                              $"Суддя: {hearing.LegalCase?.Judge?.FullName ?? "Н/Д"}\n" +
                              $"Зал: {hearing.Courtroom?.Name}\n" +
                              $"Статус: {hearing.Status}\n" +
                              $"Результат: {hearing.Result ?? "Немає"}";

                MessageBox.Show(info, "Інформація", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}