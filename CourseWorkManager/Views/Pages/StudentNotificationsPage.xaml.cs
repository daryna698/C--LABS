using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;
using CourseWorkManager.Entities;

namespace CourseWorkManager.Views.Pages
{
    public partial class StudentNotificationsPage : Page
    {
        private User _currentUser;

        public StudentNotificationsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            var notifications = new List<NotificationItem>();

            using (var db = new AppDbContext())
            {
                // 1. Шукаємо курсову роботу студента
                // Використовуємо .Include, щоб підтягнути Рецензії та Статус
                var myWork = db.CourseWorks
                    .Include(cw => cw.Reviews)
                    .Include(cw => cw.CourseWorkStatus)
                    .FirstOrDefault(cw => cw.StudentId == _currentUser.Id);

                if (myWork != null)
                {
                    // А. Повідомлення про статус роботи
                    if (myWork.CourseWorkStatus != null)
                    {
                        notifications.Add(new NotificationItem
                        {
                            Title = "Статус оновлено",
                            Message = $"Поточний етап вашої роботи: {myWork.CourseWorkStatus.Name}",
                            DateStr = "Сьогодні",
                            IconKind = "ProgressClock",
                            ColorBrush = Brushes.Blue
                        });
                    }
                    else
                    {
                        // Якщо статусу немає - це теж інфо
                        // ВИПРАВЛЕНО ТУТ: myWork.Title замість myWork.Topic
                        notifications.Add(new NotificationItem
                        {
                            Title = "Роботу розпочато",
                            Message = $"Ви працюєте над темою: \"{myWork.Title}\"",
                            DateStr = "Інфо",
                            IconKind = "FileDocumentEdit",
                            ColorBrush = Brushes.Orange
                        });
                    }

                    // Б. Повідомлення про рецензії (Reviews)
                    if (myWork.Reviews != null && myWork.Reviews.Any())
                    {
                        foreach (var review in myWork.Reviews)
                        {
                            notifications.Add(new NotificationItem
                            {
                                Title = "Нова рецензія",
                                Message = $"Викладач залишив коментар: {review.Text}",
                                DateStr = "Важливо",
                                IconKind = "CommentAlert",
                                ColorBrush = Brushes.Red
                            });
                        }
                    }
                }
                else
                {
                    // Якщо теми немає
                    notifications.Add(new NotificationItem
                    {
                        Title = "Тему не обрано",
                        Message = "Будь ласка, перейдіть у розділ 'Вільні теми' та оберіть тему для курсової.",
                        DateStr = "Зараз",
                        IconKind = "AlertCircle",
                        ColorBrush = Brushes.DarkRed
                    });
                }

                // 2. Системне вітання
                notifications.Add(new NotificationItem
                {
                    Title = "Ласкаво просимо",
                    Message = $"Вітаємо в системі, {_currentUser.FullName}! Успішного навчання.",
                    DateStr = DateTime.Now.ToShortDateString(),
                    IconKind = "HandWave",
                    ColorBrush = Brushes.Green
                });
            }

            // Виводимо список на екран
            if (notifications.Count > 0)
            {
                NotificationsList.ItemsSource = notifications;
                EmptyStatePanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyStatePanel.Visibility = Visibility.Visible;
            }
        }
    }

    // --- ДОПОМІЖНИЙ КЛАС ДЛЯ ВІДОБРАЖЕННЯ (ViewModel) ---
    public class NotificationItem
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string DateStr { get; set; }

        // Назва іконки MaterialDesign (рядок)
        public string IconKind { get; set; }

        // Колір іконки
        public Brush ColorBrush { get; set; }
    }
}