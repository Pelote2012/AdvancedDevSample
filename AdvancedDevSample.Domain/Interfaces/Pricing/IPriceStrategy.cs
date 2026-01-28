using AdvancedDevSample.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Interfaces.Pricing
{
    public interface IPriceStrategy
    {
        decimal CalculatePrice(decimal basePrice);
    }
    public interface IPriceStrategy2
    {
        Price CalculatePrice(Price basePrice);
    }
}
