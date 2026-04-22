using MultiVendorSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.DataAccess
{
    public class OrderRepository : IRepository<Order>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── Add Order ───────────────────────────────────────────────────────
        public void Add(Order o)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "INSERT INTO Orders (CustomerName, ProductId, VendorId, Quantity, UnitPrice, " +
                    "TotalAmount, PaymentAmount, Status) " +
                    "VALUES (@cname, @pid, @vid, @qty, @uprice, @total, @payment, @status)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    Bind(cmd, o);
                    cmd.ExecuteNonQuery();
                    o.OrderId = (int)cmd.LastInsertedId;
                }
            }
        }

        // ── Get by ID ───────────────────────────────────────────────────────
        public Order GetById(int id)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT o.*, p.Name AS ProductName, p.Unit, v.Name AS VendorName
                    FROM Orders o
                    JOIN Products p ON o.ProductId = p.ProductId
                    JOIN Vendors  v ON o.VendorId  = v.VendorId
                    WHERE o.OrderId = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var r = cmd.ExecuteReader())
                    {
                        return r.Read() ? Map(r) : null;
                    }
                }
            }
        }

        // ── Get by vendor ───────────────────────────────────────────────────
        public List<Order> GetByVendor(int vendorId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT o.*, p.Name AS ProductName, p.Unit, v.Name AS VendorName
                    FROM Orders o
                    JOIN Products p ON o.ProductId = p.ProductId
                    JOIN Vendors  v ON o.VendorId  = v.VendorId
                    WHERE o.VendorId = @vid ORDER BY o.OrderDate DESC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vid", vendorId);
                    return ReadList(cmd);
                }
            }
        }

        // ── Update status ───────────────────────────────────────────────────
        public void Update(Order o)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "UPDATE Orders SET Status=@status WHERE OrderId=@id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", o.Status.ToString());
                    cmd.Parameters.AddWithValue("@id", o.OrderId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Delete ──────────────────────────────────────────────────────────
        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            {
                using (var cmd = new MySqlCommand("DELETE FROM Orders WHERE OrderId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private static void Bind(MySqlCommand cmd, Order o)
        {
            cmd.Parameters.AddWithValue("@cname", o.CustomerName);
            cmd.Parameters.AddWithValue("@pid", o.ProductId);
            cmd.Parameters.AddWithValue("@vid", o.VendorId);
            cmd.Parameters.AddWithValue("@qty", o.Quantity);
            cmd.Parameters.AddWithValue("@uprice", o.UnitPrice);
            cmd.Parameters.AddWithValue("@total", o.TotalAmount);
            cmd.Parameters.AddWithValue("@payment", o.PaymentAmount);
            cmd.Parameters.AddWithValue("@status", o.Status.ToString());
        }

        private static List<Order> ReadList(MySqlCommand cmd)
        {
            using (var r = cmd.ExecuteReader())
            {
                var list = new List<Order>();
                while (r.Read())
                {
                    list.Add(Map(r));
                }
                return list;
            }
        }

        private static Order Map(MySqlDataReader r)
        {
            return new Order
            {
                OrderId = Convert.ToInt32(r["OrderId"]),
                CustomerName = r["CustomerName"].ToString(),
                ProductId = Convert.ToInt32(r["ProductId"]),
                ProductName = r["ProductName"].ToString(),
                Unit = r["Unit"].ToString(),
                VendorId = Convert.ToInt32(r["VendorId"]),
                VendorName = r["VendorName"].ToString(),
                Quantity = Convert.ToInt32(r["Quantity"]),
                UnitPrice = Convert.ToDecimal(r["UnitPrice"]),
                TotalAmount = Convert.ToDecimal(r["TotalAmount"]),
                PaymentAmount = Convert.ToDecimal(r["PaymentAmount"]),
                Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), r["Status"].ToString()),
                OrderDate = Convert.ToDateTime(r["OrderDate"])
            };
        }
    }
}