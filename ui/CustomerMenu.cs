using MultiVendorSystem.Helpers;
using MultiVendorSystem.Models;
using MultiVendorSystem.Services;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.UI
{
    /// <summary>
    /// All customer-facing console screens (no login required).
    /// </summary>
    public class CustomerMenu
    {
        private readonly VendorService _vendorSvc = new VendorService();
        private readonly CategoryService _catSvc = new CategoryService();
        private readonly ProductService _prodSvc = new ProductService();
        private readonly OrderService _orderSvc = new OrderService();

        // ════════════════════════════════════════════════════════════════════
        //  Entry point
        // ════════════════════════════════════════════════════════════════════
        public void Show()
        {
            while (true)
            {
                ConsoleUI.Header("CUSTOMER PORTAL");
                ConsoleUI.MenuItem(1, "Browse All Products");
                ConsoleUI.MenuItem(2, "Browse by Category");
                ConsoleUI.MenuItem(3, "Search Product by Name");
                ConsoleUI.MenuItem(4, "View Product Details");
                ConsoleUI.MenuItem(5, "Purchase a Product");
                ConsoleUI.MenuItem(0, "Back to Main Menu");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: BrowseAll(); break;
                    case 2: BrowseByCategory(); break;
                    case 3: SearchProducts(); break;
                    case 4: ProductDetails(); break;
                    case 5: PurchaseProduct(); break;
                    case 0: return;
                    default: ConsoleUI.Error("Invalid choice."); break;
                }
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  Browse All Products
        // ════════════════════════════════════════════════════════════════════
        private void BrowseAll()
        {
            ConsoleUI.Header("ALL PRODUCTS");
            var products = _prodSvc.GetAll();
            PrintProductTable(products);
            ConsoleUI.PressAnyKey();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Browse by Category
        // ════════════════════════════════════════════════════════════════════
        private void BrowseByCategory()
        {
            ConsoleUI.Header("BROWSE BY CATEGORY");

            var categories = _catSvc.GetAll();
            if (categories.Count == 0)
            {
                ConsoleUI.Warning("No categories available.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.SubHeader("Available Categories");
            ConsoleUI.Line();
            foreach (var c in categories)
                ConsoleUI.Info($"[{c.CategoryId}] {c.Name,-25} {c.Description}");
            ConsoleUI.Line();

            string raw = ConsoleUI.Prompt("Enter Category ID");
            if (!int.TryParse(raw, out int catId))
            {
                ConsoleUI.Error("Invalid ID.");
                ConsoleUI.PressAnyKey();
                return;
            }

            var products = _prodSvc.GetByCategory(catId);
            PrintProductTable(products);
            ConsoleUI.PressAnyKey();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Search
        // ════════════════════════════════════════════════════════════════════
        private void SearchProducts()
        {
            ConsoleUI.Header("SEARCH PRODUCTS");
            string keyword = ConsoleUI.Prompt("Enter product name (or part of it)");
            if (string.IsNullOrWhiteSpace(keyword))
            {
                ConsoleUI.Error("Search term cannot be empty.");
                ConsoleUI.PressAnyKey();
                return;
            }

            var results = _prodSvc.Search(keyword);
            ConsoleUI.SubHeader($"Results for \"{keyword}\"");
            PrintProductTable(results);
            ConsoleUI.PressAnyKey();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Product Details
        // ════════════════════════════════════════════════════════════════════
        private void ProductDetails()
        {
            ConsoleUI.Header("PRODUCT DETAILS");
            string raw = ConsoleUI.Prompt("Enter Product ID");
            if (!int.TryParse(raw, out int pid))
            {
                ConsoleUI.Error("Invalid ID.");
                ConsoleUI.PressAnyKey();
                return;
            }

            var p = _prodSvc.GetById(pid);
            if (p == null)
            {
                ConsoleUI.Error("Product not found.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.Line();
            ConsoleUI.PrintRow("Product ID:", p.ProductId.ToString());
            ConsoleUI.PrintRow("Name:", p.Name);
            ConsoleUI.PrintRow("Category:", p.CategoryName);
            ConsoleUI.PrintRow("Vendor:", p.VendorName);
            ConsoleUI.PrintRow("Price:", $"PKR {p.Price:N2}");
            ConsoleUI.PrintRow("Stock:", p.StockDisplay);
            ConsoleUI.PrintRow("Availability:", p.IsAvailable ? "In Stock" : "Out of Stock");
            ConsoleUI.Line();
            ConsoleUI.PressAnyKey();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Purchase Product
        // ════════════════════════════════════════════════════════════════════
        private void PurchaseProduct()
        {
            ConsoleUI.Header("PURCHASE PRODUCT");

            // Step 1 – pick product
            string pidRaw = ConsoleUI.Prompt("Enter Product ID (or 0 to browse first)");
            if (!int.TryParse(pidRaw, out int pid))
            {
                ConsoleUI.Error("Invalid ID.");
                ConsoleUI.PressAnyKey();
                return;
            }

            if (pid == 0)
            {
                BrowseAll();
                pidRaw = ConsoleUI.Prompt("Now enter Product ID");
                if (!int.TryParse(pidRaw, out pid))
                {
                    ConsoleUI.Error("Invalid ID.");
                    ConsoleUI.PressAnyKey();
                    return;
                }
            }

            var product = _prodSvc.GetById(pid);
            if (product == null)
            {
                ConsoleUI.Error("Product not found.");
                ConsoleUI.PressAnyKey();
                return;
            }

            if (!product.IsAvailable)
            {
                ConsoleUI.Error($"'{product.Name}' is currently out of stock.");
                ConsoleUI.PressAnyKey();
                return;
            }

            // Step 2 – show product summary
            ConsoleUI.SubHeader("Selected Product");
            ConsoleUI.Line();
            ConsoleUI.PrintRow("Product:", product.Name);
            ConsoleUI.PrintRow("Vendor:", product.VendorName);
            ConsoleUI.PrintRow("Category:", product.CategoryName);
            ConsoleUI.PrintRow("Price:", $"PKR {product.Price:N2} / {product.Unit}");
            ConsoleUI.PrintRow("Stock:", product.StockDisplay);
            ConsoleUI.Line();

            // Step 3 – customer details
            string custName = ConsoleUI.Prompt("Your Name");
            if (string.IsNullOrWhiteSpace(custName))
            {
                ConsoleUI.Error("Name cannot be empty.");
                ConsoleUI.PressAnyKey();
                return;
            }

            string qtyRaw = ConsoleUI.Prompt($"Quantity (available: {product.Stock} {product.Unit})");
            if (!int.TryParse(qtyRaw, out int qty) || qty <= 0)
            {
                ConsoleUI.Error("Invalid quantity.");
                ConsoleUI.PressAnyKey();
                return;
            }

            // Step 4 – show bill preview
            decimal total = product.Price * qty;
            ConsoleUI.SubHeader("Bill Summary");
            ConsoleUI.Line();
            ConsoleUI.PrintRow("Product:", product.Name);
            ConsoleUI.PrintRow("Qty:", $"{qty} {product.Unit}");
            ConsoleUI.PrintRow("Unit Price:", $"PKR {product.Price:N2}");
            ConsoleUI.PrintRow("TOTAL:", $"PKR {total:N2}");
            ConsoleUI.Line();

            // Step 5 – payment
            string payRaw = ConsoleUI.Prompt($"Enter Payment Amount (PKR)");
            if (!decimal.TryParse(payRaw, out decimal payment))
            {
                ConsoleUI.Error("Invalid payment amount.");
                ConsoleUI.PressAnyKey();
                return;
            }

            // Step 6 – place order
            var (order, msg) = _orderSvc.PlaceOrder(custName, pid, qty, payment);
            if (order == null)
            {
                ConsoleUI.Error(msg);
                ConsoleUI.PressAnyKey();
                return;
            }

            // Step 7 – receipt
            PrintReceipt(order);

           

            ConsoleUI.PressAnyKey();
        }

        // ════════════════════════════════════════════════════════════════════
        //  Helpers
        // ════════════════════════════════════════════════════════════════════
        private static void PrintProductTable(List<Product> products)
        {
            if (products.Count == 0)
            {
                ConsoleUI.Warning("No products found.");
                return;
            }

            ConsoleUI.Line();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(
                $"  {"ID",-5} {"Name",-22} {"Price (PKR)",-13} {"Stock",-12} {"Category",-18} {"Vendor",-20}");
            Console.ResetColor();
            ConsoleUI.Line();

            foreach (var p in products)
            {
                Console.ForegroundColor = p.IsAvailable ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine(
                    $"  {p.ProductId,-5} {p.Name,-22} {p.Price,-13:N2} " +
                    $"{p.StockDisplay,-12} {p.CategoryName,-18} {p.VendorName,-20}");
                Console.ResetColor();
            }
            ConsoleUI.Line();
        }

        private static void PrintReceipt(Order order)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════╗");
            Console.WriteLine("  ║           ORDER PLACED SUCCESSFULLY          ║");
            Console.WriteLine("  ╠══════════════════════════════════════════════╣");
            Console.WriteLine($"  ║  Order #   : {order.OrderId,-32}║");
            Console.WriteLine($"  ║  Customer  : {order.CustomerName,-32}║");
            Console.WriteLine($"  ║  Product   : {order.ProductName,-32}║");
            Console.WriteLine($"  ║  Quantity  : {order.Quantity + " " + order.Unit,-32}║");
            Console.WriteLine($"  ║  Unit Price: PKR {order.UnitPrice,-28:N2}║");
            Console.WriteLine($"  ║  Total     : PKR {order.TotalAmount,-28:N2}║");
            Console.WriteLine($"  ║  Payment   : PKR {order.PaymentAmount,-28:N2}║");
            Console.WriteLine($"  ║  Change    : PKR {order.Change,-28:N2}║");
            Console.WriteLine($"  ║  Status    : {order.Status,-32}║");
            Console.WriteLine($"  ║  Date      : {order.OrderDate:dd MMM yyyy  hh:mm tt}         ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════╝");
            Console.ResetColor();
        }
    }
}

