using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Data_repository
{
    // It stores products in a private in-memory list
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<string> _products = new();

        public List<string> GetAllProducts()
        {
            return new List<string>(_products);
        }

        public void AddProduct(string name)
        {
            _products.Add(name);
        }
    }
}
