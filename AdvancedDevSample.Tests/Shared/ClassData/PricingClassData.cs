using AdvancedDevSample.Domain.Entities;
using AdvancedDevSample.Domain.Pricing;
using System.Collections;
using Xunit;
namespace AdvancedDevSample.Tests.Shared.ClassData
{
    public class PricingClassData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { PricingType.Standard, new Price(100), 90m };
            yield return new object[] { PricingType.Vip, new Price(100), 85m };
            yield return new object[] { PricingType.BlackFriday, new Price(100), 70m };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
