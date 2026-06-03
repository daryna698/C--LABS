using System;
using System.Linq; // Додано для FirstOrDefault
using System.Windows;
using Microsoft.EntityFrameworkCore; // Додано для Include
using CourseWorkManager.Database;
using CourseWorkManager.Domain;
using CourseWorkManager.Entities;

namespace CourseWorkManager.Views
{
    public partial class AddTopicWindow : Window
    {
        // Змінна для зберігання теми, якщо ми редагуємо
        private CourseWork _topicToEdit = null;

        // Конструктор 1: Для СТВОРЕННЯ (пустий)
        public AddTopicWindow()
        {
            InitializeComponent();
            TxtHeader.Text = "Нова тема";
            BtnSave.Content = "Створити";
            dpDeadline.SelectedDate = DateTime.Now.AddMonths(1);
        }

        // Конструктор 2: Для РЕДАГУВАННЯ (приймає тему)
        public AddTopicWindow(CourseWork topic)
        {
            InitializeComponent();
            _topicToEdit = topic;

            // Змінюємо заголовки
            TxtHeader.Text = "Редагування теми";
            BtnSave.Content = "Зберегти зміни";
            this.Title = "Редагування";

            // Заповнюємо поля даними
            txtTitle.Text = topic.Title;
            txtDescription.Text = topic.Description;
            dpDeadline.SelectedDate = topic.Deadline;
        }

        private void Button_Create_Click(object sender, RoutedEventArgs e)
        {
            // Валідація
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || dpDeadline.SelectedDate == null)
            {
                MessageBox.Show("Вкажіть назву теми та дедлайн!");
                return;
            }

            using (var db = new AppDbContext())
            {
                // === СЦЕНАРІЙ 1: РЕДАГУВАННЯ ===
                if (_topicToEdit != null)
                {
                    // Шукаємо тему в базі та підвантажуємо Студента (Include), 
                    // щоб знати, кому надсилати сповіщення
                    var topicInDb = db.CourseWorks
                                      .Include(cw => cw.Student)
                                      .FirstOrDefault(cw => cw.Id == _topicToEdit.Id);

                    if (topicInDb != null)
                    {
                        // 1. Оновлюємо дані теми
                        topicInDb.Title = txtTitle.Text;
                        topicInDb.Description = txtDescription.Text;
                        topicInDb.Deadline = dpDeadline.SelectedDate.Value;

                        // TeacherId та Status не змінюємо при простому редагуванні

                        // 2. Логіка сповіщення студента
                        if (topicInDb.Student != null)
                        {
                            // Створюємо запис у логах (сповіщеннях)
                            var log = new SystemLog
                            {
                                UserEmail = topicInDb.Student.Login, // Використовуємо Login як ідентифікатор
                                Action = $"Викладач оновив вашу тему: '{topicInDb.Title}'. Перевірте опис та дедлайн.",
                                Timestamp = DateTime.Now
                            };

                            db.SystemLogs.Add(log);
                        }
                    }
                }
                // === СЦЕНАРІЙ 2: СТВОРЕННЯ НОВОЇ ===
                else
                {
                    CourseWork newWork = new CourseWork
                    {
                        Title = txtTitle.Text,
                        Description = txtDescription.Text,
                        Deadline = dpDeadline.SelectedDate.Value,
                        Status = "Вільна",
                        TeacherId = App.CurrentUser.Id
                    };
                    db.CourseWorks.Add(newWork);
                }

                // Зберігаємо всі зміни (і редагування теми, і новий лог, або нову тему)
                db.SaveChanges();
            }

            MessageBox.Show("Зміни успішно збережено!");
            this.DialogResult = true;
            this.Close();
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}