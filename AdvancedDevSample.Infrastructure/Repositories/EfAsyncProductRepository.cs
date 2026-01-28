using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Products;
using AdvancedDevSample.Infrastructure.Entities;
using AdvancedDevSample.Infrastructure.Exceptions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Infrastructure.Repositories
{
    public class EfAsyncProductRepository : IProductRepositoryAsync
    {
        public async Task<Product2?> GetByIdAsync(Guid id)
        {
            // accès base de données
            try
            {
                //return await _dbContext.Products.FindAsync(id);
                ProductEntity product = new() { Id = id, Price = 10, IsActive = true };

                var domainProduct = new Product2(id: product.Id, prix: new Price(product.Price), isActive: product.IsActive);

                return await Task.FromResult(domainProduct);
            }
            catch (SqlException ex)
            {
                throw new InfrastructureException("Erreur lors de l’accès à la base de données", ex);
            }
        }

        Task IProductRepositoryAsync.SaveAsync(Product2 product)
        {
            throw new NotImplementedException();
        }
    }
}
