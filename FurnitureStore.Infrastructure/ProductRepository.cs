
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
                new Product { Id = 1, Name = "Стул", Price = 50.00m },
                new Product { Id = 2, Name = "Стол", Price = 150.00m },
                new Product { Id = 3, Name = "Диван", Price = 500.00m }
            };
        }
    }
}
