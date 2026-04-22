using System;

namespace MultiVendorSystem.Models
{
    // ══════════════════════════════════════════════════════════════════════════
    //  Category
    // ══════════════════════════════════════════════════════════════════════════
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int VendorId { get; set; }

        public override string ToString() =>
            $"[{CategoryId}] {Name} - {Description}";
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Product
    // ══════════════════════════════════════════════════════════════════════════
    public class Product
    {
        private decimal _price;
        private int _stock;

        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = "units";
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }

        public int Stock
        {
            get => _stock;
            set
            {
                _stock = value < 0 ? 0 : value;
                IsAvailable = _stock > 0;
            }
        }

        public string StockDisplay =>
            IsAvailable ? $"{Stock} {Unit}" : "Out of Stock";

        public override string ToString() =>
            $"[{ProductId}] {Name} | PKR {Price:N2} | Stock: {StockDisplay} | Category: {CategoryName}";
    }

    // ══════════════════════════════════════════════════════════════════════════
    //  Order  (status uses enum for type safety)
    // ══════════════════════════════════════════════════════════════════════════
    public enum OrderStatus { Pending, Confirmed, Cancelled }

    public class Order
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaymentAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Unit { get; set; } = "units";

        public decimal Change => PaymentAmount - TotalAmount;

        public override string ToString() =>
            $"Order #{OrderId} | {CustomerName} | {ProductName} x{Quantity} | " +
            $"PKR {TotalAmount:N2} | {Status}";
    }
}