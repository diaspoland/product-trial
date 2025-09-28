using Alten.eCommerce.Application.Commands;
using Alten.eCommerce.Application.Queries;
using Alten.eCommerce.Core.Dto;
using Alten.eCommerce.Core.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Alten.eCommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController(ISender sender) : ControllerBase
    {
        [HttpGet("")]
        [ProducesResponseType(typeof(IList<ProductEntity>), 200)]
        public async Task<IActionResult> GetAllProducts()
        {
            return Ok(await sender.Send(new GetAllProductQuery()));
        }

        [HttpGet("{productId:long}")]
        public async Task<IActionResult> GetProductById(long productId)
            => Ok(await sender.Send(new GetByIdProductQuery(productId)));

        [HttpGet("code/{productCode}")]
        public async Task<IActionResult> GetProductByCode(string productCode)
            => Ok(await sender.Send(new GetByCodeProductQuery(productCode)));

        [HttpGet("category/{productCategory}")]
        public async Task<IActionResult> GetProductByCategory(string productCategory)
            => Ok(await sender.Send(new GetByCategoryProductQuery(productCategory)));

        [HttpPost("")]
        public async Task<IActionResult> AddProduct([FromBody] ProductEntity product)
        {
            ClaimsPrincipal currentUser = this.User;
            var currentUserName = currentUser.FindFirst(ClaimTypes.Email).Value;
            if (currentUserName.Equals("admin@admin.com", StringComparison.InvariantCultureIgnoreCase))
            {
                var result = await sender.Send(new AddProductCommand(product));
                return Ok(result);
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpPost("productsbyIds")]
        [ProducesResponseType(typeof(IList<ProductEntity>), 200)]
        public async Task<IActionResult> GetAllProductsByIds([FromBody] IList<long> productIds)
        {
            var listBasketproducts = await sender.Send(new GetAllProductByIdsQuery(productIds));
            var dictionnary = listBasketproducts.ToDictionary(p => p.Id, p => p);
            var products = productIds.Select(id => dictionnary[id]).ToList();

            return Ok(products);
        }

        [HttpPost("basketProductsbyIds")]
        [ProducesResponseType(typeof(IList<ProductBasketDto>), 200)]
        public async Task<IActionResult> GetAllBasketProductsByIds([FromBody] IList<long> productIds)
        {
            var listBasketproducts = await sender.Send(new GetAllBasketProductByIdsQuery(productIds, this.User.FindFirst(ClaimTypes.Email)!.Value));
            return Ok(listBasketproducts);
        }
    }
}
