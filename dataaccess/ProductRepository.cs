using MultiVendorSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.DataAccess
{
    public class ProductRepository : IRepository<Product>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── Add ─────────────────────────────────────────────────────────────
        public void Add(Product p)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "INSERT INTO Products (Name, Price, Stock, Unit, IsAvailable, CategoryId, VendorId) " +
                    "VALUES (@name, @price, @stock, @unit, @avail, @cid, @vid)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    Bind(cmd, p);
                    cmd.ExecuteNonQuery();
                    p.ProductId = (int)cmd.LastInsertedId;
                }
            }
        }

        // ── Get by ID ───────────────────────────────────────────────────────
        public Product GetById(int id)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT p.*, c.Name AS CategoryName, v.Name AS VendorName
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.CategoryId
                    JOIN Vendors v    ON p.VendorId    = v.VendorId
                    WHERE p.ProductId = @id";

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

        // ── Get by vendor ──────────────────────────────────────────────────
        public List<Product> GetByVendor(int vendorId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT p.*, c.Name AS CategoryName, v.Name AS VendorName
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.CategoryId
                    JOIN Vendors v    ON p.VendorId    = v.VendorId
                    WHERE p.VendorId = @vid ORDER BY p.Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vid", vendorId);
                    return ReadList(cmd);
                }
            }
        }

        // ── Get all ─────────────────────────────────────────────────────────
        public List<Product> GetAll()
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT p.*, c.Name AS CategoryName, v.Name AS VendorName
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.CategoryId
                    JOIN Vendors v    ON p.VendorId    = v.VendorId
                    ORDER BY v.Name, p.Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    return ReadList(cmd);
                }
            }
        }

        // ── Get by category ────────────────────────────────────────────────
        public List<Product> GetByCategory(int categoryId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT p.*, c.Name AS CategoryName, v.Name AS VendorName
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.CategoryId
                    JOIN Vendors v    ON p.VendorId    = v.VendorId
                    WHERE p.CategoryId = @cid ORDER BY p.Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", categoryId);
                    return ReadList(cmd);
                }
            }
        }

        // ── Search ─────────────────────────────────────────────────────────
        public List<Product> SearchByName(string keyword)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = @"
                    SELECT p.*, c.Name AS CategoryName, v.Name AS VendorName
                    FROM Products p
                    JOIN Categories c ON p.CategoryId = c.CategoryId
                    JOIN Vendors v    ON p.VendorId    = v.VendorId
                    WHERE p.Name LIKE @kw ORDER BY p.Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    return ReadList(cmd);
                }
            }
        }

        // ── Update ─────────────────────────────────────────────────────────
        public void Update(Product p)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "UPDATE Products SET Name=@name, Price=@price, Stock=@stock, Unit=@unit, " +
                    "IsAvailable=@avail, CategoryId=@cid WHERE ProductId=@pid AND VendorId=@vid";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    Bind(cmd, p);
                    cmd.Parameters.AddWithValue("@pid", p.ProductId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Stock update ───────────────────────────────────────────────────
        public void UpdateStock(int productId, int newStock)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "UPDATE Products SET Stock=@stock, IsAvailable=@avail WHERE ProductId=@id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@stock", newStock);
                    cmd.Parameters.AddWithValue("@avail", newStock > 0 ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", productId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Delete ─────────────────────────────────────────────────────────
        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            {
                using (var cmd = new MySqlCommand("DELETE FROM Products WHERE ProductId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Ownership check ────────────────────────────────────────────────
        public bool BelongsToVendor(int productId, int vendorId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT COUNT(*) FROM Products WHERE ProductId=@pid AND VendorId=@vid";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@vid", vendorId);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // ── Helpers ─────────────────────────────────────────────────────────
        private static void Bind(MySqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.Parameters.AddWithValue("@unit", p.Unit);
            cmd.Parameters.AddWithValue("@avail", p.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@cid", p.CategoryId);
            cmd.Parameters.AddWithValue("@vid", p.VendorId);
        }

        private static List<Product> ReadList(MySqlCommand cmd)
        {
            using (var r = cmd.ExecuteReader())
            {
                var list = new List<Product>();
                while (r.Read())
                {
                    list.Add(Map(r));
                }
                return list;
            }
        }

        private static Product Map(MySqlDataReader r)
        {
            return new Product
            {
                ProductId = Convert.ToInt32(r["ProductId"]),
                Name = r["Name"].ToString(),
                Price = Convert.ToDecimal(r["Price"]),
                Stock = Convert.ToInt32(r["Stock"]),
                Unit = r["Unit"].ToString(),
                IsAvailable = Convert.ToBoolean(r["IsAvailable"]),
                CategoryId = Convert.ToInt32(r["CategoryId"]),
                CategoryName = r["CategoryName"].ToString(),
                VendorId = Convert.ToInt32(r["VendorId"]),
                VendorName = r["VendorName"].ToString()
            };
        }
    }
}