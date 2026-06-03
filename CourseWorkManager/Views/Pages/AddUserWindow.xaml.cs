using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;

namespace CourseWorkManager.Views
{
    public partial class AddUserWindow : Window
    {
        private User _userToEdit = null; // Змінна для збереження юзера, якого редагуємо

        // Конструктор за замовчуванням (для додавання)
        public AddUserWindow()
        {
            InitializeComponent();
            TxtTitle.Text = "Новий Користувач"; // TxtTitle треба додати в XAML
        }

        // ДРУГИЙ КОНСТРУКТОР (для редагування)
        public AddUserWindow(User user)
        {
            InitializeComponent();
            _userToEdit = user;

            // Заповнюємо поля даними
            TxtTitle.Text = "Редагування";
            txtFullName.Text = user.FullName;
            txtLogin.Text = user.Login;
            txtPassword.Text = user.Password;
            cbRole.SelectedIndex = (int)user.Role;

            if (user.Role == UserRole.Student)
            {
                txtGroup.Text = user.GroupName;
                txtGroup.Visibility = Visibility.Visible;
            }
        }

        private void CbRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtGroup == null) return;
            ComboBoxItem selectedItem = (ComboBoxItem)cbRole.SelectedItem;
            if (selectedItem.Content.ToString() == "Студент")
                txtGroup.Visibility = Visibility.Visible;
            else
                txtGroup.Visibility = Visibility.Collapsed;
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtLogin.Text) || cbRole.SelectedItem == null)
            {
                MessageBox.Show("Заповніть основні поля!");
                return;
            }

            using (var db = new AppDbContext())
            {
                // Якщо це РЕДАГУВАННЯ
                if (_userToEdit != null)
                {
                    var userInDb = db.Users.Find(_userToEdit.Id);
                    if (userInDb != null)
                    {
                        userInDb.FullName = txtFullName.Text;
                        userInDb.Login = txtLogin.Text;
                        userInDb.Password = txtPassword.Text; // Можна додати перевірку, щоб не міняти, якщо пусте
                        userInDb.Role = (UserRole)cbRole.SelectedIndex;
                        userInDb.GroupName = (userInDb.Role == UserRole.Student) ? txtGroup.Text : null;

                        // === ЛОГІКА СПОВІЩЕННЯ ===
                        // Якщо змінили дані студента, пишемо лог
                        if (userInDb.Role == UserRole.Student)
                        {
                            db.SystemLogs.Add(new Domain.SystemLog
                            {
                                UserEmail = userInDb.Login, // Використовуємо логін для зв'язку
                                Action = "Редагування профілю",
                                Timestamp = System.DateTime.Now
                            });
                        }
                    }
                }
                // Якщо це ДОДАВАННЯ НОВОГО
                else
                {
                    if (db.Users.Any(u => u.Login == txtLogin.Text))
                    {
                        MessageBox.Show("Такий логін вже існує!");
                        return;
                    }

                    var newUser = new User
                    {
                        FullName = txtFullName.Text,
                        Login = txtLogin.Text,
                        Password = txtPassword.Text,
                        Role = (UserRole)cbRole.SelectedIndex,
                        GroupName = (cbRole.SelectedIndex == 2) ? txtGroup.Text : null
                    };
                    db.Users.Add(newUser);
                }

                db.SaveChanges();
            }

            this.DialogResult = true;
            this.Close();
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}