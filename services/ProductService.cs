using MultiVendorSystem.DataAccess;
using MultiVendorSystem.Models;
using System;
using System.Collections.Generic;

namespace MultiVendorSystem.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo = new ProductRepository();
        private readonly CategoryRepository _catRepo = new CategoryRepository();

        public (bool ok, string msg) Add(
            string name, decimal price, int stock, string unit,
            int categoryId, int vendorId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Product name is required.");

            if (price < 0)
                return (false, "Price cannot be negative.");

            if (stock < 0)
                return (false, "Stock cannot be negative.");

            if (!_catRepo.BelongsToVendor(categoryId, vendorId))
                return (false, "Invalid category.");

            Product p = new Product();
            p.Name = name;
            p.Price = price;
            p.Stock = stock;
            p.Unit = unit;
            p.CategoryId = categoryId;
            p.VendorId = vendorId;

            _repo.Add(p);

            return (true, "Product '" + name + "' added with ID " + p.ProductId + ".");
        }

        public List<Product> GetForVendor(int vendorId)
        {
            return _repo.GetByVendor(vendorId);
        }

        public List<Product> GetAll()
        {
            return _repo.GetAll();
        }

        public List<Product> GetByCategory(int cid)
        {
            return _repo.GetByCategory(cid);
        }

        public List<Product> Search(string keyword)
        {
            return _repo.SearchByName(keyword);
        }

        public Product GetById(int id)
        {
            return _repo.GetById(id);
        }

        public (bool ok, string msg) Update(
            int productId, string name, decimal price,
            int stock, string unit, int categoryId, int vendorId)
        {
            if (!_repo.BelongsToVendor(productId, vendorId))
                return (false, "Product not found or access denied.");

            Product p = _repo.GetById(productId);

            p.Name = name;
            p.Price = price;
            p.Stock = stock;
            p.Unit = unit;
            p.CategoryId = categoryId;
            p.VendorId = vendorId;

            _repo.Update(p);

            return (true, "Product updated.");
        }

        public (bool ok, string msg) UpdateStock(int productId, int newStock, int vendorId)
        {
            if (!_repo.BelongsToVendor(productId, vendorId))
                return (false, "Product not found or access denied.");

            _repo.UpdateStock(productId, newStock);

            string status = newStock == 0 ? " — marked Out of Stock." : ".";
            return (true, "Stock updated to " + newStock + status);
        }

        public (bool ok, string msg) Delete(int productId, int vendorId)
        {
            if (!_repo.BelongsToVendor(productId, vendorId))
                return (false, "Product not found or access denied.");

            _repo.Delete(productId);
            return (true, "Product deleted.");
        }

        // Reduces stock after a customer purchase
        public void DeductStock(int productId, int qty)
        {
            Product p = _repo.GetById(productId);
            if (p == null) return;

            int newStock = p.Stock - qty;
            if (newStock < 0) newStock = 0;

            _repo.UpdateStock(productId, newStock);
        }
    }
}