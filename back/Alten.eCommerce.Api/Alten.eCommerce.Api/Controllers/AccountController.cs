using Alten.eCommerce.Application.Commands;
using Alten.eCommerce.Application.Queries;
using Alten.eCommerce.Core.Dto;
using Alten.eCommerce.Core.Token;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Alten.eCommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController(ISender sender) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("token")]
        public async Task<ActionResult<LoginResponseDto>> GenerateToken(UserLoginDto loginDto)
        {
            var token = await sender.Send(new GenerateTokenCommand(loginDto));
            if (token is null)
                return Unauthorized("Invalid Credentials");
            return Ok(token);
        }

        [AllowAnonymous]
        [HttpPost("account")]
        [ProducesResponseType(typeof(UserRegisterDto), 200)]
        [ProducesResponseType(typeof(ModelStateDictionary), 400)]
        [ProducesResponseType(typeof(void), 404)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> CreateAccount(UserRegisterDto registerDto)
        {
            try
            {
                var result = await sender.Send(new AddAccountCommand(new Core.Entities.UserEntity
                {
                    Password = registerDto.Password,
                    Email = registerDto.Email,
                    FirstName = registerDto.FirstName,
                    UserName = registerDto.UserName,
                }));
                return Ok(registerDto);
            }
            catch (Exception ex) {
                return this.StatusCode(500, "[erreur service création d'utilisateur]" + ex.Message);
            }
        }

        [HttpGet("me")]
        [ProducesResponseType(typeof(DashboardMetricsDto), 200)]
        public async Task<IActionResult> GetDashboardMetrics()
        {
            var email = this.User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value;
            var result = await sender.Send(new GetAccountByEmailForMetricsQuery(email));
            if (result is null)
                return NotFound();
            return Ok(result);
        }

    }
}
