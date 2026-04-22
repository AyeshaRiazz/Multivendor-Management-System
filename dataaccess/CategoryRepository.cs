using MultiVendorSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.DataAccess
{
    public class CategoryRepository : IRepository<Category>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── Create ───────────────────────────────────────────────────────────
        public void Add(Category c)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "INSERT INTO Categories (Name, Description, VendorId) " +
                    "VALUES (@name, @desc, @vid)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", c.Name);
                    cmd.Parameters.AddWithValue("@desc", c.Description);
                    cmd.Parameters.AddWithValue("@vid", c.VendorId);

                    cmd.ExecuteNonQuery();
                    c.CategoryId = (int)cmd.LastInsertedId;
                }
            }
        }

        // ── Read by ID ───────────────────────────────────────────────────────
        public Category GetById(int id)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT * FROM Categories WHERE CategoryId=@id";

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

        // ── Get by vendor ────────────────────────────────────────────────────
        public List<Category> GetByVendor(int vendorId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT * FROM Categories WHERE VendorId=@vid ORDER BY Name";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@vid", vendorId);

                    using (var r = cmd.ExecuteReader())
                    {
                        var list = new List<Category>();
                        while (r.Read())
                        {
                            list.Add(Map(r));
                        }
                        return list;
                    }
                }
            }
        }

        // ── Get all ──────────────────────────────────────────────────────────
        public List<Category> GetAll()
        {
            using (var conn = _db.GetConnection())
            {
                using (var cmd = new MySqlCommand("SELECT * FROM Categories ORDER BY Name", conn))
                {
                    using (var r = cmd.ExecuteReader())
                    {
                        var list = new List<Category>();
                        while (r.Read())
                        {
                            list.Add(Map(r));
                        }
                        return list;
                    }
                }
            }
        }

        // ── Update ───────────────────────────────────────────────────────────
        public void Update(Category c)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "UPDATE Categories SET Name=@name, Description=@desc WHERE CategoryId=@id AND VendorId=@vid";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", c.Name);
                    cmd.Parameters.AddWithValue("@desc", c.Description);
                    cmd.Parameters.AddWithValue("@id", c.CategoryId);
                    cmd.Parameters.AddWithValue("@vid", c.VendorId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Delete ───────────────────────────────────────────────────────────
        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            {
                using (var cmd = new MySqlCommand("DELETE FROM Categories WHERE CategoryId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Check ownership ──────────────────────────────────────────────────
        public bool BelongsToVendor(int categoryId, int vendorId)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT COUNT(*) FROM Categories WHERE CategoryId=@cid AND VendorId=@vid";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", categoryId);
                    cmd.Parameters.AddWithValue("@vid", vendorId);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // ── Mapper ───────────────────────────────────────────────────────────
        private static Category Map(MySqlDataReader r)
        {
            return new Category
            {
                CategoryId = Convert.ToInt32(r["CategoryId"]),
                Name = r["Name"].ToString(),
                Description = r["Description"].ToString(),
                VendorId = Convert.ToInt32(r["VendorId"])
            };
        }
    }
}