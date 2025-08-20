using System;

namespace _4_Data_repository
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // simulates data storage in memory
            IProductRepository memoryRepo = new InMemoryProductRepository();
            ProductService memoryService = new ProductService(memoryRepo);
            memoryService.AddProduct("Apple");
            memoryService.AddProduct("Banana");
            memoryService.PrintAllProducts();

            Console.WriteLine();

            // simulates data storage in a SQL database
            IProductRepository sqlRepo = new SqlProductRepository();
            ProductService sqlService = new ProductService(sqlRepo);
            sqlService.AddProduct("Carrot");
            sqlService.AddProduct("Date");
            sqlService.PrintAllProducts();
        }
    }
}
