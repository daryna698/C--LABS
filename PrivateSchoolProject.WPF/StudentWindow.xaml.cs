using PrivateSchoolProject.Models;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Windows;

namespace PrivateSchoolProject.WPF
{
    public partial class StudentWindow : Window
    {
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private Student _studentToEdit;

        public StudentWindow(IStudentService studentService, IClassService classService, Student studentToEdit = null)
        {
            InitializeComponent(); // <--- Саме тут виникає помилка, якщо XAML неправильний

            _studentService = studentService;
            _classService = classService;
            _studentToEdit = studentToEdit;

            LoadClasses();

            if (_studentToEdit != null)
            {
                FillFields();
                this.Title = "Редагування учня";
            }
            else
            {
                this.Title = "Додавання нового учня";
            }
        }

        private void LoadClasses()
        {
            try
            {
                var classes = _classService.GetAllClasses();
                CmbClasses.ItemsSource = classes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження класів: {ex.Message}");
            }
        }

        private void FillFields()
        {
            TxtFullName.Text = _studentToEdit.FullName;
            // Тут ми звертаємось до TxtEmail. Якщо його немає в XAML - буде краш.
            TxtEmail.Text = _studentToEdit.Email;
            TxtAllergies.Text = _studentToEdit.Allergies;
            TxtMedicalNotes.Text = _studentToEdit.MedicalNotes;

            if (_studentToEdit.Class != null)
            {
                CmbClasses.SelectedValue = _studentToEdit.Class.ClassID;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtFullName.Text))
                {
                    MessageBox.Show("Введіть ПІБ учня!");
                    return;
                }

                if (CmbClasses.SelectedItem == null)
                {
                    MessageBox.Show("Виберіть клас!");
                    return;
                }

                var selectedClass = CmbClasses.SelectedItem as Class;

                if (_studentToEdit == null)
                {
                    // --- ДОДАВАННЯ ---
                    var newStudent = new Student
                    {
                        FullName = TxtFullName.Text,
                        Email = TxtEmail.Text, // Беремо текст з поля Email
                        Allergies = TxtAllergies.Text,
                        MedicalNotes = TxtMedicalNotes.Text,
                        Class = selectedClass
                    };

                    _studentService.RegisterStudent(newStudent);
                }
                else
                {
                    // --- ОНОВЛЕННЯ ---
                    _studentToEdit.FullName = TxtFullName.Text;
                    _studentToEdit.Email = TxtEmail.Text; // Оновлюємо Email
                    _studentToEdit.Allergies = TxtAllergies.Text;
                    _studentToEdit.MedicalNotes = TxtMedicalNotes.Text;
                    _studentToEdit.Class = selectedClass;

                    _studentService.UpdateStudent(_studentToEdit);
                }

                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні:\n{ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}