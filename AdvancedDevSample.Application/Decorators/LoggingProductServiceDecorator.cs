using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Interface;
using Microsoft.Extensions.Logging;

namespace AdvancedDevSample.Application.Decorators
{
    public class LoggingProductServiceDecorator : IProductServiceAsync
    {
        private readonly IProductServiceAsync _inner;
        private readonly ILogger<LoggingProductServiceDecorator> _logger;

        public LoggingProductServiceDecorator(
            IProductServiceAsync inner,
            ILogger<LoggingProductServiceDecorator> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task ChangePriceAsync(Guid id, decimal newPrice)
        {
            _logger.LogInformation("Début ChangePriceAsync - ProductId={ProductId}, NewPrice={NewPrice}", id, newPrice);

            await _inner.ChangePriceAsync(id, newPrice);

            _logger.LogInformation("Fin ChangePriceAsync - ProductId={ProductId}", id);
        }
        public async Task<ProductResponse> GetByIdAsync(Guid productId)
        {
            _logger.LogInformation("Début GetByIdAsync - ProductId={ProductId}", productId);

            var result = await _inner.GetByIdAsync(productId);

            _logger.LogInformation("Fin GetByIdAsync - ProductId={ProductId}", productId);

            return result;
        }
    }

}
