using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Exceptions;

namespace AdvancedDevSample.Tests.Domain.Entities
{
    public class Product2Tests
    {
        [Fact]
        public void ChangePrice_Should_Update_Price_When_Product_Is_Active()
        {
            // Arrange : Je prépare un produit valide
            var product = new Product2(new Price(10));

            // Act : exécute une action
            product.ChangePrice(new Price(20));

            // Assert : vérification
            Assert.Equal(20, product.Prix.Value);
        }

        [Fact]
        public void ChangePrice_Should_Throw_Exception_When_Product_Is_Inactive()
        {
            // Arrange
            var product = new Product2(new Price(10));

            // Simulation : produit désactivé (via reconstitution ou méthode dédiée)
            //product.IsActive=true;//Accesseur non accessible
            typeof(Product2).GetProperty(nameof(Product2.IsActive))!.SetValue(product, false);

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => product.ChangePrice(new Price(20)));

            Assert.Equal("Impossible de modifier un produit inactif.", exception.Message);
        }

        [Fact]
        public void ApplyDiscount_Should_Decrease_Price()
        {
            // Arrange
            var product = new Product2(new Price(100));
            var discount = new Price(30);

            // Act
            product.ApplyDiscount(discount);

            // Assert
            Assert.Equal(70, product.Prix.Value);
        }

        [Fact]
        public void ApplyDiscount_Should_Throw_When_Resulting_Price_Is_Invalid()
        {
            // Arrange
            var product = new Product2(new Price(20));
            var discount = new Price(30);

            // Act & Assert
            Assert.Throws<DomainException>(() =>
                product.ApplyDiscount(discount));
        }


    }
}