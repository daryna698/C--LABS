using System.Security.Cryptography;
using System.Text;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums;

namespace ThemisAppeal.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ThemisContext context)
        {
            context.Database.EnsureCreated();

            // 2. Якщо користувачі вже є — не перезаписуємо
            if (context.Users.Any()) return;

            // --- 4. КАТЕГОРІЇ СПРАВ ---
            var categories = new CaseCategory[]
            {
                // Кримінальні
                new CaseCategory { Name = "Умисне вбивство (ст. 115)", Type = CaseType.Criminal },
                new CaseCategory { Name = "Шахрайство в особливо великих розмірах", Type = CaseType.Criminal },
                new CaseCategory { Name = "Розбійний напад", Type = CaseType.Criminal },
                
                // Цивільні
                new CaseCategory { Name = "Розірвання шлюбу та поділ майна", Type = CaseType.Civil },
                new CaseCategory { Name = "Стягнення аліментів", Type = CaseType.Civil },
                new CaseCategory { Name = "Спадкові спори", Type = CaseType.Civil },
                new CaseCategory { Name = "Визнання права власності", Type = CaseType.Civil },

                // Адміністративні
                new CaseCategory { Name = "Порушення ПДР (ДТП)", Type = CaseType.Administrative },
                new CaseCategory { Name = "Незаконне будівництво", Type = CaseType.Administrative },
                new CaseCategory { Name = "Земельні спори з держорганами", Type = CaseType.Administrative }
            };
            context.CaseCategories.AddRange(categories);
            context.SaveChanges();

            // --- Хешуємо єдиний пароль для всіх: "1234" ---
            string commonPasswordHash = HashPassword("1234");

            // --- 1. АДМІНІСТРАТОР ---
            var admin = new Admin
            {
                Login = "admin",
                PasswordHash = commonPasswordHash,
                FullName = "Ярош Софія Андріївна",
                Role = UserRole.Admin,
                Phone = "+380670000001"
            };
            context.Users.Add(admin);

            // --- 2. СУДДІ (10 осіб) ---
            var judges = new Judge[]
             {
                // Кримінальна палата (Criminal)
                new Judge { Login = "verbytsky", PasswordHash = commonPasswordHash, FullName = "Вербицький Роман Олександрович", Role = UserRole.Judge, Specialization = CaseType.Criminal, CabinetNumber = 301, ExperienceYears = 22, Phone = "+380501111111" },
                new Judge { Login = "savchenko", PasswordHash = commonPasswordHash, FullName = "Савченко Ігор Миколайович", Role = UserRole.Judge, Specialization = CaseType.Criminal, CabinetNumber = 302, ExperienceYears = 15, Phone = "+380502222222" },
                new Judge { Login = "bondar", PasswordHash = commonPasswordHash, FullName = "Бондар Олег Володимирович", Role = UserRole.Judge, Specialization = CaseType.Criminal, CabinetNumber = 303, ExperienceYears = 8, Phone = "+380503333333" },
                new Judge { Login = "kravets", PasswordHash = commonPasswordHash, FullName = "Кравець Тетяна Василівна", Role = UserRole.Judge, Specialization = CaseType.Criminal, CabinetNumber = 304, ExperienceYears = 12, Phone = "+380504444444" },

                // Цивільна палата (Civil)
                new Judge { Login = "levytska", PasswordHash = commonPasswordHash, FullName = "Левицька Ольга Сергіївна", Role = UserRole.Judge, Specialization = CaseType.Civil, CabinetNumber = 201, ExperienceYears = 18, Phone = "+380505555555" },
                new Judge { Login = "gnatyuk", PasswordHash = commonPasswordHash, FullName = "Гнатюк Андрій Петрович", Role = UserRole.Judge, Specialization = CaseType.Civil, CabinetNumber = 202, ExperienceYears = 5, Phone = "+380506666666" },
                new Judge { Login = "stus", PasswordHash = commonPasswordHash, FullName = "Стус Василь Васильович", Role = UserRole.Judge, Specialization = CaseType.Civil, CabinetNumber = 203, ExperienceYears = 25, Phone = "+380507777777" },
                new Judge { Login = "osadcha", PasswordHash = commonPasswordHash, FullName = "Осадча Катерина Юріївна", Role = UserRole.Judge, Specialization = CaseType.Civil, CabinetNumber = 204, ExperienceYears = 7, Phone = "+380508888888" },

                // Адміністративна палата (Administrative)
                new Judge { Login = "zakharchenko", PasswordHash = commonPasswordHash, FullName = "Захарченко Дмитро Ілліч", Role = UserRole.Judge, Specialization = CaseType.Administrative, CabinetNumber = 101, ExperienceYears = 10, Phone = "+380509999999" },
                new Judge { Login = "melnyk", PasswordHash = commonPasswordHash, FullName = "Мельник Вікторія Павлівна", Role = UserRole.Judge, Specialization = CaseType.Administrative, CabinetNumber = 102, ExperienceYears = 9, Phone = "+380500000000" }
              };
            context.Users.AddRange(judges);
            context.SaveChanges();

            // --- 3. СЕКРЕТАР ---
            var secretary = new Secretary
            {
                Login = "sec",
                PasswordHash = commonPasswordHash,
                FullName = "Гончар Марія Олегівна",
                Role = UserRole.Secretary,
                Phone = "+380630000002"
            };
            context.Users.Add(secretary);

            // --- 5. ЗАЛИ ЗАСІДАНЬ ---
            var rooms = new Courtroom[]
            {
                new Courtroom { Name = "Зал №1 (Блакитний)", Capacity = 60, HasVideoConference = true },
                new Courtroom { Name = "Зал №2 (Малий)", Capacity = 15, HasVideoConference = false },
                new Courtroom { Name = "Зал №3 (Конференц)", Capacity = 40, HasVideoConference = true },
                new Courtroom { Name = "Зал №4 (Архівний)", Capacity = 10, HasVideoConference = false },
                new Courtroom { Name = "Зал №5 (VIP)", Capacity = 20, HasVideoConference = true }
            };
            context.Courtrooms.AddRange(rooms);

            var cases = new LegalCase[]
            {
                new LegalCase
                {
                    CaseNumber = "757/101/24",
                    Title = "Справа про шахрайство",
                    Description = "Обвинувачення у фінансових махінаціях",
                    RegistrationDate = DateTime.Now.AddDays(-10),
                    Status = CaseStatus.Registered,
                    JudgeId = judges[0].Id, // Вербицький
                    CategoryId = categories[1].Id // Шахрайство
                },
                new LegalCase
                {
                    CaseNumber = "757/205/24",
                    Title = "Розлучення Петренків",
                    Description = "Позов про поділ майна та опіку над дітьми",
                    RegistrationDate = DateTime.Now.AddDays(-5),
                    Status = CaseStatus.Hearing,
                    JudgeId = judges[4].Id, // Левицька (Цивільний)
                    CategoryId = categories[3].Id // Розірвання шлюбу
                },
                new LegalCase
                {
                    CaseNumber = "757/333/24",
                    Title = "ДТП на Хрещатику",
                    Description = "Оскарження протоколу поліції",
                    RegistrationDate = DateTime.Now.AddDays(-2),
                    Status = CaseStatus.Registered,
                    JudgeId = judges[8].Id, // Захарченко (Адмін)
                    CategoryId = categories[7].Id // ДТП
                },
                new LegalCase
                {
                    CaseNumber = "757/404/24",
                    Title = "Вбивство на Подолі",
                    Description = "Справа особливої важкості",
                    RegistrationDate = DateTime.Now.AddMonths(-1),
                    Status = CaseStatus.Closed,
                    JudgeId = judges[0].Id,
                    CategoryId = categories[0].Id // Вбивство
                },
                new LegalCase
                {
                    CaseNumber = "757/555/24",
                    Title = "Спадщина бабусі",
                    Description = "Спір між родичами за квартиру",
                    RegistrationDate = DateTime.Now.AddDays(-20),
                    Status = CaseStatus.Appeal,
                    JudgeId = judges[5].Id,
                    CategoryId = categories[5].Id // Спадщина
                }
            };
            context.LegalCases.AddRange(cases);
            context.SaveChanges();
        }

        // Допоміжний метод для хешування паролів прямо тут
        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}