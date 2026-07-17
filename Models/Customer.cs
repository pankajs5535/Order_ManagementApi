namespace Order_ManagementApi.Models
{
    // Customer.cs
    public class Customer
    {
        public int CustomerId { get; set; } // Primary Key

        public string Name { get; set; }
        public string Email { get; set; }

        // One Customer → Many Orders
        public ICollection<Order> Orders { get; set; } // Navigation property (collection)
    }
}
