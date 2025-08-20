using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Data_repository
{
    // business logic for managing products
    public class ProductService
    {
        // it uses an IProductRepository to abstract data access
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        // adds a new product to the repository
        public void AddProduct(string name)
        {
            _repository.AddProduct(name);
        }

        // retrieves all products from the repository
        public void PrintAllProducts()
        {
            List<string> products = _repository.GetAllProducts();
            Console.WriteLine("Products in repository:");
            foreach (var product in products)
            {
                Console.WriteLine($"- {product}");
            }
        }
    }
}
