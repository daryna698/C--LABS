using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using ThemisAppeal.Data;
using ThemisAppeal.Repositories.Implementations;
using ThemisAppeal.Repositories.Interfaces;
using ThemisAppeal.Services.Implementations;
using ThemisAppeal.Services.Interfaces;
using ThemisAppeal.WPF.Pages;

namespace ThemisAppeal.WPF
{
    public partial class App : Application
    {
        private static IServiceProvider _serviceProvider;

        // ВАЖЛИВО: static дозволяє звертатися до сервісів з будь-якого вікна через App.ServiceProvider
        public static IServiceProvider ServiceProvider => _serviceProvider;

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // 1. База даних
            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=ThemisAppealDb;Trusted_Connection=True;";
            services.AddDbContext<ThemisContext>(options => options.UseSqlServer(connectionString));
            services.AddDbContextFactory<ThemisContext>(options => options.UseSqlServer(connectionString));

            // 2. UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 3. Сервіси
            services.AddTransient<IAuthService, AuthService>(); 
            services.AddTransient<IJudgeService, JudgeService>();
            services.AddTransient<ICaseService, CaseService>();
            services.AddTransient<IBookingService, BookingService>();

            // 4. ВІКНА
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<SecretaryWindow>();
            services.AddTransient<JudgeWindow>();

            services.AddTransient<AddCaseWindow>();
            services.AddTransient<AddHearingWindow>();

            // 5. СТОРІНКИ
            services.AddTransient<CasesPage>();
            services.AddTransient<HearingsPage>();
            services.AddTransient<DashboardPage>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Налаштування мови (Українська)
            var cultureInfo = new CultureInfo("uk-UA");
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag)));

            // Запуск з вікна логіну
            var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Show();
            using (var scope = _serviceProvider.CreateScope())
            {
                // Отримуємо доступ до бази даних через сервіси
                var context = scope.ServiceProvider.GetRequiredService<ThemisContext>();

                try
                {
                    // Цей рядок заповнить базу початковими даними
                    DbInitializer.Initialize(context);
                }
                catch (Exception ex)
                {
                    // Якщо щось піде не так, покажемо помилку, але не впадемо мовчки
                    MessageBox.Show($"Помилка при створенні бази даних: {ex.Message}");
                }
            }
        }
    }
}