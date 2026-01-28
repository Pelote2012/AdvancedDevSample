using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Exceptions;
using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public void ChangeProductPrice(Guid productId, ChangePriceRequest request)
        {
            var product = GetProduct(productId);
            product.ChangePrice(request.NewPrice);
            _repo.Save(product);
        }

        private Product GetProduct(Guid id)
        {
            return _repo.GetById(id)
                ?? throw new ApplicationServiceException("Produit introuvable",System.Net.HttpStatusCode.NotFound);
        }

    }
}
