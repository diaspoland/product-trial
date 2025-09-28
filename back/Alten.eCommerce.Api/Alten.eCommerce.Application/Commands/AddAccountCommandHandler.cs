using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Commands
{

    public record AddAccountCommand(UserEntity UserEntity) :  IRequest<UserEntity>;
    public class AddAccountCommandHandler(IUserRepository userRepository) : IRequestHandler<AddAccountCommand, UserEntity>
    {
        public async Task<UserEntity> Handle(AddAccountCommand request, CancellationToken cancellationToken)
        {
            return await userRepository.AddUserAsync(request.UserEntity);
        }
    }
}
