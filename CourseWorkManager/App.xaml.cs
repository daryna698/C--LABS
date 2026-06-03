using System.Linq;
using System.Windows;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;
using QuestPDF.Infrastructure;

namespace CourseWorkManager
{
    public partial class App : Application
    {
        public static User CurrentUser { get; set; }
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            QuestPDF.Settings.License = LicenseType.Community;
            // Автоматичне створення тестового адміна
            using (var db = new AppDbContext())
            {
                // Переконаємося, що база існує
                db.Database.EnsureCreated();

                // Якщо користувачів немає взагалі - додаємо адміна
                if (!db.Users.Any())
                {
                    var admin = new User
                    {
                        FullName = "Корольчук Діана Борисівна",
                        Login = "administratorOA",
                        Password = "OstrohAcademy",
                        Role = UserRole.Admin
                    };

                    db.Users.Add(admin);
                    db.SaveChanges();
                }
            }
        }
    }
}