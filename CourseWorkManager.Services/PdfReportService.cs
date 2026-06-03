using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Database;

namespace CourseWorkManager.Services
{
    public class PdfReportService
    {
        public enum ReportFilterType
        {
            All,            // Всі роботи
            GradedOnly,     // Тільки з оцінками
            UngradedOnly    // Тільки без оцінок
        }

        // ВИПРАВЛЕННЯ: Додано параметр (ReportFilterType filterType)
        public void GenerateReport(ReportFilterType filterType)
        {
            // Налаштування ліцензії (Community - безкоштовно)
            QuestPDF.Settings.License = LicenseType.Community;

            string fileName = $"Zvit_CourseWorks_{DateTime.Now:yyyy-MM-dd_HH-mm}.pdf";
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");

            // Отримуємо дані з бази
            using (var db = new AppDbContext())
            {
                var query = db.CourseWorks
                              .Include(c => c.Student)
                              .Include(c => c.Teacher)
                              .Where(c => c.StudentId != null); // Беремо тільки зайняті теми

                // ЗАСТОСОВУЄМО ФІЛЬТР (тепер filterType існує в контексті методу)
                if (filterType == ReportFilterType.GradedOnly)
                {
                    query = query.Where(c => c.Grade != null);
                }
                else if (filterType == ReportFilterType.UngradedOnly)
                {
                    query = query.Where(c => c.Grade == null);
                }

                var data = query.OrderBy(c => c.Student.FullName).ToList();

                // Якщо даних немає, не створюємо PDF, щоб не було помилок
                if (!data.Any())
                {
                    // Можна кинути виняток, який зловиться в Page
                    throw new Exception("Не знайдено робіт, що відповідають критеріям звіту.");
                }

                // СТВОРЕННЯ ДОКУМЕНТУ
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        // Налаштування сторінки
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12).FontFamily(Fonts.TimesNewRoman));

                        // --- ШАПКА (HEADER) ---
                        page.Header().Row(row =>
                        {
                            // Логотип (якщо файлу немає, просто пропустить)
                            if (File.Exists(logoPath))
                            {
                                row.ConstantItem(60).Image(logoPath);
                            }

                            row.RelativeItem().PaddingLeft(10).Column(col =>
                            {
                                col.Item().Text("Комп'ютерна Академія \"STEP\"").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
                                col.Item().Text("Кафедра розробки програмного забезпечення").FontSize(10).Italic();
                                col.Item().Text($"Дата формування: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(10).FontColor(Colors.Grey.Medium);
                            });
                        });

                        // --- ВМІСТ (CONTENT) ---
                        page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                        {
                            // Заголовок документу
                            col.Item().AlignCenter().Text("ЗВІТНА ВІДОМІСТЬ").FontSize(20).Bold().Underline();

                            string subTitle = filterType == ReportFilterType.GradedOnly ? "(тільки оцінені роботи)" : "";
                            col.Item().AlignCenter().Text($"про виконання курсових робіт {subTitle}").FontSize(14).SemiBold();

                            col.Item().PaddingBottom(20);

                            // Таблиця
                            col.Item().Table(table =>
                            {
                                // Визначення колонок
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(30); // №
                                    columns.RelativeColumn(3);  // Студент
                                    columns.RelativeColumn(4);  // Тема
                                    columns.RelativeColumn(2);  // Викладач
                                    columns.ConstantColumn(50); // Оцінка
                                });

                                // Заголовок таблиці
                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("№");
                                    header.Cell().Element(CellStyle).Text("ПІБ Студента");
                                    header.Cell().Element(CellStyle).Text("Тема роботи");
                                    header.Cell().Element(CellStyle).Text("Керівник");
                                    header.Cell().Element(CellStyle).Text("Бал");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold().Color(Colors.White))
                                                        .Background(Colors.Blue.Darken3)
                                                        .Border(1)
                                                        .BorderColor(Colors.Grey.Lighten1)
                                                        .Padding(5)
                                                        .AlignCenter()
                                                        .AlignMiddle();
                                    }
                                });

                                // Рядки таблиці
                                int index = 1;
                                foreach (var item in data)
                                {
                                    table.Cell().Element(BlockStyle).Text(index++.ToString());
                                    table.Cell().Element(BlockStyle).Text(item.Student?.FullName ?? "Невідомо");
                                    table.Cell().Element(BlockStyle).Text(item.Title);
                                    table.Cell().Element(BlockStyle).Text(item.Teacher?.FullName ?? "-");

                                    // Оцінка жирним і кольором
                                    var gradeText = item.Grade.HasValue ? item.Grade.ToString() : "-";
                                    var gradeColor = (item.Grade ?? 0) >= 90 ? Colors.Green.Darken2 : Colors.Black;

                                    table.Cell().Element(BlockStyle).Text(gradeText).Bold().FontColor(gradeColor).AlignCenter();

                                    IContainer BlockStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1)
                                                        .BorderColor(Colors.Grey.Lighten2)
                                                        .Padding(5)
                                                        .AlignMiddle();
                                    }
                                }
                            });

                            // Підсумки
                            col.Item().PaddingTop(20).Text($"Всього робіт: {data.Count}").Bold();
                            col.Item().Text($"З них захищено: {data.Count(x => x.Grade != null)}");
                            col.Item().Text($"Середній бал: {(data.Any(x => x.Grade != null) ? data.Where(x => x.Grade != null).Average(x => x.Grade).Value.ToString("F1") : "0")}").Bold();
                        });

                        // --- ПІДВАЛ (FOOTER) ---
                        page.Footer().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Директор навчальної частини: ___________________ / _______________ /");
                                c.Item().PaddingTop(10).Text("М.П.").FontColor(Colors.Grey.Lighten1);
                            });

                            row.RelativeItem().AlignRight().Text(x =>
                            {
                                x.Span("Сторінка ");
                                x.CurrentPageNumber();
                            });
                        });
                    });
                })
                .GeneratePdf(fileName);
            }

            // Автоматично відкрити файл після створення
            Process.Start(new ProcessStartInfo(fileName) { UseShellExecute = true });
        }
    }
}