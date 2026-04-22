using MultiVendorSystem.DataAccess;
using MultiVendorSystem.Models;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.Services
{
    public class OrderService
    {
        private readonly OrderRepository _repo = new OrderRepository();
        private readonly ProductService _prodSvc = new ProductService();
        private readonly InvoiceService _invoice = new InvoiceService();

        /// <summary>
        /// Places a customer order.
        /// </summary>
        public Tuple<Order, string> PlaceOrder(
            string customerName, int productId,
            int quantity, decimal paymentAmount)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                return Tuple.Create<Order, string>(null, "Customer name is required.");

            Product product = _prodSvc.GetById(productId);
            if (product == null)
                return Tuple.Create<Order, string>(null, "Product not found.");

            if (!product.IsAvailable)
                return Tuple.Create<Order, string>(null, "Product is out of stock.");

            if (quantity <= 0)
                return Tuple.Create<Order, string>(null, "Quantity must be at least 1.");

            if (quantity > product.Stock)
                return Tuple.Create<Order, string>(
                    null,
                    "Insufficient stock. Available: " + product.Stock + " " + product.Unit + "."
                );

            decimal total = product.Price * quantity;

            if (paymentAmount < total)
                return Tuple.Create<Order, string>(
                    null,
                    "Insufficient payment. Total is PKR " + total.ToString("N2")
                );

            Order order = new Order();
            order.CustomerName = customerName;
            order.ProductId = productId;
            order.VendorId = product.VendorId;
            order.Quantity = quantity;
            order.UnitPrice = product.Price;
            order.TotalAmount = total;
            order.PaymentAmount = paymentAmount;
            order.ProductName = product.Name;
            order.VendorName = product.VendorName;
            order.Unit = product.Unit;
            order.Status = OrderStatus.Pending;

            _repo.Add(order);
            _prodSvc.DeductStock(productId, quantity);

            return Tuple.Create(order, "Order placed successfully.");
        }

        public List<Order> GetVendorOrders(int vendorId)
        {
            return _repo.GetByVendor(vendorId);
        }

        public Tuple<bool, string> ConfirmOrder(int orderId, int vendorId)
        {
            Order order = _repo.GetById(orderId);

            if (order == null || order.VendorId != vendorId)
                return Tuple.Create(false, "Order not found.");

            if (order.Status != OrderStatus.Pending)
                return Tuple.Create(false, "Order is already " + order.Status);

            order.Status = OrderStatus.Confirmed;
            _repo.Update(order);

            return Tuple.Create(true, "Order confirmed.");
        }

        public string GenerateInvoice(Order order)
        {
            return _invoice.GenerateInvoice(order);
        }
    }
}