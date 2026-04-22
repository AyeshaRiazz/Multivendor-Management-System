using System;

namespace MultiVendorSystem.Models
{
    /// <summary>
    /// Represents a vendor (seller) in the system.
    /// Demonstrates: Inheritance (extends User), Polymorphism (overrides GetRole/GetInfo).
    /// </summary>
    public class Vendor : User
    {
        private string _phone = string.Empty;

        public string Phone
        {
            get => _phone;
            set => _phone = value?.Trim() ?? string.Empty;
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ── Constructors ─────────────────────────────────────────────────────
        public Vendor() { }

        public Vendor(int id, string name, string email, string phone, string passwordHash)
            : base(id, name, email, passwordHash)
        {
            Phone = phone;
        }

        // ── Polymorphism: override abstract method ───────────────────────────
        public override string GetRole() => "Vendor";

        // ── Polymorphism: override virtual method ────────────────────────────
        public override string GetInfo() =>
            $"[Vendor] {Name} | {Email} | Phone: {Phone}";
    }
}