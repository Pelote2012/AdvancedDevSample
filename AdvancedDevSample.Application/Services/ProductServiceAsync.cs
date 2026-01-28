using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Exceptions;
using AdvancedDevSample.Application.Interface;
using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Pricing;
using AdvancedDevSample.Domain.Interfaces.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Application.Services
{
   /// <summary>
   /// Service contenant les méthodes asynchrone concernant les produit
   /// </summary>
    public class ProductServiceAsync : IProductServiceAsync
    {
        private readonly IProductRepositoryAsync _asyncRepo;

        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="repo">Doit herité de IProductRepositoryAsync</param>
        public ProductServiceAsync(IProductRepositoryAsync repo)
        {
            _asyncRepo = repo;
        }
        /// <summary>
        /// Changement d'un prix de produit
        /// </summary>
        /// <param name="productId">Identifiant du produit</param>
        /// <param name="request">Infos concernant le changement de prix</param>
        /// <returns></returns>
        /// <exception cref="ApplicationServiceException"></exception>
        public async Task ChangePriceAsync(Guid productId, ChangePriceRequest request)
        {
            var product = await _asyncRepo.GetByIdAsync(productId)
                ?? throw new ApplicationServiceException("Produit introuvable", System.Net.HttpStatusCode.NotFound);

            product.ChangePrice(request.NewPrice);//NE CHANGE PAS!!!

            await _asyncRepo.SaveAsync(product);
        }

        public async Task ApplyPricingAsync(Guid productId, PricingContext context)
        {
            var product = await _asyncRepo.GetByIdAsync(productId)
                ?? throw new ApplicationServiceException("Produit introuvable", System.Net.HttpStatusCode.NotFound);

            product.RecalculatePrice(context.priceType);

            await _asyncRepo.SaveAsync(product);
        }

        public async Task ChangePriceAsync(Guid productId, decimal newPrice)
        {
            var product = await _asyncRepo.GetByIdAsync(productId)
                ?? throw new ApplicationServiceException("Produit introuvable", System.Net.HttpStatusCode.NotFound);

            product.ChangePrice(newPrice);//NE CHANGE PAS!!!

            await _asyncRepo.SaveAsync(product);
        }

        public async Task<ProductResponse> GetByIdAsync(Guid productId)
        {
            var product = await _asyncRepo.GetByIdAsync(productId)
                ?? throw new ApplicationServiceException("Produit introuvable", System.Net.HttpStatusCode.NotFound);

            // Mapping explicite (important pédagogiquement)
            return new ProductResponse
            {
                Id = product.Id,
                Price = product.Prix.Value
            };
        }
    }
}
