using AdvancedDevSample.Domain.Interfaces.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Pricing
{
    public static class PricingPolicy
    {
        public static decimal GetDiscountRate(PricingType type)
        {
            return type switch
            {
                PricingType.Discount => 0.9m,
                PricingType.Vip => 0.85m,
                PricingType.BlackFriday => 0.7m,
                _ => 1m
            };
        }
        public static IPriceStrategy2 GetStrategy(PricingType type)
        {
            return type switch
            {
                PricingType.Standard => new StandardPriceStrategy2(),
                PricingType.Vip or PricingType.BlackFriday or PricingType.Discount => new DiscountPriceStrategy2(GetDiscountRate(type)),
                _ => new StandardPriceStrategy2()
            };
        }
    }
}
