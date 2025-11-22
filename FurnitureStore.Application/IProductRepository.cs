
using FurnitureStore.Domain;
using System.Collections.Generic;

namespace FurnitureStore.Application
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetProducts();
    }
}
