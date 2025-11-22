
using FurnitureStore.Application;
using FurnitureStore.Domain;
using System.Collections.Generic;

namespace FurnitureStore.Infrastructure
{
    public class ProductRepository : IProductRepository
    {
        public IEnumerable<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Chair", Price = 50.00m },
                new Product { Id = 2, Name = "Table", Price = 150.00m },
                new Product { Id = 3, Name = "Sofa", Price = 500.00m }
            };
        }
    }
}
