using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.API.Integration
{
    public class InMemoryProductRepositoryAsync : IProductRepositoryAsync
    {
        private readonly Dictionary<Guid, Product2> _store = new();

        public Task<Product2?> GetByIdAsync(Guid id)
            => Task.FromResult(_store.TryGetValue(id, out var p) ? p : null);

        public Task SaveAsync(Product2 product)
        {
            _store[product.Id] = product;
            return Task.CompletedTask;
        }

        // Helper pour initialiser le test
        public void Seed(Product2 product)
            => _store[product.Id] = product;
    }
}
