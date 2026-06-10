using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using System;
using System.Linq;

namespace PrivateSchoolProject.App
{
    public static class DbInitializer
    {
        // Ми зробили цей метод статичним, щоб не створювати екземпляр класу
        // Він приймає "контекст" (db) як параметр з Program.cs
        public static void Seed(SchoolDbContext db)
        {
            Console.WriteLine("\n[Блок 1] Перевірка та ініціалізація даних (Seed)...");

            // Перевіряємо, чи існують дані, щоб не додавати їх двічі
            if (!db.Students.Any(s => s.FullName == "Петро Петренко"))
            {
                Console.WriteLine("База даних порожня. Додаємо тестові дані...");

                // 1. Створюємо Вчителя
                var newTeacher = new Teacher { FullName = "Олена Іванівна", Position = "Класний керівник" };
                var teacher2 = new Teacher { FullName = "Віктор Сергійович", Position = "Вчитель Фізики" };

                // 2. Створюємо Клас
                var newClass = new Class { ClassName = "5-А", MainTeacher = newTeacher };
                var class6B = new Class { ClassName = "6-Б", MainTeacher = teacher2 };

                // 3. Створюємо Учнів
                var newStudent = new Student { FullName = "Петро Петренко", Class = newClass, Allergies = "Арахіс", MedicalNotes = "Звільнений від бігу" };
                var student2 = new Student { FullName = "Марія Іваненко", Class = newClass, Allergies = "Немає", MedicalNotes = "Немає" };
                var student3 = new Student { FullName = "Іван Сидоренко", Class = class6B, Allergies = "Пил", MedicalNotes = "Немає" };

                // 4. Створюємо Батьків
                var newParent = new Parent { FullName = "Петренко І. О.", Phone = "050-123-45-67", Student = newStudent };

                // 5. Створюємо Предмети
                var subjAlgebra = new Subject { SubjectName = "Алгебра", MainTeacher = newTeacher };
                var subjPhysics = new Subject { SubjectName = "Фізика", MainTeacher = teacher2 };
                var subjHistory = new Subject { SubjectName = "Історія", MainTeacher = newTeacher };

                // 6. Створюємо Контрольні
                var assessAlgebra1 = new Assessment { Title = "Модуль 1: Рівняння", Type = "Модуль", Deadline = DateTime.Now.AddDays(7), Subject = subjAlgebra, VersionInfo = "v1.0" };
                var assessPhysics1 = new Assessment { Title = "Лаб 1: Оптика", Type = "Лабораторна", Deadline = DateTime.Now.AddDays(3), Subject = subjPhysics, VersionInfo = "v1.0" };

                // 7. Створюємо Оцінки
                var grade1 = new Grade { Score = 10, Comment = "Добре", Student = newStudent, Assessment = assessAlgebra1 };
                var grade2 = new Grade { Score = 8, Comment = "Можна краще", Student = student2, Assessment = assessAlgebra1 };
                var grade3 = new Grade { Score = 12, Comment = "Відмінно", Student = newStudent, Assessment = assessPhysics1 };

                // Додаємо ВСЕ в базу
                db.Teachers.AddRange(newTeacher, teacher2);
                db.Classes.AddRange(newClass, class6B);
                db.Students.AddRange(newStudent, student2, student3);
                db.Parents.Add(newParent);
                db.Subjects.AddRange(subjAlgebra, subjPhysics, subjHistory);
                db.Assessments.AddRange(assessAlgebra1, assessPhysics1);
                db.Grades.AddRange(grade1, grade2, grade3);

                // Зберігаємо зміни
                db.SaveChanges();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("УСПІХ! Тестові дані успішно збережено.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Тестові дані вже існують у базі.");
                Console.ResetColor();
            }
        }
    }
}