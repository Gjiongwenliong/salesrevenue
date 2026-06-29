using System;

namespace Sales.Models
{
    public class SalesRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public decimal BeverageRevenue { get; set; }
        public decimal CashReceived { get; set; }
        public decimal FoodRevenue { get; set; }
        public string? OrderNo { get; set; }
        public string? ProductName { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
