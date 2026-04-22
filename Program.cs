using MultiVendorSystem.DataAccess;
using MultiVendorSystem.Helpers;
using MultiVendorSystem.UI;
using MySql.Data.MySqlClient;
using System;

namespace MultiVendorSystem
{
    /// <summary>
    /// Application entry point.
    /// Boots the system, tests DB connectivity, and shows the main menu.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Multi-Vendor Management System";
            
            

            ShowBanner();
            TestDatabaseConnection();

            var vendorMenu = new VendorMenu();
            var customerMenu = new CustomerMenu();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine();
                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                                                                                  ║");
                Console.WriteLine("║                         MULTI-VENDOR MANAGEMENT SYSTEM                         ║");
                Console.WriteLine("║                                                                                  ║");
                Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine("║                                                                                  ║");
                Console.WriteLine("║                          WELCOME TO OUR PLATFORM                                ║");
                Console.WriteLine("║                   Your Trusted Multi-Vendor Marketplace                         ║");
                Console.WriteLine("║                                                                                  ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  " + new string('•', 76));
                Console.ResetColor();
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  SELECT YOUR ROLE");
                Console.ResetColor();
                Console.WriteLine();

                ConsoleUI.MenuItem(1, "Vendor Portal");
                ConsoleUI.Info("  → Register as a seller or manage your existing store");
                Console.WriteLine();

                ConsoleUI.MenuItem(2, "Customer Portal");
                ConsoleUI.Info("  → Browse products, shop, and place orders");
                Console.WriteLine();

                ConsoleUI.MenuItem(0, "Exit");
                ConsoleUI.Info("  → Close the application");
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  " + new string('•', 76));
                Console.ResetColor();
                Console.WriteLine();

                switch (ConsoleUI.MenuChoice())
                {
                    case 1: vendorMenu.Show(); break;
                    case 2: customerMenu.Show(); break;
                    case 0:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine();
                        Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
                        Console.WriteLine("║                                                                                  ║");
                        Console.WriteLine("║                     THANK YOU FOR USING OUR SYSTEM!                             ║");
                        Console.WriteLine("║                                                                                  ║");
                        Console.WriteLine("║                         Have a great day!                                       ║");
                        Console.WriteLine("║                                                                                  ║");
                        Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
                        Console.ResetColor();
                        Console.WriteLine();
                        Environment.Exit(0);
                        break;
                    default:
                        ConsoleUI.Error("Invalid choice. Please enter 1, 2, or 0.");
                        break;
                }
            }
        }

        // Startup banner
        private static void ShowBanner()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                                                  ║");
            Console.WriteLine("║                              MULTI-VENDOR SYSTEM                                ║");
            Console.WriteLine("║                                                                                  ║");
            Console.WriteLine("║                        Connect. Sell. Grow Together.                            ║");
            Console.WriteLine("║                                                                                  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        // DB health check
        private static void TestDatabaseConnection()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  • Database Connection: ");

            try
            {
                using (var conn = DatabaseConnection.Instance.GetConnection())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("CONNECTED");
                    Console.ResetColor();
                }
            }
            catch (MySqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("FAILED");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine($"  Error: {ex.Message}");
                Console.WriteLine();
                Console.WriteLine("  Troubleshooting steps:");
                Console.WriteLine("    1. Ensure MySQL server is running");
                Console.WriteLine("    2. Verify 'MultiVendorDB' database exists");
                Console.WriteLine("    3. Run schema.sql to create tables");
                Console.WriteLine("    4. Check connection credentials");
                Console.WriteLine();
                Console.Write("  Press any key to exit...");
                Console.ReadLine(); 
                Environment.Exit(1);
            }

            Console.WriteLine();
        }
    }
}