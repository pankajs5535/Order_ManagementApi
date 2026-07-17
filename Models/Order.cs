namespace Order_ManagementApi.Models
{
    // Order.cs
    public class Order
    {
        public int OrderId { get; set; } // Primary Key

        public DateTime OrderDate { get; set; }

        public int CustomerId { get; set; } // Foreign Key

        // One Order → One Customer
        public Customer Customer { get; set; } // Navigation property (single object)

        // One Order → Many OrderItems
        public ICollection<OrderItem> OrderItems { get; set; } // Navigation property (collection)

        // One Order → One Payment
        public Payment Payment { get; set; } // Navigation property (single object)
    }
}


/*
 
Property	                Purpose
CustomerId	                Foreign Key
Customer	                Navigation (single relation)
ICollection<OrderItem>  	Navigation (many relation)

*/