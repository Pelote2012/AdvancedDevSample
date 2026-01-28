using AdvancedDevSample.Domain.Exceptions;
using AdvancedDevSample.Domain.Interfaces.Pricing;
using AdvancedDevSample.Domain.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Entities
{
    public class Product2
    {
        public Guid Id { get; private set; }
        public Price Prix { get; private set; }
        public bool IsActive { get; private set; }

        public Product2(Price prix){
            Prix = prix ?? throw new ArgumentNullException(nameof(prix));
            IsActive = true;
        }
        //Pour l'importation depuis la base
        public Product2(Guid id, Price prix, bool isActive)
        {
            Id = id;
            Prix = prix;//Oh que c'est mal!!!
            IsActive = isActive;
        }
        public void ChangePrice(Price newPrice)//Vérif prix >0 est là
        {
            if (!IsActive)throw new DomainException("Impossible de modifier un produit inactif.");

            Prix = newPrice;
        }
        public void ChangePrice(decimal newPrice)
        {
            ChangePrice(new Price(newPrice));
        }
        public void ApplyDiscount(Price discount)
        {
            ChangePrice(Prix.Subtract(discount));
        }
        public void RecalculatePrice(PricingType pricingType)
        {
            var strategy = PricingPolicy.GetStrategy(pricingType);
            Prix = strategy.CalculatePrice(Prix);
        }
    }
}
