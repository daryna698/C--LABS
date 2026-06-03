using CourseWorkManager.Data;
using CourseWorkManager.Database;
using CourseWorkManager.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CourseWorkManager.Services
{
    public class LogService
    {
        // Метод для запису події
        public void AddLog(string userEmail, string action)
        {
            using (var context = new AppDbContext())
            {
                var log = new SystemLog
                {
                    UserEmail = userEmail,
                    Action = action,
                    Timestamp = DateTime.Now
                };

                context.SystemLogs.Add(log);
                context.SaveChanges();
            }
        }

        // Метод для отримання всіх записів (для Адміна)
        public List<SystemLog> GetAllLogs()
        {
            using (var context = new AppDbContext())
            {
                // Сортуємо: найновіші зверху
                return context.SystemLogs.OrderByDescending(x => x.Timestamp).ToList();
            }
        }
    }
}