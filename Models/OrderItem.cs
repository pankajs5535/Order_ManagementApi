namespace Order_ManagementApi.Models
{
    // OrderItem.cs
    public class OrderItem
    {
        public int OrderItemId { get; set; } // Primary Key

        public int OrderId { get; set; } // Foreign Key

        // Many OrderItems → One Order
        public Order Order { get; set; } // Navigation property (single object)

        public int ProductId { get; set; } // Foreign Key

        // Many OrderItems → One Product
        public Product Product { get; set; } // Navigation property (single object)

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
