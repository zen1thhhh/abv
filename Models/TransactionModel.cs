using System;

namespace ArturAyrapetyanMoneyManager.Models
{
    public class TransactionModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string CategoryName { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }
        public string Currency { get; set; } = "RUB"; 
    }
}