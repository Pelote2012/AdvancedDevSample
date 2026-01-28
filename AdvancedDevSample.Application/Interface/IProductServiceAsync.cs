using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedDevSample.Application.Interface
{
    public interface IProductServiceAsync
    {
        Task ChangePriceAsync(Guid id, decimal newPrice);
        Task<ProductResponse> GetByIdAsync(Guid productId);
    }

}
