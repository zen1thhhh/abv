using System;
using System.Windows.Media;

namespace ArturAyrapetyanMoneyManager.Models
{
    public class ReportItemModel
    {
        public DateTime Date { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }

        public string DateDisplay => Date.ToString("dd.MM.yyyy");
        public string TypeLabel => Type == "Income" ? "Доход" : "Расход";
        public Brush TypeColor => Type == "Income" ? Brushes.Green : Brushes.Red;
    }
}