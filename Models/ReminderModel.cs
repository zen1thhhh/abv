using System;
using System.Windows.Media;

namespace LurieNikitaMoneyManager.Models
{
    public class ReminderModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }

        // В базе это RemindAt, но в UI удобнее называть Date или RemindDate
        public DateTime RemindDate { get; set; }

        public bool IsDismissed { get; set; }

        // Свойства для удобного биндинга в XAML
        public string DateDisplay => RemindDate.ToString("dd.MM.yyyy");
        public Brush StatusColor => IsDismissed ? Brushes.Gray : Brushes.Green;
        public string StatusText => IsDismissed ? "Выполнено" : "Ожидает";
    }
}