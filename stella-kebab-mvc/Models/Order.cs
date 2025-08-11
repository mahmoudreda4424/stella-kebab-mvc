namespace stella_kebab_mvc.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pending"; // Pending, Preparing, Ready, Delivered
        public decimal TotalPrice { get; set; }
        public string PaymentStatus { get; set; } = "Unpaid"; // Paid, Unpaid
        public string DeliveryAddress { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; } // سعر الوحدة وقت الطلب
    }
}

