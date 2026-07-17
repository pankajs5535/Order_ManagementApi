namespace Order_ManagementApi.Models
{
    // Product.cs
    public class Product
    {
        public int ProductId { get; set; } // Primary Key
        public string Name { get; set; }
        public decimal Price { get; set; }

        // One Product → Many OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } // Navigation property (collection)
    }
}
