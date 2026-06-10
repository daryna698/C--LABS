using PrivateSchoolProject.Context;
using PrivateSchoolProject.Repositories.Implementations;
using PrivateSchoolProject.Services.Implementations;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Windows.Forms;

namespace PrivateSchoolProject.UI
{
    public partial class Form1 : Form
    {
        // Форма знає тільки про Сервіс!
        private readonly IStudentService _studentService;

        public Form1()
        {
            InitializeComponent();

            // --- НАЛАШТУВАННЯ (Mанual Dependency Injection) ---
            // 1. Створюємо контекст БД
            var dbContext = new SchoolDbContext();

            // 2. Створюємо репозиторій (передаємо йому БД)
            var studentRepository = new StudentRepository(dbContext);

            // 3. Створюємо сервіс (передаємо йому репозиторій)
            _studentService = new StudentService(studentRepository);
            // ----------------------------------------------------

            LoadData();
        }

        private void LoadData()
        {
            // Тест: Отримуємо дані через сервіс
            var students = _studentService.GetAllStudents();

            // (Тимчасово) Просто виведемо кількість у заголовок вікна, щоб перевірити
            int count = 0;
            foreach (var s in students) count++;

            this.Text = $"Привітна Школа - Учнів у базі: {count}";
        }
    }
}