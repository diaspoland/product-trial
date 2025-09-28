using Alten.eCommerce.Application.Commands;
using Alten.eCommerce.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Alten.eCommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class WishController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCurrentUserWishe()
        {
            return Ok(await sender.Send(new GetAllWishQuery(this.User.FindFirst(ClaimTypes.Email)!.Value)));
        }

        [HttpPost]
        public async Task<IActionResult> AddWish([FromBody] long productId)
        {
            var result = await sender.Send(new AddWishCommand(this.User.FindFirst(ClaimTypes.Email)!.Value, productId));
            return Ok(result);
        }
    }
}
