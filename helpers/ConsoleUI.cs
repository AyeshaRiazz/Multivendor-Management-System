using System;
using System.Collections.Generic;

namespace MultiVendorSystem.Helpers
{
    /// <summary>
    /// Centralises all console styling for a professional look.
    /// </summary>
    public static class ConsoleUI
    {
        private const int TABLE_WIDTH = 80;

        // Headers / separators
        public static void Header(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");

            int padding = (78 - title.Length) / 2;
            string paddedTitle = new string(' ', padding) + title + new string(' ', 78 - padding - title.Length);
            Console.WriteLine($"║{paddedTitle}║");

            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void SubHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();
            Console.WriteLine($"  --- {title} ---");
            Console.ResetColor();
        }

        public static void Line()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', TABLE_WIDTH));
            Console.ResetColor();
        }

        public static void DoubleLine()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('═', TABLE_WIDTH));
            Console.ResetColor();
        }

        // Typed messages
        public static void Success(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [SUCCESS] {msg}");
            Console.ResetColor();
        }

        public static void Error(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [ERROR] {msg}");
            Console.ResetColor();
        }

        public static void Info(string msg)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  [INFO] {msg}");
            Console.ResetColor();
        }

        public static void Warning(string msg)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"  [WARNING] {msg}");
            Console.ResetColor();
        }

        // Input helpers
        public static string Prompt(string label)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {label}: ");
            Console.ForegroundColor = ConsoleColor.White;
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            Console.ResetColor();
            return input;
        }

        public static string PasswordPrompt(string label = "Password")
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {label}: ");
            Console.ForegroundColor = ConsoleColor.White;

            var sb = new System.Text.StringBuilder();
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
            Console.WriteLine();
            Console.ResetColor();
            return sb.ToString();
        }

        public static int MenuChoice(string prompt = "Enter choice")
        {
            Console.Write($"  {prompt}: ");
            return int.TryParse(Console.ReadLine(), out int n) ? n : -1;
        }

        public static void PressAnyKey()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        // Menu items
        public static void MenuItem(int n, string label)
        {
            Console.WriteLine($"  [{n}] {label}");
        }

        // Print helpers (for product details and other formatted output)
        public static void PrintRow(string col1, string col2, int w1 = 25)
        {
            Console.Write($"  {col1.PadRight(w1)}");
            Console.WriteLine(col2);
        }

        public static void PrintRow(string col1, string col2, string col3, int w1 = 10, int w2 = 25)
        {
            Console.Write($"  {col1.PadRight(w1)}");
            Console.Write(col2.PadRight(w2));
            Console.WriteLine(col3);
        }

        // Clean table format for categories
        public static void DisplayCategories(List<Models.Category> categories)
        {
            if (categories.Count == 0)
            {
                Warning("No categories found.");
                return;
            }

            Line();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {"ID",-5} {"CATEGORY NAME",-25} {"DESCRIPTION",-45}");
            Console.ResetColor();
            Line();

            foreach (var cat in categories)
            {
                string description = string.IsNullOrEmpty(cat.Description) ? "-" : cat.Description;
                if (description.Length > 45)
                    description = description.Substring(0, 42) + "...";

                Console.WriteLine($"  {cat.CategoryId,-5} {cat.Name,-25} {description,-45}");
            }
            Line();
        }

        // Clean table format for products
        public static void DisplayProducts(List<Models.Product> products)
        {
            if (products.Count == 0)
            {
                Warning("No products found.");
                return;
            }

            Line();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {"ID",-5} {"PRODUCT NAME",-25} {"PRICE (PKR)",-13} {"STOCK",-10} {"CATEGORY",-18} {"STATUS",-10}");
            Console.ResetColor();
            Line();

            foreach (var p in products)
            {
                string status = p.IsAvailable ? "In Stock" : "Out of Stock";
                Console.ForegroundColor = p.IsAvailable ? ConsoleColor.White : ConsoleColor.DarkGray;
                Console.WriteLine($"  {p.ProductId,-5} {p.Name,-25} {p.Price,-13:N2} {p.StockDisplay,-10} {p.CategoryName,-18} {status,-10}");
                Console.ResetColor();
            }
            Line();
        }

        // Clean table format for vendor orders
        public static void DisplayVendorOrders(List<Models.Order> orders)
        {
            if (orders.Count == 0)
            {
                Warning("No orders found.");
                return;
            }

            Line();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  {"ORDER ID",-8} {"CUSTOMER",-20} {"PRODUCT",-20} {"QTY",-6} {"TOTAL (PKR)",-12} {"STATUS",-10}");
            Console.ResetColor();
            Line();

            foreach (var o in orders)
            {
                ConsoleColor statusColor = o.Status == Models.OrderStatus.Confirmed ? ConsoleColor.Green :
                                          (o.Status == Models.OrderStatus.Cancelled ? ConsoleColor.Red : ConsoleColor.Yellow);

                Console.ForegroundColor = statusColor;
                string productName = o.ProductName.Length > 20 ? o.ProductName.Substring(0, 17) + "..." : o.ProductName;
                string customerName = o.CustomerName.Length > 20 ? o.CustomerName.Substring(0, 17) + "..." : o.CustomerName;

                Console.WriteLine($"  {o.OrderId,-8} {customerName,-20} {productName,-20} {o.Quantity,-6} {o.TotalAmount,-12:N2} {o.Status,-10}");
                Console.ResetColor();
            }
            Line();
        }

        // Progress indicator
        public static void ShowProgress(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {message}");
            for (int i = 0; i < 3; i++)
            {
                System.Threading.Thread.Sleep(300);
                Console.Write(".");
            }
            Console.WriteLine();
            Console.ResetColor();
        }

        // Clear screen
        public static void ClearScreen()
        {
            Console.Clear();
        }

        // Welcome message
        public static void ShowWelcome()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    MULTI-VENDOR MANAGEMENT SYSTEM                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Line();
            Console.WriteLine();
        }
    }
}