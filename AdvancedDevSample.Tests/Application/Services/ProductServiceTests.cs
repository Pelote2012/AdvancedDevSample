using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Services;
using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Pricing;
using AdvancedDevSample.Tests.Application.Fakes;
using AdvancedDevSample.Tests.Shared.ClassData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.Application.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public void ChangeProductPrice_Should_Save_Product_When_Price_Is_Valid()
        {
            // Arrange
            var product = new Product();
            product.ChangePrice(10);// état initial valide

            var repo = new FakeProductRepository(product);
            var service = new ProductService(repo);

            // Act
            var request = new ChangePriceRequest { NewPrice = 20 };
            service.ChangeProductPrice(product.Id, request);

            // Assert
            Assert.Equal(20, product.Price);
            Assert.True(repo.WasSaved);
        }

        [Theory]
        [InlineData(PricingType.Standard, 0.9)]
        [InlineData(PricingType.Vip, 0.85)]
        [InlineData(PricingType.BlackFriday, 0.7)]
        public void PricingPolicy_Should_Return_Correct_Rate(PricingType type, decimal expectedRate)
        {
            var rate = PricingPolicy.GetDiscountRate(type);
            Assert.Equal(expectedRate, rate);
        }

        public static IEnumerable<object[]> PricingScenarios =>
            new List<object[]>
            {
                new object[] { PricingType.Standard, 0.9m },
                new object[] { PricingType.Vip, 0.85m },
                new object[] { PricingType.BlackFriday, 0.7m }
            };

        [Theory]
        [MemberData(nameof(PricingScenarios))]
        public void RecalculatePrice_Should_Apply_Correct_Discount(PricingType pricingType, decimal expectedFactor)
        {
            var product = new Product2(new Price(100));
            product.RecalculatePrice(pricingType);
            Assert.Equal(100 * expectedFactor, product.Prix.Value);
        }

        [Theory]
        [ClassData(typeof(PricingClassData))]
        public void RecalculatePrice2_Should_Apply_Correct_Discount(PricingType pricingType, Price initialPrice, decimal expectedPrice)
        {
            var product = new Product2(initialPrice);
            product.RecalculatePrice(pricingType);
            Assert.Equal(expectedPrice, product.Prix.Value);
        }

    }
}
