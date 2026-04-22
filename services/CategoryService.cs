using MultiVendorSystem.DataAccess;
using MultiVendorSystem.Models;
using System.Collections.Generic;

namespace MultiVendorSystem.Services
{
    public class CategoryService
    {
        private readonly CategoryRepository _repo = new CategoryRepository();

        // ── Create ─────────────────────────────────────────────────────────
        public System.Tuple<bool, string> Add(string name, string description, int vendorId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return System.Tuple.Create(false, "Category name is required.");

            var cat = new Category
            {
                Name = name,
                Description = description,
                VendorId = vendorId
            };

            _repo.Add(cat);

            return System.Tuple.Create(
                true,
                "Category '" + name + "' created with ID " + cat.CategoryId
            );
        }

        // ── Read ───────────────────────────────────────────────────────────
        public List<Category> GetForVendor(int vendorId)
        {
            return _repo.GetByVendor(vendorId);
        }

        public List<Category> GetAll()
        {
            return _repo.GetAll();
        }

        public Category GetById(int id)
        {
            return _repo.GetById(id);
        }

        // ── Update ─────────────────────────────────────────────────────────
        public System.Tuple<bool, string> Update(int catId, string newName, string newDesc, int vendorId)
        {
            if (!_repo.BelongsToVendor(catId, vendorId))
                return System.Tuple.Create(false, "Category not found or access denied.");

            var cat = _repo.GetById(catId);

            if (cat == null)
                return System.Tuple.Create(false, "Category not found.");

            cat.Name = newName;
            cat.Description = newDesc;

            _repo.Update(cat);

            return System.Tuple.Create(true, "Category updated.");
        }

        // ── Delete ─────────────────────────────────────────────────────────
        public System.Tuple<bool, string> Delete(int catId, int vendorId)
        {
            if (!_repo.BelongsToVendor(catId, vendorId))
                return System.Tuple.Create(false, "Category not found or access denied.");

            _repo.Delete(catId);

            return System.Tuple.Create(true, "Category deleted.");
        }
    }
}