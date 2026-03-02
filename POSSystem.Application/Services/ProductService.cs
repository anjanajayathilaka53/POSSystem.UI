using POSSystem.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace POSSystem.Application.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public List<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}