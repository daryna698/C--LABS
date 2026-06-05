using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF
{
    public partial class JudgeWindow : Window
    {
        private readonly ICaseService _caseService;
        private string _judgeSurname = "";

        // Імітація гаманця судді
        private decimal _currentSalary = 35000;

        public JudgeWindow(ICaseService caseService)
        {
            InitializeComponent();
            _caseService = caseService;
            txtCurrentDate.Text = DateTime.Now.ToString("dddd, d MMMM yyyy");
            UpdateSalaryDisplay();
        }

        public void InitializeJudge(string login)
        {
            _judgeSurname = DetermineSurname(login);
            txtJudgeName.Text = string.IsNullOrEmpty(_judgeSurname) ? "Суддя (Тест)" : $"Суддя {_judgeSurname}";
            LoadMyCases();
        }

        private string DetermineSurname(string login)
        {
            if (string.IsNullOrEmpty(login)) return "";
            login = login.ToLower();
            if (login.Contains("verbytsky")) return "Вербицький";
            if (login.Contains("savchenko")) return "Савченко";
            if (login.Contains("melnyk")) return "Мельник";
            return "Суддя";
        }

        private async void LoadMyCases()
        {
            var allCases = await _caseService.GetAllCasesAsync();

            // Фільтр по судді
            var myCases = string.IsNullOrEmpty(_judgeSurname)
                ? allCases
                : allCases.Where(c => c.Judge != null && c.Judge.FullName.Contains(_judgeSurname)).ToList();

            // --- ГЕНЕРАЦІЯ ГРОШЕЙ (Для демо) ---
            var random = new Random();
            foreach (var c in myCases)
            {
                if (c.ClaimAmount == 0)
                {
                    c.ClaimAmount = random.Next(10000, 5000000); // Позов від 10к до 5млн
                    c.CourtFee = Math.Round(c.ClaimAmount * 0.015m, 2); // Збір 1.5%
                }
            }

            MyCasesList.ItemsSource = myCases;
            txtHearingsCount.Text = myCases.Count().ToString();
        }

        private void MyCasesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MyCasesList.SelectedItem is LegalCase selectedCase)
            {
                txtPlaceholder.Visibility = Visibility.Collapsed;
                CaseDetailsPanel.Visibility = Visibility.Visible;

                lblCaseNumber.Text = $"Справа № {selectedCase.CaseNumber}";
                lblStatusBadge.Content = selectedCase.Status.ToString();
                lblDescription.Text = selectedCase.Description;

                // ВІДОБРАЖЕННЯ ГРОШЕЙ
                lblClaimAmount.Text = $"{selectedCase.ClaimAmount:N0} грн";
                lblCourtFee.Text = $"{selectedCase.CourtFee:N0} грн";
            }
        }

        private void btnViewMaterials_Click(object sender, RoutedEventArgs e)
        {
            if (MyCasesList.SelectedItem is LegalCase c)
            {
                string materials =
                    $"💲 ФІНАНСОВА ДОВІДКА:\n" +
                    $"Сума позову: {c.ClaimAmount:N0} грн\n" +
                    $"Сплачений збір: {c.CourtFee:N0} грн (Квитанція №12345)\n\n" +
                    $"📂 ДОКУМЕНТИ:\n1. Позовна заява\n2. Акт оцінки майна";

                MessageBox.Show(materials, "Матеріали справи", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnVerdict_Click(object sender, RoutedEventArgs e)
        {
            if (MyCasesList.SelectedItem is LegalCase selectedCase)
            {
                if (selectedCase.Status == CaseStatus.Closed)
                {
                    MessageBox.Show("Ця справа вже закрита, гроші списані.", "Увага");
                    return;
                }

                VerdictWindow win = new VerdictWindow();
                if (win.ShowDialog() == true)
                {
                    selectedCase.Status = CaseStatus.Closed;
                    selectedCase.Description += $"\n\n[РІШЕННЯ]: {win.ResultText}";

                    // БОНУС ДО ЗАРПЛАТИ ЗА ЗАКРИТУ СПРАВУ
                    _currentSalary += 1500; // +1500 грн за справу
                    UpdateSalaryDisplay();

                    MessageBox.Show($"Рішення винесено!\nВаш гонорар за засідання нараховано.", "Бухгалтерія");

                    LoadMyCases();
                    CaseDetailsPanel.Visibility = Visibility.Collapsed;
                    txtPlaceholder.Visibility = Visibility.Visible;
                }
            }
        }

        private void UpdateSalaryDisplay()
        {
            txtSalary.Text = _currentSalary.ToString("N0"); // Формат 35 000
        }

        private void btnFinance_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Ваша ставка: 35,000 грн\nБонуси за справи: {(_currentSalary - 35000):N0} грн\n\nРазом до виплати: {_currentSalary:N0} грн", "Фінансова звітність");
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            App.ServiceProvider.GetRequiredService<LoginWindow>().Show();
            Close();
        }
    }
}