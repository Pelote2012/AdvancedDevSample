using AdvancedDevSample.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Interfaces.Pricing
{
    public class DiscountPriceStrategy : IPriceStrategy
    {
        private readonly decimal _discountRate;

        public DiscountPriceStrategy(decimal discountRate)
        {
            _discountRate = discountRate;
        }

        public decimal CalculatePrice(decimal basePrice)
        {
            return basePrice * (1 - _discountRate);
        }
    }
    public class DiscountPriceStrategy2 : IPriceStrategy2
    {
        private readonly decimal _rate; // ex: 0.10m pour -10%

        public DiscountPriceStrategy2(decimal rate)
        {
            _rate = rate;
        }

        public Price CalculatePrice(Price basePrice)
        {
            var newValue = basePrice.Value * (1 - _rate);
            return new Price(newValue);
        }
    }
}
