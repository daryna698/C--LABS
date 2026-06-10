using PrivateSchoolProject.Models;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PrivateSchoolProject.Services.Implementations
{
    public class MoodleService : IMoodleService
    {
        public string ExportGradesToMoodle(IEnumerable<Grade> grades)
        {
            // 1. Формуємо дані
            var exportData = new List<object>();
            foreach (var g in grades)
            {
                exportData.Add(new
                {
                    course = g.Assessment.Subject.SubjectName,
                    student = g.Student.FullName,
                    grade = g.Score,
                    comment = g.Comment,
                    date = DateTime.Now
                });
            }

            // 2. Створюємо JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(exportData, jsonOptions);

            // 3. Зберігаємо файл
            string fileName = $"moodle_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

            File.WriteAllText(path, jsonString);

            // 4. ПОВЕРТАЄМО шлях до файлу (замість показу вікна)
            return path;
        }
    }
}