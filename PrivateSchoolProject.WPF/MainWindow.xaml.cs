using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Implementations;
using PrivateSchoolProject.Services.Implementations;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PrivateSchoolProject; // Для DbInitializer

namespace PrivateSchoolProject.WPF
{
    public partial class MainWindow : Window
    {
        // === СЕРВІСИ ===
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly ITeacherService _teacherService;
        private readonly IGradeService _gradeService;
        private readonly IAssessmentService _assessmentService;
        private readonly ISubjectService _subjectService;
        private readonly ICalendarService _calendarService;
        private readonly IEventService _eventService;
        private readonly IMoodleService _moodleService;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                // 1. БАЗА ДАНИХ
                var dbContext = new SchoolDbContext();

                // Наповнення (якщо база пуста)
                DbInitializer.Seed(dbContext);

                // 2. РЕПОЗИТОРІЇ
                var studentRepo = new StudentRepository(dbContext);
                var classRepo = new ClassRepository(dbContext);
                var teacherRepo = new TeacherRepository(dbContext);
                var gradeRepo = new GradeRepository(dbContext);
                var assessRepo = new AssessmentRepository(dbContext);
                var subjectRepo = new SubjectRepository(dbContext);
                var eventRepo = new EventRepository(dbContext);

                // 3. СЕРВІСИ
                _studentService = new StudentService(studentRepo);
                _classService = new ClassService(classRepo);
                _teacherService = new TeacherService(teacherRepo);
                _gradeService = new GradeService(gradeRepo);
                _assessmentService = new AssessmentService(assessRepo);
                _subjectService = new SubjectService(subjectRepo);
                _eventService = new EventService(eventRepo);

                _calendarService = new CalendarService(assessRepo, eventRepo);
                _moodleService = new MoodleService();

