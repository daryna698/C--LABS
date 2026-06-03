using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32; // Для SaveFileDialog
using Microsoft.EntityFrameworkCore; // ! ВАЖЛИВО: Для роботи з SQL командами
using CourseWorkManager.Database;
using CourseWorkManager.Services;

namespace CourseWorkManager.Views.Pages
{
    public partial class AdminSettingsPage : Page
    {
        private LogService _logService = new LogService();
        // Назва твоєї бази даних, як вказано в AppDbContext
        private const string DatabaseName = "CourseWorkDB";

        public AdminSettingsPage()
        {
            InitializeComponent();
        }

        // БЕКАП (Для SQL Server)
        private void Button_Backup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Backup Files (*.bak)|*.bak";
                // Ім'я файлу за замовчуванням
                saveDialog.FileName = $"Backup_{DatabaseName}_{DateTime.Now:yyyyMMdd_HHmm}.bak";

                if (saveDialog.ShowDialog() == true)
                {
                    string backupPath = saveDialog.FileName;

                    using (var db = new AppDbContext())
                    {
                        // SQL-команда для створення бекапу
                        // FORMAT перезаписує файл, якщо він існує
                        string sql = $"BACKUP DATABASE [{DatabaseName}] TO DISK = '{backupPath}' WITH FORMAT, MEDIANAME = 'Z_SQLServerBackups', NAME = 'Full Backup of {DatabaseName}';";

                        // Виконуємо команду
                        db.Database.ExecuteSqlRaw(sql);
                    }

                    _logService.AddLog(App.CurrentUser?.Login ?? "Admin", "Створено резервну копію БД (SQL)");
                    MessageBox.Show("Резервну копію успішно створено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при створенні копії:\n{ex.Message}\n\nСпробуйте зберегти на диск C: (наприклад у корінь) або в Документи.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Button_Report_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Запускаємо сервіс генерації
                var reportService = new PdfReportService();
                reportService.GenerateReport(PdfReportService.ReportFilterType.All);
                _logService.AddLog(App.CurrentUser?.Login ?? "Admin", "Згенеровано PDF звіт");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка створення звіту: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ВІДНОВЛЕННЯ (Для SQL Server це складно робити "на льоту", тому зробимо повідомлення)
        private void Button_Restore_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
               "Для SQL Server відновлення з файлу під час роботи програми заблоковано (база використовується).\n\n" +
               "Щоб відновити базу:\n" +
               "1. Закрийте програму.\n" +
               "2. Відкрийте 'SQL Server Management Studio' (SSMS) або 'Visual Studio SQL Server Object Explorer'.\n" +
               "3. Зробіть Restore Database вручну.",
               "Інформація",
               MessageBoxButton.OK,
               MessageBoxImage.Information);
        }
    }
}