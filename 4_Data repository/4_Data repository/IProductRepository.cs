using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Data_repository
{
    // storing and retrieving products
    public interface IProductRepository
    {
        List<string> GetAllProducts();
        void AddProduct(string name);
    }
}
