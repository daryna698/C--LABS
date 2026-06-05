using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF.Pages
{
    public partial class DashboardPage : Page
    {
        private readonly ICaseService _caseService;
        private readonly IBookingService _bookingService;

        public DashboardPage(ICaseService caseService, IBookingService bookingService)
        {
            InitializeComponent();
            _caseService = caseService;
            _bookingService = bookingService;

            // Встановлюємо дату
            txtDate.Text = DateTime.Now.ToString("dddd, d MMMM yyyy", System.Globalization.CultureInfo.GetCultureInfo("uk-UA"));

            Loaded += DashboardPage_Loaded;
        }

        private async void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                var cases = await _caseService.GetAllCasesAsync();
                var hearings = await _bookingService.GetAllHearingsAsync();
                var rooms = await _bookingService.GetAllCourtroomsAsync();

                int totalCases = cases.Count();
                int activeCases = cases.Count(c => c.Status.ToString() != "Closed");
                int closedCases = cases.Count(c => c.Status.ToString() == "Closed");

                // Заповнюємо цифри
                txtTotalCases.Text = totalCases.ToString();
                txtCourtrooms.Text = rooms.Count().ToString();
                txtHearingsToday.Text = hearings.Count(h => h.StartTime.Date == DateTime.Today).ToString();

                // Заповнюємо "Графік" (Progress Bars)
                txtActiveCount.Text = activeCases.ToString();
                txtClosedCount.Text = closedCases.ToString();

                if (totalCases > 0)
                {
                    pbActive.Maximum = totalCases;
                    pbActive.Value = activeCases;

                    pbClosed.Maximum = totalCases;
                    pbClosed.Value = closedCases;
                }

                // Заповнюємо таблицю
                RecentHearingsGrid.ItemsSource = hearings
                    .Where(h => h.StartTime >= DateTime.Now)
                    .OrderBy(h => h.StartTime)
                    .Take(10);
            }
            catch (Exception ex)
            {
            }
        }
    }
}