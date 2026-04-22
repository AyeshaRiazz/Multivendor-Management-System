using MultiVendorSystem.DataAccess;
using MultiVendorSystem.Helpers;
using MultiVendorSystem.Models;

namespace MultiVendorSystem.Services
{
    /// <summary>
    /// Business logic for vendor authentication and management.
    /// </summary>
    public class VendorService
    {
        private readonly VendorRepository _repo = new VendorRepository();

        // ── Registration ─────────────────────────────────────────────────────
        public System.Tuple<bool, string> Register(
            string name, string email, string phone, string password)
        {
            if (string.IsNullOrWhiteSpace(name))
                return System.Tuple.Create(false, "Name is required.");

            if (string.IsNullOrWhiteSpace(email))
                return System.Tuple.Create(false, "Email is required.");

            if (string.IsNullOrWhiteSpace(password))
                return System.Tuple.Create(false, "Password is required.");

            if (password.Length < 6)
                return System.Tuple.Create(false, "Password must be at least 6 characters.");

            if (_repo.EmailExists(email))
                return System.Tuple.Create(false, "Email is already registered.");

            var vendor = new Vendor
            {
                Name = name,
                Email = email,
                Phone = phone,
                PasswordHash = PasswordHelper.Hash(password)
            };

            _repo.Add(vendor);

            return System.Tuple.Create(
                true,
                "Registration successful! Your Vendor ID is " + vendor.UserId
            );
        }

        // ── Login ────────────────────────────────────────────────────────────
        public Vendor Login(string email, string password)
        {
            var vendor = _repo.GetByEmail(email);

            if (vendor == null)
                return null;

            if (PasswordHelper.Verify(password, vendor.PasswordHash))
                return vendor;

            return null;
        }
    }
}