using System.Windows;
using System.Windows.Controls;
using CourseWorkManager.Views.Pages;
using CourseWorkManager.Services;

namespace CourseWorkManager.Views
{
    public partial class TeacherWindow : Window
    {
        private LogService _logService = new LogService();

        public TeacherWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new TeacherTopicsPage());
        }

        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuListBox.SelectedItem is ListBoxItem selectedItem && selectedItem.Tag != null)
            {
                string tag = selectedItem.Tag.ToString();

                switch (tag)
                {
                    case "MyTopics":
                        MainFrame.Navigate(new TeacherTopicsPage());
                        break;

                    case "Review": 
                        MainFrame.Navigate(new TeacherReviewPage());
                        break;

                    case "Dashboard":
                        MainFrame.Navigate(new TeacherDashboardPage());
                        break;

                    case "Logout":
                        if (App.CurrentUser != null)
                        {
                            _logService.AddLog(App.CurrentUser.Login, "Вихід із системи");
                        }
                        new LoginWindow().Show();
                        this.Close();
                        break;
                }
            }
        }
    }
}