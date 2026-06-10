using System;

namespace PrivateSchoolProject.Models
{
    public class CalendarItem
    {
        public DateTime Date { get; set; }      // Дата
        public string Time { get; set; }        // Час (або день тижня)
        public string Title { get; set; }       // Назва події
        public string Type { get; set; }        // Тип (Контрольна, Свято)
        public string Description { get; set; } // Деталі (Предмет)
        public string Color { get; set; }       // Колір для краси (Red, Green)
    }
}