using PrivateSchoolProject.Models;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Text;
using System.Windows;

namespace PrivateSchoolProject.WPF
{
    public partial class TeacherWindow : Window
    {
        private readonly ITeacherService _teacherService;
        private Teacher _teacherToEdit;

        public TeacherWindow(ITeacherService teacherService, Teacher teacherToEdit = null)
        {
            InitializeComponent();

            _teacherService = teacherService;
            _teacherToEdit = teacherToEdit;

            if (_teacherToEdit != null)
            {
                Title = "Редагування вчителя";
                TxtFullName.Text = _teacherToEdit.FullName;
                TxtPosition.Text = _teacherToEdit.Position;
                TxtEmail.Text = _teacherToEdit.Email; // Завантажуємо Email
                BtnSave.Content = "Зберегти зміни";
            }
            else
            {
                Title = "Новий вчитель";
                BtnSave.Content = "Додати";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtFullName.Text) ||
                    string.IsNullOrWhiteSpace(TxtPosition.Text) ||
                    string.IsNullOrWhiteSpace(TxtEmail.Text))
                {
                    MessageBox.Show("Заповніть всі поля (ПІБ, Посада, Email)!");
                    return;
                }

                if (_teacherToEdit == null)
                {
                    var newTeacher = new Teacher
                    {
                        FullName = TxtFullName.Text.Trim(),
                        Position = TxtPosition.Text.Trim(),
                        Email = TxtEmail.Text.Trim() // ОСЬ ТУТ МИ ЙОГО ПЕРЕДАЄМО В БАЗУ
                    };
                    _teacherService.AddTeacher(newTeacher);
                }
                else
                {
                    _teacherToEdit.FullName = TxtFullName.Text.Trim();
                    _teacherToEdit.Position = TxtPosition.Text.Trim();
                    _teacherToEdit.Email = TxtEmail.Text.Trim(); // І ТУТ ОНОВЛЮЄМО

                    _teacherService.UpdateTeacher(_teacherToEdit);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}\n{(ex.InnerException != null ? ex.InnerException.Message : "")}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}