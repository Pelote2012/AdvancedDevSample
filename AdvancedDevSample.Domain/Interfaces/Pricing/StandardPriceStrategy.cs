using AdvancedDevSample.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Interfaces.Pricing
{
    public class StandardPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice)
        {
            return basePrice;
        }
    }
    public class StandardPriceStrategy2 : IPriceStrategy2
    {
        public Price CalculatePrice(Price basePrice) => basePrice;
    }
}
