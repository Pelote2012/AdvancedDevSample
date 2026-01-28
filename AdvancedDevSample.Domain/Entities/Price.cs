using AdvancedDevSample.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Domain.Entities
{
    public class Price
    {
        public decimal Value { get; }

        public Price(decimal value)
        {
            if (value <= 0)
                throw new DomainException("Le prix doit être positif.");

            Value = value;
        }

        public Price Subtract(Price discount)
        {
            if (discount is null)
                throw new ArgumentNullException(nameof(discount));

            return new Price(Value - discount.Value);
        }
    }
}