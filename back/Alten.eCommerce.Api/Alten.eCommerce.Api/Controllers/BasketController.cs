using Alten.eCommerce.Application.Commands;
using Alten.eCommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Alten.eCommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Authorize]
    public class BasketController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCurrentUserBasket()
        {
            return Ok(await sender.Send(new GetBasketByUserEmailQuery(this.User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value)));
        }

        [HttpPost]
        public async Task<IActionResult> AddToBasket(long productId,int quantity)
        {
            var result = await sender.Send(new AddBasketItemCommand(this.User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value, productId, quantity));
            return Ok(result);
        }

        [HttpPut("DeleteProductFromCart")]
        public async Task<IActionResult> RemoveProductToBasket(long productId)
        {
            var result = await sender.Send(new RemoveProductToBasketCommand(this.User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value, productId));
            return Ok(result);
        }

        [HttpPost ("ReduceQuantityOfProduct")]
        public async Task<IActionResult> ReduceQuantityOfProduct(long productId)
        {
            var result = await sender.Send(new ReduceQuantityOfProductOnBasketCommand(this.User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value, productId));
            return Ok();
        }
    }
}
