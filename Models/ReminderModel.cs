using System;
using System.Windows.Media;

namespace ArturAyrapetyanMoneyManager.Models
{
    public class ReminderModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; } 
        public DateTime RemindDate { get; set; } 
        public bool IsDismissed { get; set; } 

        public string DateDisplay => RemindDate.ToString("dd.MM.yyyy");
        public Brush StatusColor => IsDismissed ? Brushes.Gray : Brushes.Green;
        public string StatusText => IsDismissed ? "Выполнено" : "Ожидает";
    }
}