using System.Windows;
using System.Windows.Controls;
using CourseWorkManager.Views.Pages; // Переконайся, що папка називається Pages
using CourseWorkManager.Services;
using CourseWorkManager.Entities; // Додай це, щоб бачити клас User

namespace CourseWorkManager.Views
{
    public partial class StudentWindow : Window
    {
        private LogService _logService = new LogService();

        public StudentWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new StudentDashboardPage());
        }

        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainFrame == null) return;
            if (MenuListBox.SelectedItem is ListBoxItem selectedItem && selectedItem.Tag != null)
            {
                switch (selectedItem.Tag.ToString())
                {
                    case "Dashboard":
                        MainFrame.Navigate(new StudentDashboardPage());
                        break;

                    case "AvailableTopics":
                        MainFrame.Navigate(new StudentAvailableTopicsPage());
                        break;

                    case "MyWork":
                        MainFrame.Navigate(new StudentMyWorkPage());
                        break;

                    case "Notifications":
                        if (App.CurrentUser != null)
                        {
                            MainFrame.Navigate(new StudentNotificationsPage(App.CurrentUser));
                        }
                        break;

                    case "Logout":
                        if (App.CurrentUser != null)
                        {
                            _logService.AddLog(App.CurrentUser.Login, "Вихід із системи");
                            App.CurrentUser = null; // Очищаємо користувача при виході
                        }
                        new LoginWindow().Show();
                        this.Close();
                        break;
                }
            }
        }

        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
        }
    }
}