namespace Order_ManagementApi.Models
{
    // Payment.cs
    public class Payment
    {
        public int PaymentId { get; set; } // Primary Key

        public int OrderId { get; set; } // Foreign Key

        // One Payment → One Order
        public Order Order { get; set; } // Navigation property (single object)

        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
