using System;
using System.Collections.Generic;
using System.Text.RegularExpressions; // <--- ВАЖЛИВО! Додай це
using System.Windows;
using CourseWorkManager.Database;
using CourseWorkManager.Domain;
using CourseWorkManager.Entities;

namespace CourseWorkManager.Views.Windows
{
    public partial class BulkAddTopicsWindow : Window
    {
        public BulkAddTopicsWindow()
        {
            InitializeComponent();
            // Ставимо дедлайн за замовчуванням (наприклад, +2 місяці від сьогодні)
            TopicDatePicker.SelectedDate = DateTime.Now.AddMonths(2);
        }

        private void Button_Save_Click(object sender, RoutedEventArgs e)
        {
            string text = TxtTopicsList.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Текст пустий!");
                return;
            }

            // Отримуємо обрану дату
            DateTime selectedDeadline = TopicDatePicker.SelectedDate ?? DateTime.Now.AddMonths(2);

            using (var db = new AppDbContext())
            {
                int count = 0;

                // Розбиваємо текст на рядки
                var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                string currentTitle = "";
                string currentDescription = "";

                foreach (var line in lines)
                {
                    string trimmedLine = line.Trim();

                    // Перевіряємо, чи починається рядок з цифри і крапки (наприклад "1. ", "10. ")
                    // Це означає, що почалася НОВА тема
                    if (Regex.IsMatch(trimmedLine, @"^\d+\."))
                    {
                        // Якщо ми вже читали якусь тему до цього - зберігаємо її
                        if (!string.IsNullOrEmpty(currentTitle))
                        {
                            SaveTopic(db, currentTitle, currentDescription, selectedDeadline);
                            count++;
                        }

                        // Починаємо нову тему
                        // Беремо назву (сам рядок), а опис очищаємо
                        currentTitle = trimmedLine;
                        currentDescription = "";
                    }
                    else
                    {
                        // Якщо це не заголовок - значить це продовження опису поточної теми
                        if (!string.IsNullOrEmpty(currentTitle))
                        {
                            currentDescription += trimmedLine + "\n";
                        }
                    }
                }

                // Зберігаємо останню тему (бо цикл закінчився)
                if (!string.IsNullOrEmpty(currentTitle))
                {
                    SaveTopic(db, currentTitle, currentDescription, selectedDeadline);
                    count++;
                }

                db.SaveChanges();
                MessageBox.Show($"Успішно імпортовано {count} тем з описами!", "Результат");
            }

            DialogResult = true;
        }

        // Допоміжний метод збереження
        private void SaveTopic(AppDbContext db, string title, string description, DateTime? deadline)
        {
            var newTopic = new CourseWork
            {
                Title = title, // Наприклад "1. Система управління..."
                Description = description.Trim(), // Весь текст (контекст, кейси, бд)
                Deadline = deadline,
                TeacherId = App.CurrentUser.Id,
                Status = "Вільна"
            };
            db.CourseWorks.Add(newTopic);
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}