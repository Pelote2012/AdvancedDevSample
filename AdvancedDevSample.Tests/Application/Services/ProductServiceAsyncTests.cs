using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Services;
using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Tests.Application.Fakes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.Application.Services
{
    public class ProductServiceAsyncTests
    {
        [Fact]
        public async Task ChangeProductPriceAsync_Should_Save_Product_When_Price_Is_Valid()
        {
            // Arrange
            var product = new Product2(new Price(10));

            var repo = new FakeProductRepositoryAsync(product);
            var service = new ProductServiceAsync(repo);

            var request = new ChangePriceRequest { NewPrice = 20 };

            // Act
            await service.ChangePriceAsync(product.Id, request);

            // Assert
            Assert.Equal(20, product.Prix.Value);
            Assert.True(repo.WasSaved);
        }

    }
}
