using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Data_repository
{
    public class SqlProductRepository : IProductRepository
    {

        // simulates database operations using Console.WriteLine 
        private readonly List<string> _simulatedDb = new();
        public List<string> GetAllProducts()
        {
            Console.WriteLine("Simulating SQL SELECT * FROM Products");
            return new List<string>(_simulatedDb);
        }
        public void AddProduct(string name)
        {
            Console.WriteLine($"Simulating SQL INSERT INTO Products ('{name}')");
            _simulatedDb.Add(name);
        }
    }
}
