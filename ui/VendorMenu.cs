using MultiVendorSystem.Helpers;
using MultiVendorSystem.Models;
using MultiVendorSystem.Services;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.UI
{
    /// <summary>
    /// All vendor-facing console screens.
    /// Demonstrates Polymorphism: calls vendor.GetInfo() which is overridden from User.
    /// </summary>
    public class VendorMenu
    {
        private readonly VendorService _vendorSvc = new VendorService();
        private readonly CategoryService _catSvc = new CategoryService();
        private readonly ProductService _prodSvc = new ProductService();
        private readonly OrderService _orderSvc = new OrderService();

        // Entry point
        public void Show()
        {
            while (true)
            {
                ConsoleUI.Header("VENDOR PORTAL");
                ConsoleUI.Line();
                ConsoleUI.MenuItem(1, "Register as Vendor");
                ConsoleUI.MenuItem(2, "Login");
                ConsoleUI.MenuItem(0, "Back to Main Menu");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: Register(); break;
                    case 2: Login(); break;
                    case 0: return;
                    default: ConsoleUI.Error("Invalid choice. Please try again."); break;
                }
            }
        }

        // Registration
        private void Register()
        {
            ConsoleUI.Header("VENDOR REGISTRATION");
            ConsoleUI.Info("Join our growing community of sellers!");
            ConsoleUI.Line();

            string name = ConsoleUI.Prompt("Full Name");
            string email = ConsoleUI.Prompt("Email");
            string phone = ConsoleUI.Prompt("Phone (optional)");
            string pwd = ConsoleUI.PasswordPrompt("Password (min 6 chars)");

            var result = _vendorSvc.Register(name, email, phone, pwd);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
            {
                ConsoleUI.Success(msg);
                ConsoleUI.Info("Welcome aboard! You can now login to your vendor dashboard.");
            }
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        // Login
        private void Login()
        {
            ConsoleUI.Header("VENDOR LOGIN");
            string email = ConsoleUI.Prompt("Email");
            string pwd = ConsoleUI.PasswordPrompt("Password");

            var vendor = _vendorSvc.Login(email, pwd);
            if (vendor == null)
            {
                ConsoleUI.Error("Invalid email or password. Please try again.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.Success($"Welcome back, {vendor.Name}!");
            ConsoleUI.PressAnyKey();
            VendorDashboard(vendor);
        }

        // Dashboard (post-login)
        private void VendorDashboard(Vendor vendor)
        {
            while (true)
            {
                ConsoleUI.Header($"VENDOR DASHBOARD - {vendor.Name}");
                ConsoleUI.Info(vendor.GetInfo());
                ConsoleUI.Line();
                ConsoleUI.MenuItem(1, "Category Management");
                ConsoleUI.MenuItem(2, "Product Management");
                ConsoleUI.MenuItem(3, "Stock Management");
                ConsoleUI.MenuItem(4, "View Orders");
                ConsoleUI.MenuItem(0, "Logout");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: CategoryMenu(vendor); break;
                    case 2: ProductMenu(vendor); break;
                    case 3: StockMenu(vendor); break;
                    case 4: OrdersMenu(vendor); break;
                    case 0:
                        ConsoleUI.Success("Logged out successfully. See you soon!");
                        ConsoleUI.PressAnyKey();
                        return;
                    default: ConsoleUI.Error("Invalid choice."); break;
                }
            }
        }

        // Category Management
        private void CategoryMenu(Vendor vendor)
        {
            while (true)
            {
                ConsoleUI.Header("CATEGORY MANAGEMENT");
                ConsoleUI.Line();
                ConsoleUI.MenuItem(1, "Create Category");
                ConsoleUI.MenuItem(2, "View My Categories");
                ConsoleUI.MenuItem(3, "Update Category");
                ConsoleUI.MenuItem(4, "Delete Category");
                ConsoleUI.MenuItem(0, "Back to Dashboard");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: CreateCategory(vendor); break;
                    case 2: ListCategories(vendor); break;
                    case 3: UpdateCategory(vendor); break;
                    case 4: DeleteCategory(vendor); break;
                    case 0: return;
                    default: ConsoleUI.Error("Invalid choice."); break;
                }
            }
        }

        private void CreateCategory(Vendor vendor)
        {
            ConsoleUI.SubHeader("Create New Category");
            string name = ConsoleUI.Prompt("Category Name");
            string desc = ConsoleUI.Prompt("Description (optional)");

            var result = _catSvc.Add(name, desc, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
            {
                ConsoleUI.Success(msg);
                ConsoleUI.Info("Category added successfully! You can now add products to this category.");
            }
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        private void ListCategories(Vendor vendor)
        {
            ConsoleUI.SubHeader("My Categories");
            var cats = _catSvc.GetForVendor(vendor.UserId);

            if (cats.Count == 0)
            {
                ConsoleUI.Warning("No categories found. Create your first category!");
            }
            else
            {
                ConsoleUI.Line();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {"ID",-5} {"CATEGORY NAME",-25} {"DESCRIPTION",-45}");
                Console.ResetColor();
                ConsoleUI.Line();

                foreach (var c in cats)
                {
                    string description = string.IsNullOrEmpty(c.Description) ? "-" : c.Description;
                    if (description.Length > 45)
                        description = description.Substring(0, 42) + "...";

                    Console.WriteLine($"  {c.CategoryId,-5} {c.Name,-25} {description,-45}");
                }
                ConsoleUI.Line();
            }
            ConsoleUI.PressAnyKey();
        }

        private void UpdateCategory(Vendor vendor)
        {
            ListCategories(vendor);
            ConsoleUI.SubHeader("Update Category");
            if (!TryReadInt("Category ID to update", out int id)) return;

            string name = ConsoleUI.Prompt("New Name");
            string desc = ConsoleUI.Prompt("New Description");

            var result = _catSvc.Update(id, name, desc, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
                ConsoleUI.Success(msg);
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        private void DeleteCategory(Vendor vendor)
        {
            ListCategories(vendor);
            ConsoleUI.SubHeader("Delete Category");
            if (!TryReadInt("Category ID to delete", out int id)) return;

            ConsoleUI.Warning("WARNING: This will also delete all products in this category!");
            string confirm = ConsoleUI.Prompt("Type 'YES' to confirm deletion");

            if (confirm.ToUpper() != "YES")
            {
                ConsoleUI.Info("Deletion cancelled.");
                ConsoleUI.PressAnyKey();
                return;
            }

            var result = _catSvc.Delete(id, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
                ConsoleUI.Success(msg);
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        // Product Management
        private void ProductMenu(Vendor vendor)
        {
            while (true)
            {
                ConsoleUI.Header("PRODUCT MANAGEMENT");
                ConsoleUI.Line();
                ConsoleUI.MenuItem(1, "Add Product");
                ConsoleUI.MenuItem(2, "View My Products");
                ConsoleUI.MenuItem(3, "Update Product");
                ConsoleUI.MenuItem(4, "Delete Product");
                ConsoleUI.MenuItem(0, "Back to Dashboard");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: AddProduct(vendor); break;
                    case 2: ListProducts(vendor); break;
                    case 3: UpdateProduct(vendor); break;
                    case 4: DeleteProduct(vendor); break;
                    case 0: return;
                    default: ConsoleUI.Error("Invalid choice."); break;
                }
            }
        }

        private void AddProduct(Vendor vendor)
        {
            ConsoleUI.SubHeader("Add New Product");
            ConsoleUI.Info("Tip: First, make sure you have a category created!");
            ConsoleUI.Line();
            ListCategories(vendor);

            string name = ConsoleUI.Prompt("Product Name");
            if (!TryReadDecimal("Price (PKR)", out decimal price)) return;
            if (!TryReadInt("Initial Stock", out int stock)) return;
            string unit = ConsoleUI.Prompt("Unit (e.g., kg, units, litres)");
            if (!TryReadInt("Category ID", out int catId)) return;

            var result = _prodSvc.Add(name, price, stock, unit, catId, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
            {
                ConsoleUI.Success(msg);
                ConsoleUI.Info("Product added to your inventory!");
            }
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        private void ListProducts(Vendor vendor)
        {
            ConsoleUI.SubHeader("My Products");
            var prods = _prodSvc.GetForVendor(vendor.UserId);

            if (prods.Count == 0)
            {
                ConsoleUI.Warning("No products found. Start adding products to sell!");
            }
            else
            {
                ConsoleUI.Line();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {"ID",-5} {"PRODUCT NAME",-25} {"PRICE (PKR)",-13} {"STOCK",-10} {"CATEGORY",-18} {"STATUS",-10}");
                Console.ResetColor();
                ConsoleUI.Line();

                foreach (var p in prods)
                {
                    string status = p.IsAvailable ? "In Stock" : "Out of Stock";
                    Console.ForegroundColor = p.IsAvailable ? ConsoleColor.White : ConsoleColor.DarkGray;
                    Console.WriteLine($"  {p.ProductId,-5} {p.Name,-25} {p.Price,-13:N2} {p.StockDisplay,-10} {p.CategoryName,-18} {status,-10}");
                    Console.ResetColor();
                }
                ConsoleUI.Line();

                // Summary
                int totalProducts = prods.Count;
                int availableProducts = prods.FindAll(p => p.IsAvailable).Count;
                int outOfStockProducts = totalProducts - availableProducts;
                ConsoleUI.Info($"Summary: {totalProducts} total | {availableProducts} in stock | {outOfStockProducts} out of stock");
                ConsoleUI.Line();
            }
            ConsoleUI.PressAnyKey();
        }

        private void UpdateProduct(Vendor vendor)
        {
            ListProducts(vendor);
            ConsoleUI.SubHeader("Update Product");
            if (!TryReadInt("Product ID", out int pid)) return;

            var p = _prodSvc.GetById(pid);
            if (p == null || p.VendorId != vendor.UserId)
            {
                ConsoleUI.Error("Product not found or you don't have permission to edit it.");
                ConsoleUI.PressAnyKey();
                return;
            }

            ConsoleUI.Info($"Editing: {p.Name}");
            ConsoleUI.Info("Tip: Leave blank to keep current value");
            ConsoleUI.Line();

            string name = ConsoleUI.Prompt($"Name [{p.Name}]");
            if (string.IsNullOrWhiteSpace(name)) name = p.Name;

            string priceStr = ConsoleUI.Prompt($"Price [{p.Price}]");
            decimal price = decimal.TryParse(priceStr, out decimal dp) ? dp : p.Price;

            string stockStr = ConsoleUI.Prompt($"Stock [{p.Stock}]");
            int stock = int.TryParse(stockStr, out int ds) ? ds : p.Stock;

            string unit = ConsoleUI.Prompt($"Unit [{p.Unit}]");
            if (string.IsNullOrWhiteSpace(unit)) unit = p.Unit;

            string catStr = ConsoleUI.Prompt($"Category ID [{p.CategoryId}]");
            int catId = int.TryParse(catStr, out int dc) ? dc : p.CategoryId;

            var result = _prodSvc.Update(pid, name, price, stock, unit, catId, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
                ConsoleUI.Success(msg);
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        private void DeleteProduct(Vendor vendor)
        {
            ListProducts(vendor);
            ConsoleUI.SubHeader("Delete Product");
            if (!TryReadInt("Product ID to delete", out int pid)) return;

            ConsoleUI.Warning("Are you sure you want to delete this product?");
            string confirm = ConsoleUI.Prompt("Type 'YES' to confirm deletion");

            if (confirm.ToUpper() != "YES")
            {
                ConsoleUI.Info("Deletion cancelled.");
                ConsoleUI.PressAnyKey();
                return;
            }

            var result = _prodSvc.Delete(pid, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
                ConsoleUI.Success(msg);
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        // Stock Management
        private void StockMenu(Vendor vendor)
        {
            ConsoleUI.Header("STOCK MANAGEMENT");
            ListProducts(vendor);

            if (!TryReadInt("Product ID to update stock", out int pid)) return;
            if (!TryReadInt("New stock quantity", out int qty)) return;

            var result = _prodSvc.UpdateStock(pid, qty, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
            {
                ConsoleUI.Success(msg);
                if (qty == 0)
                    ConsoleUI.Warning("Product is now out of stock!");
                else if (qty < 5)
                    ConsoleUI.Warning("Low stock warning! Consider restocking soon.");
            }
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        // Orders
        private void OrdersMenu(Vendor vendor)
        {
            while (true)
            {
                ConsoleUI.Header("ORDER MANAGEMENT");
                var orders = _orderSvc.GetVendorOrders(vendor.UserId);

                if (orders.Count == 0)
                {
                    ConsoleUI.Warning("No orders yet. Share your products to get orders!");
                }
                else
                {
                    ConsoleUI.SubHeader("Your Orders");
                    ConsoleUI.Line();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"  {"ORDER ID",-8} {"CUSTOMER",-20} {"PRODUCT",-20} {"QTY",-6} {"TOTAL (PKR)",-12} {"STATUS",-10}");
                    Console.ResetColor();
                    ConsoleUI.Line();

                    int pendingCount = 0;
                    foreach (var o in orders)
                    {
                        if (o.Status == OrderStatus.Pending)
                            pendingCount++;

                        string statusText = o.Status.ToString();
                        ConsoleColor statusColor = o.Status == OrderStatus.Confirmed ? ConsoleColor.Green :
                                                  (o.Status == OrderStatus.Cancelled ? ConsoleColor.Red : ConsoleColor.Yellow);

                        Console.ForegroundColor = statusColor;
                        string productName = o.ProductName.Length > 20 ? o.ProductName.Substring(0, 17) + "..." : o.ProductName;
                        string customerName = o.CustomerName.Length > 20 ? o.CustomerName.Substring(0, 17) + "..." : o.CustomerName;

                        Console.WriteLine($"  {o.OrderId,-8} {customerName,-20} {productName,-20} {o.Quantity,-6} {o.TotalAmount,-12:N2} {statusText,-10}");
                        Console.ResetColor();
                    }
                    ConsoleUI.Line();

                    if (pendingCount > 0)
                        ConsoleUI.Info($"You have {pendingCount} pending order(s) waiting for confirmation.");
                }

                ConsoleUI.Line();
                ConsoleUI.MenuItem(1, "Confirm an Order");
                ConsoleUI.MenuItem(0, "Back to Dashboard");
                ConsoleUI.Line();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: ConfirmOrder(vendor); break;
                    case 0: return;
                    default: ConsoleUI.Error("Invalid choice."); break;
                }
            }
        }

        private void ConfirmOrder(Vendor vendor)
        {
            ConsoleUI.SubHeader("Confirm Order");
            if (!TryReadInt("Order ID to confirm", out int oid)) return;

            var result = _orderSvc.ConfirmOrder(oid, vendor.UserId);
            bool ok = result.Item1;
            string msg = result.Item2;

            if (ok)
            {
                ConsoleUI.Success(msg);
                ConsoleUI.Info("Order confirmed! Customer will be notified.");
            }
            else
                ConsoleUI.Error(msg);

            ConsoleUI.PressAnyKey();
        }

        // Utility helpers
        private static bool TryReadInt(string label, out int result)
        {
            string raw = ConsoleUI.Prompt(label);
            if (int.TryParse(raw, out result)) return true;
            ConsoleUI.Error("Invalid number. Please enter a valid number.");
            ConsoleUI.PressAnyKey();
            return false;
        }

        private static bool TryReadDecimal(string label, out decimal result)
        {
            string raw = ConsoleUI.Prompt(label);
            if (decimal.TryParse(raw, out result)) return true;
            ConsoleUI.Error("Invalid number. Please enter a valid price.");
            ConsoleUI.PressAnyKey();
            return false;
        }
    }
}