                // 4. ЗАВАНТАЖЕННЯ ДАНИХ
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка запуску: {ex.Message}");
            }
        }

        private void LoadData()
        {
            LoadStudents();
            LoadClassesForFilter(); // Фільтр учнів

            LoadTeachers();

            LoadGrades();
            LoadGradeFilter();      // Фільтр журналу (НОВЕ)

            LoadAssessments();
            LoadAssessFilter();     // Фільтр завдань

            LoadRatings();
            LoadCalendar();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            // Скидаємо всі фільтри
            CmbFilterClass.SelectedItem = null;
            CmbFilterAssessClass.SelectedItem = null;
            CmbFilterGradeClass.SelectedItem = null;
            TxtSearchStudent.Text = "";

            LoadData();
        }

        // ==================== МЕТОДИ ЗАВАНТАЖЕННЯ ====================
        private void LoadStudents() { try { StudentsDataGrid.ItemsSource = _studentService.GetAllStudents(); } catch { } }
        private void LoadTeachers() { try { TeachersDataGrid.ItemsSource = _teacherService.GetAllTeachers(); } catch { } }
        private void LoadGrades() { try { GradesDataGrid.ItemsSource = _gradeService.GetAllGrades(); } catch { } }
        private void LoadAssessments() { try { AssessmentsDataGrid.ItemsSource = _assessmentService.GetAllAssessments(); } catch { } }
        private void LoadRatings() { try { RatingDataGrid.ItemsSource = _studentService.GetStudentRatings(); } catch { } }
        private void LoadCalendar() { try { CalendarDataGrid.ItemsSource = _calendarService.GetFullSchedule(); } catch { } }


        // ==================== ВКЛАДКА 1: УЧНІ ====================
        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            var win = new StudentWindow(_studentService, _classService);
            if (win.ShowDialog() == true) LoadStudents();
        }

        private void BtnEditStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student s)
            {
                var win = new StudentWindow(_studentService, _classService, s);
                if (win.ShowDialog() == true) LoadStudents();
            }
            else MessageBox.Show("Виберіть учня");
        }

        private void BtnDeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student s)
            {
                if (MessageBox.Show("Видалити?", "Увага", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try { _studentService.ExpelStudent(s.StudentID); LoadData(); }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
            else MessageBox.Show("Виберіть учня");
        }

        private void BtnSearchStudent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string query = TxtSearchStudent.Text;
                if (string.IsNullOrWhiteSpace(query)) LoadStudents();
                else StudentsDataGrid.ItemsSource = _studentService.FindStudents(query);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // --- Фільтр учнів по класу ---
        private void LoadClassesForFilter()
        {
            try { CmbFilterClass.ItemsSource = _classService.GetAllClasses(); } catch { }
        }

        private void CmbFilterClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (CmbFilterClass.SelectedItem == null) return;
                var selectedClass = CmbFilterClass.SelectedItem as Class;
                var allStudents = _studentService.GetAllStudents();
                var filtered = allStudents.Where(s => s.ClassID == selectedClass.ClassID).ToList();
                StudentsDataGrid.ItemsSource = filtered;
            }
            catch { }
        }

        private void StudentsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Метод заглушка, щоб не було помилки в XAML
        }


        // ==================== ВКЛАДКА 2: ВЧИТЕЛІ ====================
        private void BtnAddTeacher_Click(object sender, RoutedEventArgs e)
        {
            var win = new TeacherWindow(_teacherService);
            if (win.ShowDialog() == true) LoadTeachers();
        }

        private void BtnEditTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersDataGrid.SelectedItem is Teacher t)
            {
                var win = new TeacherWindow(_teacherService, t);
                if (win.ShowDialog() == true) LoadTeachers();
            }
            else MessageBox.Show("Виберіть вчителя");
        }

        private void BtnDeleteTeacher_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersDataGrid.SelectedItem is Teacher t)
            {
                if (MessageBox.Show("Видалити?", "Увага", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try { _teacherService.RemoveTeacher(t.TeacherID); LoadTeachers(); }
                    catch (Exception ex) { MessageBox.Show("Неможливо видалити (має зв'язки)."); }
                }
            }
            else MessageBox.Show("Виберіть вчителя");
        }


        // ==================== ВКЛАДКА 3: ЖУРНАЛ ====================
        private void BtnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            var win = new GradeWindow(_gradeService, _studentService, _assessmentService);
            if (win.ShowDialog() == true) LoadData();
        }

        private void BtnEditGrade_Click(object sender, RoutedEventArgs e)
        {
            if (GradesDataGrid.SelectedItem is Grade g)
            {
                var win = new GradeWindow(_gradeService, _studentService, _assessmentService, g);
                if (win.ShowDialog() == true) LoadData();
            }
            else MessageBox.Show("Виберіть оцінку");
        }

        private void BtnDeleteGrade_Click(object sender, RoutedEventArgs e)
        {
            if (GradesDataGrid.SelectedItem is Grade g)
            {
                if (MessageBox.Show("Видалити оцінку?", "Увага", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try { _gradeService.RemoveGrade(g.GradeID); LoadData(); }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
            }
            else MessageBox.Show("Виберіть оцінку");
        }

        // --- Фільтр Журналу по класу ---
        private void LoadGradeFilter()
        {
            try { CmbFilterGradeClass.ItemsSource = _classService.GetAllClasses(); } catch { }
        }

        private void CmbFilterGradeClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (CmbFilterGradeClass.SelectedItem == null) return;
                var selectedClass = CmbFilterGradeClass.SelectedItem as Class;

                var allGrades = _gradeService.GetAllGrades();
                // Фільтруємо оцінки тільки учнів цього класу
                var filtered = allGrades.Where(g => g.Student.ClassID == selectedClass.ClassID).ToList();

                GradesDataGrid.ItemsSource = filtered;
            }
            catch { }
        }

        private void BtnExportMoodle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var grades = _gradeService.GetAllGrades();
                string filePath = _moodleService.ExportGradesToMoodle(grades);
                MessageBox.Show($"Дані експортовано!\nШлях: {filePath}", "Moodle", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


        // ==================== ВКЛАДКА 4: ЗАВДАННЯ ====================
        private void BtnAddAssess_Click(object sender, RoutedEventArgs e)
        {
            var win = new AssessmentWindow(_assessmentService, _subjectService, _classService);
            if (win.ShowDialog() == true) { LoadAssessments(); LoadCalendar(); }
        }

        private void BtnEditAssess_Click(object sender, RoutedEventArgs e)
        {
            if (AssessmentsDataGrid.SelectedItem is Assessment a)
            {
                var win = new AssessmentWindow(_assessmentService, _subjectService, _classService, a);
                if (win.ShowDialog() == true) { LoadAssessments(); LoadCalendar(); }
            }
            else MessageBox.Show("Виберіть завдання");
        }

        private void BtnDeleteAssess_Click(object sender, RoutedEventArgs e)
        {
            if (AssessmentsDataGrid.SelectedItem is Assessment a)
            {
                if (MessageBox.Show("Видалити завдання?", "Увага", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try { _assessmentService.DeleteAssessment(a.AssessmentID); LoadAssessments(); LoadCalendar(); }
                    catch { MessageBox.Show("Неможливо видалити (вже є оцінки)."); }
                }
            }
            else MessageBox.Show("Виберіть завдання");
        }

        // --- Фільтр Завдань по класу ---
        private void LoadAssessFilter()
        {
            try { CmbFilterAssessClass.ItemsSource = _classService.GetAllClasses(); } catch { }
        }

        private void CmbFilterAssessClass_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (CmbFilterAssessClass.SelectedItem == null) return;
                var selectedClass = CmbFilterAssessClass.SelectedItem as Class;

                var allAssess = _assessmentService.GetAllAssessments();
                var filtered = allAssess.Where(a => a.ClassID == selectedClass.ClassID || a.ClassID == null).ToList();
                AssessmentsDataGrid.ItemsSource = filtered;
            }
            catch { }
        }
    }
}