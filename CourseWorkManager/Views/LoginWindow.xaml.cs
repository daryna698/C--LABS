using System.Linq;
using System.Windows;
using CourseWorkManager.Data;       // <--- Або .Database, як у тебе було раніше
using CourseWorkManager.Database;
using CourseWorkManager.Domain;     // <--- Або .Entities
using CourseWorkManager.Entities;
using CourseWorkManager.Services;

namespace CourseWorkManager.Views
{
    public partial class LoginWindow : Window
    {
        private LogService _logService = new LogService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Login_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Будь ласка, введіть логін та пароль!");
                return;
            }

            using (var db = new AppDbContext())
            {
                // Шукаємо користувача
                var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    App.CurrentUser = user;

                    // 1. ЗАПИСУЄМО В ЛОГ (Успішний вхід)
                    _logService.AddLog(user.Login, "Користувач увійшов у систему");

                    Hide();

                    // Перевірка ролі (Enum)
                    if (user.Role == UserRole.Admin)
                    {
                        new AdminWindow().Show();
                    }
                    else if (user.Role == UserRole.Student)
                    {
                        new StudentWindow().Show();
                    }
                    else
                    {
                        new TeacherWindow().Show();
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Невірний логін або пароль", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}