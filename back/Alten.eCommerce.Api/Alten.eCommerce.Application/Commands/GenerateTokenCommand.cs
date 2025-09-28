using Alten.eCommerce.Core.Dto;
using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Token;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Commands
{
    public record GenerateTokenCommand(UserLoginDto UserLoginDto) : IRequest<LoginResponseDto?>;
    public class GenerateTokenCommandHandler(JwtService jwtService) : IRequestHandler<GenerateTokenCommand, LoginResponseDto?>
    {
        public async Task<LoginResponseDto?> Handle(GenerateTokenCommand request, CancellationToken cancellationToken)
        {
            return await jwtService.Authenticate(request.UserLoginDto); ;
        }
    }


}
