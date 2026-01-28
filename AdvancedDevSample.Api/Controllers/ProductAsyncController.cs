using AdvancedDevSample.Application.DTOs;
using AdvancedDevSample.Application.Exceptions;
using AdvancedDevSample.Application.Interface;
using AdvancedDevSample.Application.Services;
using AdvancedDevSample.Domain.Exceptions;
using AdvancedDevSample.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AdvancedDevSample.Api.Controllers
{
    public class ProductAsyncController : ControllerBase
    {
        private readonly IProductServiceAsync _productService;

        public ProductAsyncController(IProductServiceAsync productService)
        {
            _productService = productService;
        }

        /// <summary> 
        /// Modifie le prix d’un produit existant. 
        /// </summary> 
        /// <remarks> 
        /// Applique les règles métier : 
        /// - le produit doit être actif
        /// - le prix doit être strictement positif 
        /// </remarks> 
        /// <response code="204">Prix modifié avec succès.</response> 
        /// <response code="400">Données invalides.</response> 
        /// <response code="404">Produit introuvable.</response> 
        [HttpPut("{id}/price")]
        public async Task<IActionResult> ChangePrice(Guid id, [FromBody] ChangePriceRequest request)
        {
            try //Inutile avec MiddleWare
            {
                await _productService.ChangePriceAsync(id, request.NewPrice );
                return NoContent(); // 204
            }
            //Inutile avec MiddleWare
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);          // 400 – règle métier violée
            }
            catch (ApplicationServiceException ex)
            {
                return NotFound(ex.Message);            // 404 – cas d’usage impossible
            }
            catch (InfrastructureException ex)
            {
                // log ex ici
                return StatusCode(500, "Erreur technique"); // 500 – incident technique connu
            }
            catch (Exception ex)
            {
                // log ex ici
                return StatusCode(500, "Erreur interne");   // 500 – bug inattendu
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>> Get(Guid id)
        {
            var product = await _productService.GetByIdAsync(id);

            return Ok(new ProductResponse
            {
                Id = product.Id,
                Price = product.Price
            });
        }
    }
}
