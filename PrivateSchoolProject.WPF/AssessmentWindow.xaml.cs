using PrivateSchoolProject.Models;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PrivateSchoolProject.WPF
{
    public partial class AssessmentWindow : Window
    {
        private readonly IAssessmentService _assessmentService;
        private readonly ISubjectService _subjectService;
        private readonly IClassService _classService; 
        private Assessment _assessmentToEdit;

        // Додали IClassService у конструктор
        public AssessmentWindow(IAssessmentService assessmentService, ISubjectService subjectService, IClassService classService, Assessment assessmentToEdit = null)
        {
            InitializeComponent();
            _assessmentService = assessmentService;
            _subjectService = subjectService;
            _classService = classService; 
            _assessmentToEdit = assessmentToEdit;

            LoadLists(); // Завантажуємо списки
            DpDeadline.SelectedDate = DateTime.Now.AddDays(7);

            if (_assessmentToEdit != null)
            {
                Title = "Редагування завдання";
                TxtTitle.Text = _assessmentToEdit.Title;
                CmbType.Text = _assessmentToEdit.Type;
                DpDeadline.SelectedDate = _assessmentToEdit.Deadline;
                if (_assessmentToEdit.Subject != null) CmbSubjects.SelectedValue = _assessmentToEdit.SubjectID;

                // Встановлюємо клас при редагуванні
                if (_assessmentToEdit.ClassID != null) CmbClasses.SelectedValue = _assessmentToEdit.ClassID;
            }
        }

        private void LoadLists()
        {
            try
            {
                CmbSubjects.ItemsSource = _subjectService.GetAllSubjects();
                CmbClasses.ItemsSource = _classService.GetAllClasses(); // Завантажуємо класи
            }
            catch { }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtTitle.Text)) { MessageBox.Show("Введіть назву!"); return; }
                if (CmbType.SelectedItem == null) { MessageBox.Show("Оберіть тип!"); return; }
                if (CmbSubjects.SelectedItem == null) { MessageBox.Show("Оберіть предмет!"); return; }
                if (DpDeadline.SelectedDate == null) { MessageBox.Show("Оберіть дату!"); return; }

                // Клас може бути не вибраний (загальне завдання), тому перевірку не ставимо обов'язковою

                var selectedSubject = CmbSubjects.SelectedItem as Subject;
                var selectedClass = CmbClasses.SelectedItem as Class; // Отримуємо клас
                string selectedType = (CmbType.SelectedItem as ComboBoxItem).Content.ToString();

                if (_assessmentToEdit == null)
                {
                    var newAssess = new Assessment
                    {
                        Title = TxtTitle.Text,
                        Type = selectedType,
                        Subject = selectedSubject,
                        Class = selectedClass, 
                        Deadline = DpDeadline.SelectedDate.Value,
                        VersionInfo = "v1"
                    };
                    _assessmentService.CreateAssessment(newAssess);
                }
                else
                {
                    _assessmentToEdit.Title = TxtTitle.Text;
                    _assessmentToEdit.Type = selectedType;
                    _assessmentToEdit.Subject = selectedSubject;
                    _assessmentToEdit.Class = selectedClass; 
                    _assessmentToEdit.Deadline = DpDeadline.SelectedDate.Value;

                    _assessmentService.UpdateAssessment(_assessmentToEdit);
                }
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}