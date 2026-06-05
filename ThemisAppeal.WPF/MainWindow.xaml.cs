using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using ThemisAppeal.Services.Interfaces;
using ThemisAppeal.WPF.Pages;

namespace ThemisAppeal.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            NavigateToDashboard();
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            NavigateToDashboard();
        }

        private void btnCases_Click(object sender, RoutedEventArgs e)
        {
            var page = App.ServiceProvider.GetRequiredService<CasesPage>();
            MainFrame.Navigate(page);
        }

        private void btnHearings_Click(object sender, RoutedEventArgs e)
        {
            var page = App.ServiceProvider.GetRequiredService<HearingsPage>();
            MainFrame.Navigate(page);
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var login = App.ServiceProvider.GetRequiredService<LoginWindow>();
            login.Show();
            Close();
        }

        private void NavigateToDashboard()
        {
            var page = App.ServiceProvider.GetRequiredService<DashboardPage>();
            MainFrame.Navigate(page);
        }
    }
}
