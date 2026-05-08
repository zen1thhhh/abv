using System.Windows.Media;

namespace LurieNikitaMoneyManager.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // "Income" или "Expense"
        public bool IsDefault { get; set; }

        // Свойства для удобной привязки в XAML
        public string TypeLabel => Type == "Income" ? "Доход" : "Расход";
        public Brush TypeColor => Type == "Income" ? Brushes.Green : Brushes.Red;
        public string IsDefaultText => IsDefault ? "Да" : "Нет";
        public bool CanDelete => !IsDefault;
    }
}