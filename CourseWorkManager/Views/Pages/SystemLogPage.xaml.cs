using System.Windows;
using System.Windows.Controls;
using CourseWorkManager.Services; // Підключаємо наш сервіс

namespace CourseWorkManager.Views.Pages
{
    public partial class SystemLogPage : Page
    {
        private LogService _logService = new LogService();

        public SystemLogPage()
        {
            InitializeComponent();
            LoadLogs(); // Завантажуємо дані при відкритті
        }

        private void LoadLogs()
        {
            // Отримуємо список і кладемо в таблицю
            LogsGrid.ItemsSource = _logService.GetAllLogs();
        }

        private void BtnRefreshLogs_Click(object sender, RoutedEventArgs e)
        {
            LoadLogs();
        }
    }
}