using System;

namespace LurieNikitaMoneyManager.Models
{
    public class TransactionModel
    {
        public int Id { get; set; }          // 🔥 ДОБАВЛЕНО: необходимо для удаления
        public DateTime Date { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }     // "Income" или "Expense"
        public double Amount { get; set; }
    }
}