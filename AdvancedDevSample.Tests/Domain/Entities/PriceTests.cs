using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Tests.Domain.Entities
{
    public class PriceTests
    {
        [Fact]
        public void Constructor_Should_Create_Price_When_Value_Is_Positive()
        {
            // Act
            var price = new Price(10);

            // Assert
            Assert.Equal(10, price.Value);
        }

        [Fact]
        public void Constructor_Should_Throw_When_Value_Is_Zero_Or_Negative()
        {
            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => new Price(0));

            Assert.Equal("Le prix doit être positif.", exception.Message);
        }

        [Fact]
        public void Subtract_Should_Return_New_Price_When_Result_Is_Positive()
        {
            // Arrange
            var price = new Price(100);
            var discount = new Price(30);

            // Act
            var result = price.Subtract(discount);

            // Assert
            Assert.Equal(70, result.Value);
        }
        [Fact]
        public void Subtract_Should_Throw_When_Result_Is_Invalid()
        {
            // Arrange
            var price = new Price(20);
            var discount = new Price(30);

            // Act & Assert
            Assert.Throws<DomainException>(() => price.Subtract(discount));
        }
    }
}
