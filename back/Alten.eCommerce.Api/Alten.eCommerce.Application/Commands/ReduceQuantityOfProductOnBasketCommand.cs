using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Commands
{
    public record ReduceQuantityOfProductOnBasketCommand(string Email, long productId) : IRequest<bool>;
    public class ReduceQuantityOfProductOnBasketCommandHandler(IUserRepository userRepository, IBasketRepository basketRepository, IProductRepository productRepository) : IRequestHandler<ReduceQuantityOfProductOnBasketCommand, bool>
    {
        public async Task<bool> Handle(ReduceQuantityOfProductOnBasketCommand request, CancellationToken cancellationToken)
        {
            var currentUser = await userRepository.GetByEmailAsync(request.Email);

            throw new NotImplementedException();
        }
    }
}
