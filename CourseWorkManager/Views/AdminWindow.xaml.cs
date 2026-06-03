using System.Windows;
using System.Windows.Controls;
using CourseWorkManager.Views.Pages; // Підключаємо папку зі сторінками

namespace CourseWorkManager.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            // При запуску відкриваємо сторінку користувачів
            MainFrame.Navigate(new AdminHomePage());
        }

        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Перевіряємо, що ми справді щось вибрали і у цього є Tag
            if (MenuListBox.SelectedItem is ListBoxItem selectedItem && selectedItem.Tag != null)
            {
                // Отримуємо "секретне ім'я" сторінки
                string tag = selectedItem.Tag.ToString();

                switch (tag)
                {
                    case "Home":
                        MainFrame.Navigate(new AdminHomePage());
                        break;

                    case "Users":
                        MainFrame.Navigate(new UsersPage());
                        break;

                    case "SystemLog":
                        MainFrame.Navigate(new SystemLogPage());
                        break;

                    case "Settings":
                        MainFrame.Navigate(new AdminSettingsPage());
                        break;

                    case "Logout":
                        new LoginWindow().Show();
                        this.Close();
                        break;
                }
            }
        }

        private void Button_Logout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}