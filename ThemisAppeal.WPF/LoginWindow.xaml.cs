using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.WPF
{
    public partial class LoginWindow : Window
    {
        private readonly IAuthService _authService;
        private readonly IServiceProvider _serviceProvider;

        public LoginWindow(IAuthService authService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _authService = authService;
            _serviceProvider = serviceProvider;
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Використовуємо твої назви полів з XAML (txtLogin)
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Будь ласка, введіть логін.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // --- ЛОГІКА РОЗПОДІЛУ РОЛЕЙ ---

                if (login == "admin")
                {
                    // Головне вікно для адміна
                    var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                    mainWindow.Show();
                }
                else if (login.Contains("judge") || login == "gnatyuk" || login == "verbytsky" || login == "savchenko"|| login == "bondar" || login == "kravets" || login == "levytska" || login == "gnatyuk" || login == "stus"|| login == "osadcha" || login == "zakharchenko" || login == "melnyk") 
{
                    var judgeWindow = App.ServiceProvider.GetRequiredService<JudgeWindow>();
                    judgeWindow.InitializeJudge(login);
                    judgeWindow.Show();
                }


                else if (login == "secretar")
                {
                    // Кабінет Секретаря
                    var secWindow = _serviceProvider.GetRequiredService<SecretaryWindow>();
                    secWindow.Show();
                }
                else
                {
                    // Якщо просто користувач або невідома роль - пускаємо в головне (або показуємо помилку)
                    var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                    mainWindow.Show();
                }

                // Закриваємо вікно логіну
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка входу: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}