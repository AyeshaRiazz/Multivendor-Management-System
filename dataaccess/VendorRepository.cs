using MultiVendorSystem.Models;
using MySql.Data.MySqlClient;
using System;

namespace MultiVendorSystem.DataAccess
{
    public class VendorRepository : IRepository<Vendor>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        // ── Create ───────────────────────────────────────────────────────────
        public void Add(Vendor v)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "INSERT INTO Vendors (Name, Email, Phone, PasswordHash) " +
                    "VALUES (@name, @email, @phone, @pwd)";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", v.Name);
                    cmd.Parameters.AddWithValue("@email", v.Email);
                    cmd.Parameters.AddWithValue("@phone", v.Phone);
                    cmd.Parameters.AddWithValue("@pwd", v.PasswordHash);

                    cmd.ExecuteNonQuery();

                    // FIX: use correct property name
                    v.UserId = (int)cmd.LastInsertedId;
                }
            }
        }

        // ── Read by ID ───────────────────────────────────────────────────────
        public Vendor GetById(int id)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT * FROM Vendors WHERE VendorId = @id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        return reader.Read() ? MapVendor(reader) : null;
                    }
                }
            }
        }

        // ── Read by email ────────────────────────────────────────────────────
        public Vendor GetByEmail(string email)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT * FROM Vendors WHERE Email = @email";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email.ToLower());

                    using (var reader = cmd.ExecuteReader())
                    {
                        return reader.Read() ? MapVendor(reader) : null;
                    }
                }
            }
        }

        // ── Check email exists ───────────────────────────────────────────────
        public bool EmailExists(string email)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql = "SELECT COUNT(*) FROM Vendors WHERE Email = @email";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email.ToLower());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // ── Update ───────────────────────────────────────────────────────────
        public void Update(Vendor v)
        {
            using (var conn = _db.GetConnection())
            {
                const string sql =
                    "UPDATE Vendors SET Name=@name, Phone=@phone WHERE VendorId=@id";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", v.Name);
                    cmd.Parameters.AddWithValue("@phone", v.Phone);
                    cmd.Parameters.AddWithValue("@id", v.UserId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Delete ───────────────────────────────────────────────────────────
        public void Delete(int id)
        {
            using (var conn = _db.GetConnection())
            {
                using (var cmd = new MySqlCommand("DELETE FROM Vendors WHERE VendorId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Helper ───────────────────────────────────────────────────────────
        private static Vendor MapVendor(MySqlDataReader r)
        {
            return new Vendor(
                id: Convert.ToInt32(r["VendorId"]),
                name: r["Name"].ToString(),
                email: r["Email"].ToString(),
                phone: r["Phone"].ToString(),
                passwordHash: r["PasswordHash"].ToString()
            )
            {
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}