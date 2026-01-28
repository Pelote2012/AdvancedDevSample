using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.Application.Fakes
{
    public class FakeProductRepositoryAsync : IProductRepositoryAsync
    {
        public bool WasSaved { get; private set; }
        private readonly Product2 _product;

        public FakeProductRepositoryAsync(Product2 product)
        {
            _product = product;
        }

        public Task<Product2?> GetByIdAsync(Guid id)
        {
            return Task.FromResult<Product2?>(_product);
        }

        public Task SaveAsync(Product2 product)
        {
            WasSaved = true;
            return Task.CompletedTask;
        }
    }

}
