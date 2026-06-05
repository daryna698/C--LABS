using System.Windows;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF
{
    public partial class AddCaseWindow : Window
    {
        private readonly ICaseService _caseService;
        private readonly LegalCase _caseToEdit;

        public AddCaseWindow(ICaseService caseService, LegalCase caseToEdit = null)
        {
            InitializeComponent();
            _caseService = caseService;
            _caseToEdit = caseToEdit;

            LoadData(); // Метод для завантаження списків (судді, категорії)

            if (_caseToEdit != null)
            {
                // РЕЖИМ РЕДАГУВАННЯ
                Title = "Редагування справи";
                btnSave.Content = "Зберегти зміни";

                txtCaseNumber.Text = _caseToEdit.CaseNumber;
                txtDescription.Text = _caseToEdit.Description;
                // Тут можна додати заповнення комбобоксів, якщо дані завантажені
            }
        }

        // Імітація завантаження даних (щоб комбобокси не були порожніми)
        private void LoadData()
        {
            cmbJudges.Items.Add(new { Id = 1, FullName = "Вербицький Роман Олександрович" });
            cmbJudges.Items.Add(new { Id = 2, FullName = "Савченко Ігор Миколайович" });
            cmbJudges.Items.Add(new { Id = 3, FullName = "Бондар Олег Володимирович" });
            cmbJudges.Items.Add(new { Id = 1, FullName = "Кравець Тетяна Василівна" });
            cmbJudges.Items.Add(new { Id = 2, FullName = "Левицька Ольга Сергіївна" });
            cmbJudges.Items.Add(new { Id = 3, FullName = "Гнатюк Андрій Петрович" });
            cmbJudges.Items.Add(new { Id = 1, FullName = "Стус Василь Васильович" });
            cmbJudges.Items.Add(new { Id = 2, FullName = "Осадча Катерина Юріївна" });
            cmbJudges.Items.Add(new { Id = 3, FullName = "Захарченко Дмитро Ілліч" });
                }


        // 1. Кнопка "Скасувати"
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // 2. Кнопка "Авто" (Вибір випадкового судді)
        private void btnAutoAssign_Click(object sender, RoutedEventArgs e)
        {
            if (cmbJudges.Items.Count > 0)
            {
                var random = new System.Random();
                cmbJudges.SelectedIndex = random.Next(0, cmbJudges.Items.Count);
            }
            else
            {
                MessageBox.Show("Список суддів порожній!");
            }
        }

        // --- КІНЕЦЬ ПРОПУЩЕНОГО ---

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCaseNumber.Text))
            {
                MessageBox.Show("Введіть номер справи!");
                return;
            }

            try
            {
                if (_caseToEdit == null)
                {
                    // Створення нової справи
                    var newCase = new LegalCase
                    {
                        CaseNumber = txtCaseNumber.Text,
                        Description = txtDescription.Text,
                        RegistrationDate = System.DateTime.Now,
                        Status = Domain.Enums.CaseStatus.New
                        // Додайте збереження ID судді, якщо вибрано
                    };
                    await _caseService.AddCaseAsync(newCase);
                }
                else
                {
                    // Редагування існуючої
                    _caseToEdit.CaseNumber = txtCaseNumber.Text;
                    _caseToEdit.Description = txtDescription.Text;

                    await _caseService.UpdateCaseAsync(_caseToEdit);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Помилка збереження: {ex.Message}");
            }
        }
    }
}