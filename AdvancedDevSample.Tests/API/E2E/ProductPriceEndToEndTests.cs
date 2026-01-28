using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Interfaces.Products;
using AdvancedDevSample.Tests.API.Integration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.API.E2E
{
    public class ProductPriceEndToEndTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly InMemoryProductRepositoryAsync _repo;

        public ProductPriceEndToEndTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _repo = (InMemoryProductRepositoryAsync)
                factory.Services.GetRequiredService<IProductRepositoryAsync>();
        }

        [Fact]
        public async Task User_Can_Change_Product_Price_EndToEnd()
        {
            // 🔹 GIVEN – un produit existe
            var product = new Product2(new Price(10));
            _repo.Seed(product);

            // 🔹 WHEN – l’utilisateur change le prix
            var changeRequest = new ChangePriceRequest { NewPrice = 20 };
            var updateResponse = await _client.PutAsJsonAsync(
                $"/api/productasync/{product.Id}/price",
                changeRequest
            );

            // 🔹 THEN – l’action réussit
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            // 🔹 AND – l’utilisateur récupère le produit
            var getResponse = await _client.GetAsync(
                $"/api/productasync/{product.Id}"
            );

            getResponse.EnsureSuccessStatusCode();

            var json = await getResponse.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<ProductResponse>(json);

            // 🔹 THEN – le prix visible est bien modifié
            Assert.Equal(20, dto!.Price);
        }
    }

}
