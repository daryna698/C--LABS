using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF
{
    public partial class AddHearingWindow : Window
    {
        private readonly IBookingService _bookingService;
        private readonly IJudgeService _judgeService; // Потрібен, щоб взяти список справ
        private int id;

        // сервіси через конструктор
        public AddHearingWindow(IBookingService bookingService, IJudgeService judgeService)
        {
            InitializeComponent();
            _bookingService = bookingService;
            _judgeService = judgeService;

            LoadData();
        }

        public AddHearingWindow(int id, IBookingService bookingService)
        {
            this.id = id;
            _bookingService = bookingService;
        }

        private async void LoadData()
        {
            try
            {
                // 1. Завантажуємо зали
                var courtrooms = await _bookingService.GetAllCourtroomsAsync();
                cmbCourtrooms.ItemsSource = courtrooms;

                // 2. Завантажуємо справи (які ще не закриті)
                var cases = await _judgeService.GetAllCasesAsync();
                // Можна відфільтрувати тільки активні: .Where(c => c.Status != CaseStatus.Closed)
                cmbCases.ItemsSource = cases;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message);
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            txtError.Text = "";

            // 1. Валідація (чи все вибрано)
            if (cmbCases.SelectedItem is not LegalCase selectedCase ||
                cmbCourtrooms.SelectedItem is not Courtroom selectedRoom ||
                dpDate.SelectedDate == null)
            {
                txtError.Text = "Будь ласка, заповніть всі поля!";
                return;
            }

            // 2. Парсинг часу
            if (!TimeSpan.TryParse(txtTime.Text, out TimeSpan time) ||
                !int.TryParse(txtDuration.Text, out int durationMinutes))
            {
                txtError.Text = "Некоректний формат часу або тривалості.";
                return;
            }

            // 3. Створення об'єкта
            var startDateTime = dpDate.SelectedDate.Value.Add(time);
            var endDateTime = startDateTime.AddMinutes(durationMinutes);

            var newHearing = new Hearing
            {
                LegalCaseId = selectedCase.Id,
                CourtroomId = selectedRoom.Id,
                StartTime = startDateTime,
                EndTime = endDateTime,
                Status = HearingStatus.Scheduled, // Статус за замовчуванням
                Result = "Заплановано"
            };

            // 4. Спроба зберегти через сервіс
            try
            {
                // Сервіс сам перевірить, чи вільний зал (ми писали цю логіку раніше)
                await _bookingService.CreateHearingAsync(newHearing);

                MessageBox.Show("Засідання успішно призначено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true; // Закриваємо вікно з успіхом
                Close();
            }
            catch (Exception ex)
            {
                txtError.Text = ex.Message; // Тут виведеться "Цей зал вже зайнятий..."
            }
        }
        private void btnSchedule_Click(object sender, RoutedEventArgs e)
        {
            var window = App.ServiceProvider.GetRequiredService<AddHearingWindow>();
            window.ShowDialog();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}