using Alten.eCommerce.Core.Dto;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Alten.eCommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class ContactController(ISender sender) : ControllerBase
    {
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> PostMessage([FromBody] ContactDto message)
        {
            var result = await sender.Send(new Application.Commands.AddContactMessageCommand(message.Email, message.Message));
            return Ok(result);
        }
    }
}
