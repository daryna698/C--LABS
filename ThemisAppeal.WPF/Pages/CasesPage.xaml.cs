using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF.Pages // Перевірте, чи namespace збігається з вашим
{
    public partial class CasesPage : Page
    {
        private readonly ICaseService _caseService;
        private System.Collections.Generic.List<LegalCase> _allCases;

        public CasesPage(ICaseService caseService)
        {
            InitializeComponent();
            _caseService = caseService;
            LoadCases();
        }

        private async void LoadCases()
        {
            var cases = await _caseService.GetAllCasesAsync();
            _allCases = cases.ToList();
            CasesGrid.ItemsSource = _allCases;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allCases == null) return;

            var text = txtSearch.Text.ToLower();

            // Фільтрація по номеру, опису або прізвищу судді
            CasesGrid.ItemsSource = _allCases.Where(c =>
                (c.CaseNumber?.ToLower().Contains(text) ?? false) ||
                (c.Description?.ToLower().Contains(text) ?? false) ||
                (c.Judge?.FullName?.ToLower().Contains(text) ?? false)
            ).ToList();
        }

        // --- ДОДАВАННЯ СПРАВИ ---
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Створюємо вікно вручну, передаючи сервіс
            // (Так надійніше, ніж через DI, якщо конструктор має параметри)
            var win = new AddCaseWindow(_caseService);

            if (win.ShowDialog() == true)
            {
                LoadCases(); // Оновлюємо таблицю після закриття
            }
        }

        // --- ПРИЗНАЧЕННЯ ЗАСІДАННЯ ---
        private void btnSchedule_Click(object sender, RoutedEventArgs e)
        {
            var legalCase = ((Button)sender).DataContext as LegalCase;
            if (legalCase == null) return;

            var booking = App.ServiceProvider.GetRequiredService<IBookingService>();
            var win = new AddHearingWindow(legalCase.Id, booking);

            if (win.ShowDialog() == true)
                LoadCases();
        }

        // --- РЕДАГУВАННЯ (ВИПРАВЛЕНО) ---
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var legalCase = ((Button)sender).DataContext as LegalCase;
            if (legalCase == null) return;

            // Відкриваємо вікно, передаючи справу для редагування (другим параметром)
            // Ми використовуємо той самий AddCaseWindow, який ми оновили на попередньому кроці
            var win = new AddCaseWindow(_caseService, legalCase);

            if (win.ShowDialog() == true)
            {
                LoadCases(); // Оновлюємо список, щоб побачити зміни
                MessageBox.Show("Дані справи оновлено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // --- ВИДАЛЕННЯ (ВИПРАВЛЕНО) ---
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var legalCase = ((Button)sender).DataContext as LegalCase;
            if (legalCase == null) return;

            // Питаємо підтвердження
            var result = MessageBox.Show(
                $"Ви впевнені, що хочете видалити справу № {legalCase.CaseNumber}?\nЦю дію неможливо скасувати.",
                "Видалення справи",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // Викликаємо сервіс видалення
                await _caseService.DeleteCaseAsync(legalCase.Id);

                // Оновлюємо таблицю
                LoadCases();
            }
        }
    }
}