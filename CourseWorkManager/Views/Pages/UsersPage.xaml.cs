using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using Microsoft.Win32;              // Для діалогів відкриття/збереження
using ClosedXML.Excel;              // Бібліотека для Excel
using CourseWorkManager.Database;
using CourseWorkManager.Entities;
// using CourseWorkManager.Views.Windows; // Розкоментуй, якщо AddUserWindow в окремій папці

namespace CourseWorkManager.Views.Pages
{
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (var db = new AppDbContext())
            {
                var users = db.Users.OrderByDescending(u => u.Id).ToList();
                UsersGrid.ItemsSource = users;
            }
        }

        private void Button_Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
        private void Button_Edit_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;

            using (var db = new AppDbContext())
            {
                var user = db.Users.Find(userId);
                if (user != null)
                {
                    // Передаємо знайденого юзера в конструктор
                    AddUserWindow editWindow = new AddUserWindow(user);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadUsers(); // Оновлюємо таблицю після змін
                    }
                }
            }
        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;
            if (MessageBox.Show("Видалити цього користувача?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                        LoadUsers();
                    }
                }
            }
        }

        private void TextBox_Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            var text = ((TextBox)sender).Text.ToLower();
            using (var db = new AppDbContext())
            {
                UsersGrid.ItemsSource = db.Users
                    .Where(u => u.FullName.ToLower().Contains(text) || u.Login.ToLower().Contains(text))
                    .ToList();
            }
        }

        private void Button_AddUser_Click(object sender, RoutedEventArgs e)
        {
            AddUserWindow addWindow = new AddUserWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        // === 1. ЕКСПОРТ В EXCEL (ЗБЕРЕГТИ) ===
        // Відкриває меню при кліку на кнопку
        private void BtnExport_OpenMenu_Click(object sender, RoutedEventArgs e)
        {
            (sender as Button).ContextMenu.IsOpen = true;
        }

        private void ExportAll_Click(object sender, RoutedEventArgs e) => ExportData(UserRole.Admin, true); // true = всі
        private void ExportStudents_Click(object sender, RoutedEventArgs e) => ExportData(UserRole.Student, false);
        private void ExportTeachers_Click(object sender, RoutedEventArgs e) => ExportData(UserRole.Teacher, false);

        // Універсальний метод експорту
        private void ExportData(UserRole roleFilter, bool exportAll)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "Users_Export.xlsx" };
                if (saveDialog.ShowDialog() == true)
                {
                    using (var db = new AppDbContext())
                    {
                        // Фільтрація даних
                        var query = db.Users.AsQueryable();

                        if (!exportAll)
                        {
                            query = query.Where(u => u.Role == roleFilter);
                        }

                        var users = query.ToList();

                        // Створення Excel (використовуючи твій код ClosedXML)
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Users");
                            ws.Cell(1, 1).Value = "Login";
                            ws.Cell(1, 2).Value = "Password";
                            ws.Cell(1, 3).Value = "FullName";
                            ws.Cell(1, 4).Value = "Role";
                            ws.Cell(1, 5).Value = "Group";
                            ws.Range("A1:E1").Style.Font.Bold = true;

                            int row = 2;
                            foreach (var u in users)
                            {
                                ws.Cell(row, 1).Value = u.Login;
                                ws.Cell(row, 2).Value = u.Password;
                                ws.Cell(row, 3).Value = u.FullName;
                                ws.Cell(row, 4).Value = u.Role.ToString();
                                ws.Cell(row, 5).Value = u.GroupName;
                                row++;
                            }
                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(saveDialog.FileName);
                            MessageBox.Show($"Експортовано записів: {users.Count}");
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        // === 2. ІМПОРТ З EXCEL (ЗАВАНТАЖИТИ) ===
        private void Button_Import_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openDialog = new OpenFileDialog { Filter = "Excel Files|*.xlsx" };

                if (openDialog.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook(openDialog.FileName))
                    {
                        var ws = workbook.Worksheet(1); // Перша сторінка
                        var rows = ws.RowsUsed().Skip(1); // Пропускаємо заголовок (перший рядок)

                        int added = 0;
                        int skipped = 0;

                        using (var db = new AppDbContext())
                        {
                            foreach (var row in rows)
                            {
                                try
                                {
                                    // Читаємо дані по колонкам (1, 2, 3...)
                                    string login = row.Cell(1).GetValue<string>();
                                    string pass = row.Cell(2).GetValue<string>();
                                    string name = row.Cell(3).GetValue<string>();
                                    string roleStr = row.Cell(4).GetValue<string>();
                                    string group = row.Cell(5).GetValue<string>();

                                    // Пропускаємо пусті рядки
                                    if (string.IsNullOrWhiteSpace(login)) continue;

                                    // Перевіряємо, чи такий логін вже є
                                    if (db.Users.Any(u => u.Login == login))
                                    {
                                        skipped++;
                                        continue;
                                    }

                                    // Визначаємо роль
                                    UserRole role = UserRole.Student; // За замовчуванням
                                    if (!string.IsNullOrEmpty(roleStr))
                                    {
                                        if (roleStr.ToLower().Contains("teach") || roleStr.ToLower().Contains("викл")) role = UserRole.Teacher;
                                        if (roleStr.ToLower().Contains("admin") || roleStr.ToLower().Contains("адмін")) role = UserRole.Admin;
                                    }

                                    var newUser = new User
                                    {
                                        Login = login,
                                        Password = pass,
                                        FullName = name,
                                        Role = role,
                                        GroupName = group
                                    };

                                    db.Users.Add(newUser);
                                    added++;
                                }
                                catch
                                {
                                    skipped++;
                                }
                            }
                            db.SaveChanges();
                        }

                        LoadUsers(); // Оновлюємо таблицю на екрані
                        MessageBox.Show($"Готово!\nДодано: {added}\nПропущено (вже існують): {skipped}", "Результат імпорту");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка читання файлу: {ex.Message}\nПереконайтесь, що файл не відкритий в Excel.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}