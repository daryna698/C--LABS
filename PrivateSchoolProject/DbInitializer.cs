using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject
{
    public static class DbInitializer
    {
        public static void Seed(SchoolDbContext db)
        {
            Console.WriteLine("\n[Seed] Починаємо наповнення бази даних...");

            // Перевірка: якщо дані є, виходимо
            if (db.Subjects.Any()) return;

            // ==========================================
            // 1. ВЧИТЕЛІ (Список)
            // ==========================================
            var teachers = new List<Teacher>
            {
                new Teacher { FullName = "Олена Володимирівна", Position = "Математика", Email = "olena.petrivna@school.com" },      // [0]
                new Teacher { FullName = "Дмитро Олегович", Position = "Вчитель Інформатики", Email = "dmytro.it@school.com" },      // [1]
                new Teacher { FullName = "Валентина Миколаївна", Position = "Вчитель Географії", Email = "valentina.geo@school.com" }, // [2]
                new Teacher { FullName = "Микола Богданович", Position = "Вчитель Історії", Email = "mukola.hist@school.com" },      // [3]
                new Teacher { FullName = "Катерина Олександрівна", Position = "Вчитель Мистецтва", Email = "katerina.art@school.com" }, // [4]
                new Teacher { FullName = "Дарина Федорівна", Position = "Вчитель Біології", Email = "daryna.bio@school.com" },       // [5]
                new Teacher { FullName = "Кароліна Борисівна", Position = "Вчитель Англійської мови", Email = "karolina.eng@school.com" }, // [6]
                new Teacher { FullName = "Діана Борисівна", Position = "Вчитель Української мови", Email = "diana.ukr@school.com" },   // [7]
                new Teacher { FullName = "Андрій Анатолійович", Position = "Вчитель Фізики", Email = "andriy.phys@school.com" },       // [8]
                new Teacher { FullName = "Андрій Миколайович", Position = "Вчитель Фізичної культури", Email = "andriy.sport@school.com" } // [9]
            };
            db.Teachers.AddRange(teachers);
            db.SaveChanges();

            // ==========================================
            // 2. КЛАСИ
            // ==========================================
            // Ми беремо вчителів по номеру у списку вище (починаючи з 0)
            var classes = new List<Class>
            {
                new Class { ClassName = "5-А", MainTeacher = teachers[0] }, // Математик
                new Class { ClassName = "5-Б", MainTeacher = teachers[7] }, // Укр. мова
                new Class { ClassName = "6-А", MainTeacher = teachers[5] }, // Біолог
                new Class { ClassName = "6-Б", MainTeacher = teachers[6] }, // Англієць
                new Class { ClassName = "7-А", MainTeacher = teachers[3] }, // Історик
                new Class { ClassName = "7-Б", MainTeacher = teachers[4] }, // Мистецтво
                new Class { ClassName = "8-А", MainTeacher = teachers[8] }, // Фізик
                new Class { ClassName = "8-Б", MainTeacher = teachers[1] }, // Інформатик
                new Class { ClassName = "9-А", MainTeacher = teachers[0] }, // Математик (Директор)
                new Class { ClassName = "9-Б", MainTeacher = teachers[5] }, // Біолог
                new Class { ClassName = "10-А (Фіз-Мат)", MainTeacher = teachers[8] }, // Фізик
                new Class { ClassName = "10-Б (Гуманітарний)", MainTeacher = teachers[6] }, // Англієць
                new Class { ClassName = "11-А", MainTeacher = teachers[0] }, // Математик
                new Class { ClassName = "11-Б", MainTeacher = teachers[3] }  // Історик
            };
            db.Classes.AddRange(classes);
            db.SaveChanges();

            // ==========================================
            // 3. ПРЕДМЕТИ
            // ==========================================
            var subjects = new List<Subject>
            {
                // Точні [0-5]
                new Subject { SubjectName = "Алгебра", MainTeacher = teachers[0] },      // [0]
                new Subject { SubjectName = "Геометрія", MainTeacher = teachers[0] },    // [1]
                new Subject { SubjectName = "Фізика", MainTeacher = teachers[8] },       // [2]
                new Subject { SubjectName = "Астрономія", MainTeacher = teachers[8] },   // [3]
                new Subject { SubjectName = "Інформатика", MainTeacher = teachers[1] },  // [4]
                new Subject { SubjectName = "Робототехніка", MainTeacher = teachers[1] },// [5]

                // Природничі [6-8]
                new Subject { SubjectName = "Біологія", MainTeacher = teachers[5] },     // [6]
                new Subject { SubjectName = "Хімія", MainTeacher = teachers[5] },        // [7]
                new Subject { SubjectName = "Географія", MainTeacher = teachers[2] },    // [8]

                // Гуманітарні [9-14]
                new Subject { SubjectName = "Українська мова", MainTeacher = teachers[7] }, // [9]
                new Subject { SubjectName = "Українська література", MainTeacher = teachers[7] }, // [10]
                new Subject { SubjectName = "Англійська мова", MainTeacher = teachers[6] }, // [11]
                new Subject { SubjectName = "Французька мова", MainTeacher = teachers[6] }, // [12] (дав англійцю, щоб не падало)
                new Subject { SubjectName = "Історія України", MainTeacher = teachers[3] }, // [13]
                new Subject { SubjectName = "Всесвітня Історія", MainTeacher = teachers[3] }, // [14]
                new Subject { SubjectName = "Правознавство", MainTeacher = teachers[3] },   // [15]

                // Інше [16-17]
                new Subject { SubjectName = "Мистецтво", MainTeacher = teachers[4] },       // [16]
                new Subject { SubjectName = "Фізична Культура", MainTeacher = teachers[9] } // [17]
            };
            db.Subjects.AddRange(subjects);
            db.SaveChanges();

            // ==========================================
            // 4. ЗАВДАННЯ
            // ==========================================
            var assessments = new List<Assessment>();
            var today = DateTime.Now;

            // Алгебра (subjects[0])
            assessments.Add(new Assessment { Title = "Лінійні рівняння", Type = "Домашнє завдання", Deadline = today.AddDays(2), Subject = subjects[0], VersionInfo = "Параграф 12" });
            assessments.Add(new Assessment { Title = "Квадратична функція", Type = "Контрольна робота", Deadline = today.AddDays(10), Subject = subjects[0], VersionInfo = "Модуль 1" });

            // Геометрія (subjects[1])
            assessments.Add(new Assessment { Title = "Теорема Піфагора", Type = "Самостійна робота", Deadline = today.AddDays(5), Subject = subjects[1], VersionInfo = "v1" });

            // Фізика (subjects[2])
            assessments.Add(new Assessment { Title = "Кінематика. Лабораторна", Type = "Лабораторна", Deadline = today.AddDays(7), Subject = subjects[2], VersionInfo = "Лаб №3" });
            assessments.Add(new Assessment { Title = "Закони Ньютона", Type = "Тест", Deadline = today.AddDays(3), Subject = subjects[2], VersionInfo = "Google Forms" });

            // Інформатика (subjects[4])
            assessments.Add(new Assessment { Title = "Основи Python. Змінні", Type = "Практична", Deadline = today.AddDays(4), Subject = subjects[4], VersionInfo = "Task 1" });
            assessments.Add(new Assessment { Title = "Створення веб-сайту", Type = "Проект", Deadline = today.AddDays(20), Subject = subjects[4], VersionInfo = "HTML/CSS" });

            // Англійська (subjects[11])
            assessments.Add(new Assessment { Title = "Past Simple vs Present Perfect", Type = "Homework", Deadline = today.AddDays(1), Subject = subjects[11], VersionInfo = "p. 45 ex. 3" });
            assessments.Add(new Assessment { Title = "Essay: My Future Career", Type = "Есе", Deadline = today.AddDays(14), Subject = subjects[11], VersionInfo = "300 words" });

            // Історія (subjects[13] та [14])
            assessments.Add(new Assessment { Title = "Київська Русь", Type = "Реферат", Deadline = today.AddDays(12), Subject = subjects[13], VersionInfo = "Презентація" });
            assessments.Add(new Assessment { Title = "Перша Світова війна", Type = "Семінар", Deadline = today.AddDays(8), Subject = subjects[14], VersionInfo = "Усна доповідь" });

            // Біологія (subjects[6])
            assessments.Add(new Assessment { Title = "Будова клітини", Type = "Лабораторна", Deadline = today.AddDays(6), Subject = subjects[6], VersionInfo = "Мікроскоп" });

            // Мистецтво (subjects[16])
            assessments.Add(new Assessment { Title = "Історія Ренесансу", Type = "Проект", Deadline = today.AddDays(15), Subject = subjects[16], VersionInfo = "Колаж" });

            db.Assessments.AddRange(assessments);
            db.SaveChanges();

            // ==========================================
            // 5. УЧЕНЬ (Фокальчук Борис)
            // ==========================================
            // Шукаємо клас "10-А (Фіз-Мат)" надійно
            var targetClass = classes.FirstOrDefault(c => c.ClassName.Contains("10-А")) ?? classes[0];

            var demoStudent = new Student
            {
                FullName = "Фокальчук Борис Олександрович",
                Class = targetClass,
                Email = "borys.fk@prt.com",
                Allergies = "Немає",
                MedicalNotes = "Здоровий"
            };
            db.Students.Add(demoStudent);
            db.SaveChanges();

            Console.WriteLine("УСПІХ! База наповнена надійно.");
        }
    }
}