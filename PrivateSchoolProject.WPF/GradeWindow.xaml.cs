using PrivateSchoolProject.Models;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Windows;

namespace PrivateSchoolProject.WPF
{
    public partial class GradeWindow : Window
    {
        private readonly IGradeService _gradeService;
        private readonly IStudentService _studentService;
        private readonly IAssessmentService _assessmentService;

        private Grade _gradeToEdit;

        public GradeWindow(IGradeService gradeService, IStudentService studentService, IAssessmentService assessmentService, Grade gradeToEdit = null)
        {
            InitializeComponent();

            _gradeService = gradeService;
            _studentService = studentService;
            _assessmentService = assessmentService;
            _gradeToEdit = gradeToEdit;

            LoadLists();

            if (_gradeToEdit != null)
            {
                Title = "Редагування оцінки";
                FillFields();
            }
            else
            {
                Title = "Нова оцінка";
            }
        }

        private void LoadLists()
        {
            try
            {
                CmbStudents.ItemsSource = _studentService.GetAllStudents();
                CmbAssessments.ItemsSource = _assessmentService.GetAllAssessments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження списків: {ex.Message}");
            }
        }

        private void FillFields()
        {
            TxtScore.Text = _gradeToEdit.Score.ToString();
            TxtComment.Text = _gradeToEdit.Comment;

            if (_gradeToEdit.Student != null)
                CmbStudents.SelectedValue = _gradeToEdit.StudentID;

            if (_gradeToEdit.Assessment != null)
                CmbAssessments.SelectedValue = _gradeToEdit.AssessmentID;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Валідація
                if (CmbStudents.SelectedItem == null) { MessageBox.Show("Виберіть учня!"); return; }
                if (CmbAssessments.SelectedItem == null) { MessageBox.Show("Виберіть контрольну!"); return; }

                // ВИПРАВЛЕННЯ ТУТ: використовуємо int замість decimal
                if (!int.TryParse(TxtScore.Text, out int score) || score < 1 || score > 12)
                {
                    MessageBox.Show("Оцінка має бути цілим числом від 1 до 12!");
                    return;
                }

                var selectedStudent = CmbStudents.SelectedItem as Student;
                var selectedAssessment = CmbAssessments.SelectedItem as Assessment;

                if (_gradeToEdit == null)
                {
                    // --- НОВА ОЦІНКА ---
                    var newGrade = new Grade
                    {
                        Student = selectedStudent,
                        Assessment = selectedAssessment,
                        Score = score, // Тепер тут int, і помилки не буде
                        Comment = TxtComment.Text
                    };
                    _gradeService.AddGrade(newGrade);
                }
                else
                {
                    // --- ОНОВЛЕННЯ ---
                    _gradeToEdit.Student = selectedStudent;
                    _gradeToEdit.Assessment = selectedAssessment;
                    _gradeToEdit.Score = score; // Тепер тут int
                    _gradeToEdit.Comment = TxtComment.Text;

                    _gradeService.UpdateGrade(_gradeToEdit);
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}