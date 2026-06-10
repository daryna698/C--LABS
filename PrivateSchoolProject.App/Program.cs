using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context; // <-- Переконайтеся, що це посилання працює
using PrivateSchoolProject.Models; // <-- Переконайтеся, що це посилання працює
using System;
using System.Linq;

namespace PrivateSchoolProject.App
{
    public class Program
    {
        // --- ЦЕ "ТОЧКА ВХОДУ", ЯКУ ШУКАЄ C# ---
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- ЕТАП 3: ІНІЦІАЛІЗАЦІЯ ТА ПЕРЕВІРКА ---");

            // Створюємо 'using' для db, який буде жити протягом всієї програми
            using (var db = new SchoolDbContext())
            {
                // Крок 1. Викликаємо наш окремий клас DbInitializer з іншого проекту
                DbInitializer.Seed(db);

                // Крок 2. Виконуємо запити, передаючи той самий 'db'
                RunQueries(db);
            }

            Console.WriteLine("\nРоботу завершено. Натисніть Enter для виходу.");
            Console.ReadLine();
        }
        // ------------------------------------


        // --- ОНОВЛЕНИЙ МЕТОД З 13 ЗАПИТАМІ ---
        // Тепер він приймає 'db' як параметр
        public static void RunQueries(SchoolDbContext db)
        {
            Console.WriteLine("\n[Блок 2] Виконання 13 запитів LINQ...");

            // --- ЗАПИТ 1: Where/FirstOrDefault + Include + OrderBy + Count ---
            Console.WriteLine("\n--- Запит 1: Пошук учнів у класі '5-А' ---");
            var targetClass = db.Classes.Include(c => c.Students).FirstOrDefault(c => c.ClassName == "5-А");
            if (targetClass != null)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"ЗНАЙДЕНО КЛАС: {targetClass.ClassName}, Кількість учнів (Count): {targetClass.Students.Count()}");
                Console.ResetColor();
                foreach (var student in targetClass.Students.OrderBy(s => s.FullName))
                { // OrderBy
                    Console.WriteLine($"  - Учень: {student.FullName} (Алергії: {student.Allergies})");
                }
            }
            else { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Клас '5-А' не знайдено."); Console.ResetColor(); }

            // --- ЗАПИТ 2: Глибоке включення (ThenInclude) ---
            Console.WriteLine("\n--- Запит 2: Пошук оцінок учня 'Петро Петренко' ---");
            var targetStudent = db.Students
                .Include(s => s.Grades).ThenInclude(g => g.Assessment).ThenInclude(a => a.Subject) // ThenInclude
                .FirstOrDefault(s => s.FullName == "Петро Петренко");
            if (targetStudent != null)
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine($"ЗНАЙДЕНО УЧНЯ: {targetStudent.FullName}"); Console.ResetColor();
                foreach (var grade in targetStudent.Grades)
                {
                    Console.WriteLine($"  - Предмет: {grade.Assessment.Subject.SubjectName}, Робота: {grade.Assessment.Title}, Оцінка: {grade.Score} ({grade.Comment})");
                }
            }
            else { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("Учень 'Петро Петренко' не знайдений."); Console.ResetColor(); }

            // --- ЗАПИТ 3: Простий пошук (Find) ---
            Console.WriteLine("\n--- Запит 3: Пошук вчителя за ID=1 (Find) ---");
            var firstTeacher = db.Teachers.Find(1); // Find
            if (firstTeacher != null) { Console.WriteLine($"Знайдено вчителя за ID=1: {firstTeacher.FullName}"); }
            else { Console.WriteLine("Вчителя з ID=1 не знайдено."); }

            // --- ЗАПИТ 4: Агрегація (Average) ---
            Console.WriteLine("\n--- Запит 4: Середній бал учня 'Петро Петренко' (Average) ---");
            if (db.Grades.Any(g => g.Student.FullName == "Петро Петренко"))
            {
                var avgScore = db.Grades.Where(g => g.Student.FullName == "Петро Петренко").Average(g => g.Score); // Average
                Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine($"Середній бал (Average) учня 'Петро Петренко': {avgScore:F2}"); Console.ResetColor();
            }
            else { Console.WriteLine("У цього учня ще немає оцінок для розрахунку."); }

            // --- ЗАПИТ 5: Проекція (Select) ---
            Console.WriteLine("\n--- Запит 5: Список учнів та їх класів (Select) ---");
            var studentList = db.Students.Include(s => s.Class)
                .Select(s => new { StudentName = s.FullName, ClassName = s.Class.ClassName }) // Select (Проекція)
                .ToList();
            foreach (var item in studentList) { Console.WriteLine($"  - Учень: {item.StudentName}, Клас: {item.ClassName}"); }

            // --- (НОВИЙ) ЗАПИТ 6: Групування (GroupBy) та Агрегація (Count) ---
            Console.WriteLine("\n--- Запит 6: Кількість учнів у кожному класі (GroupBy) ---");
            var classesGroup = db.Classes
                .Include(c => c.Students)
                .Select(c => new { // Проекція для групування
                    ClassName = c.ClassName,
                    StudentCount = c.Students.Count() // Count всередині Select
                });
            foreach (var group in classesGroup)
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine($"Клас: {group.ClassName}, Учнів: {group.StudentCount}"); Console.ResetColor();
            }

            // --- (НОВИЙ) ЗАПИТ 7: Фільтрація за відсутністю зв'язку (Where + !Any) ---
            Console.WriteLine("\n--- Запит 7: Вчителі, у яких НЕМАЄ призначених предметів (Where + !Any) ---");
            var teachersWithNoSubjects = db.Teachers
                .Where(t => !t.Subjects.Any() && t.FullName != "Віктор Сергійович") // !Any()
                .ToList();
            foreach (var teacher in teachersWithNoSubjects)
            {
                Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"Вчитель без предметів: {teacher.FullName}"); Console.ResetColor();
            }

            // --- (НОВИЙ) ЗАПИТ 8: "Вирівнювання" колекції (SelectMany) ---
            Console.WriteLine("\n--- Запит 8: УСІ оцінки УСІХ учнів класу '5-А' (SelectMany) ---");
            var allGradesInClass = db.Classes
                .Where(c => c.ClassName == "5-А")
                .SelectMany(c => c.Students) // Вирівнює список учнів
                .SelectMany(s => s.Grades); // Вирівнює список оцінок
            foreach (var grade in allGradesInClass)
            {
                Console.WriteLine($"  - Учень ID: {grade.StudentID}, Оцінка: {grade.Score}");
            }

            // --- (НОВИЙ) ЗАПИТ 9: Пошук за частиною рядка (String.Contains) ---
            Console.WriteLine("\n--- Запит 9: Пошук батьків за номером телефону (Contains) ---");
            var parent = db.Parents.FirstOrDefault(p => p.Phone.Contains("123-45")); // Contains
            if (parent != null) { Console.WriteLine($"Знайдено батьків: {parent.FullName} (Тел: {parent.Phone})"); }

            // --- (НОВИЙ) ЗАПИТ 10: Фільтрація за датою (DateTime) ---
            Console.WriteLine("\n--- Запит 10: Контрольні, дедлайн яких у найближчі 3 дні ---");
            var urgentAssessments = db.Assessments
                .Where(a => a.Deadline > DateTime.Now && a.Deadline <= DateTime.Now.AddDays(3))
                .Include(a => a.Subject);
            foreach (var assess in urgentAssessments)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ТЕРМІНОВО: {assess.Subject.SubjectName} - {assess.Title} (до {assess.Deadline:dd.MM.yyyy})"); Console.ResetColor();
            }

            // --- (НОВИЙ) ЗАПИТ 11: Агрегація (Max) ---
            Console.WriteLine("\n--- Запит 11: Найвища оцінка з 'Алгебри' (Max) ---");
            var maxGrade = db.Grades
                .Where(g => g.Assessment.Subject.SubjectName == "Алгебри")
                .DefaultIfEmpty() // Додаємо це, щоб уникнути помилки, якщо оцінок немає
                .Max(g => (int?)g.Score); // Max (і кастуємо до int? на випадок порожнечі)

            if (maxGrade.HasValue)
            {
                Console.WriteLine($"Найвища оцінка (Max) з 'Алгебри': {maxGrade.Value}");
            }
            else
            {
                Console.WriteLine("Оцінок з 'Алгебри' не знайдено.");
            }

            // --- (НОВИЙ) ЗАПИТ 12: Множинна фільтрація (Multiple Where) ---
            Console.WriteLine("\n--- Запит 12: Учні, у яких є І алергії, І медичні нотатки ---");
            var complexStudents = db.Students
                .Where(s => s.Allergies != "Немає" && s.Allergies != null)
                .Where(s => s.MedicalNotes != "Немає" && s.MedicalNotes != null);
            foreach (var student in complexStudents)
            {
                Console.WriteLine($"  - Учень: {student.FullName} (Алергія: {student.Allergies}, Нотатки: {student.MedicalNotes})");
            }

            // --- (НОВИЙ) ЗАПИТ 13: Перевірка умови (All) ---
            Console.WriteLine("\n--- Запит 13: Чи правда, що ВСІ учні у класі '5-А' мають алергії? (All) ---");
            var allHaveAllergies = db.Classes
                .Where(c => c.ClassName == "5-А")
                .SelectMany(c => c.Students)
                .All(s => s.Allergies != "Немає"); // All
            Console.WriteLine($"Відповідь: {allHaveAllergies}"); // Має бути False
        }
    }
}