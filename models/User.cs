using System;

namespace MultiVendorSystem.Models
{
    /// <summary>
    /// Abstract base class for all system users.
    /// Demonstrates: Abstraction (abstract class + method), Encapsulation (private fields).
    /// </summary>
    public abstract class User
    {
        // ── Private backing fields (Encapsulation) ───────────────────────────
        private int _userId;
        private string _name = string.Empty;
        private string _email = string.Empty;

        // ── Public properties with controlled access ─────────────────────────
        public int UserId
        {
            get => _userId;
            set
            {
                if (value < 0) throw new ArgumentException("UserId cannot be negative.");
                _userId = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty.");
                _email = value.Trim().ToLower();
            }
        }

        public string PasswordHash { get; set; } = string.Empty;

        // ── Constructor ──────────────────────────────────────────────────────
        protected User() { }

        protected User(int id, string name, string email, string passwordHash)
        {
            UserId = id;
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        // ── Abstract method → forces subclasses to implement (Abstraction) ───
        public abstract string GetRole();

        // ── Virtual method → can be overridden (Polymorphism) ───────────────
        public virtual string GetInfo() =>
            $"[{GetRole()}] {Name} | {Email}";

        public override string ToString() => GetInfo();
    }
}