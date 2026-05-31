using System.Windows.Media;

namespace ArturAyrapetyanMoneyManager.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } 
        public bool IsDefault { get; set; }

        public string TypeLabel => Type == "Income" ? "Доход" : "Расход";
        public Brush TypeColor => Type == "Income" ? Brushes.Green : Brushes.Red;
        public string IsDefaultText => IsDefault ? "Да" : "Нет";
        public bool CanDelete => !IsDefault;
    }
}