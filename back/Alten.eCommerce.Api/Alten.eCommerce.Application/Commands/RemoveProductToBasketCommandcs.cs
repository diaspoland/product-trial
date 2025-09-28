using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Repositories;
using MediatR;

namespace Alten.eCommerce.Application.Commands
{
    public record RemoveProductToBasketCommand(string Email, long ProductId) : IRequest<bool>;
    public class RemoveProductToBasketCommandHandler(IBasketRepository basketRepository, IUserRepository userRepository) : IRequestHandler<RemoveProductToBasketCommand, bool>
    {
        public async Task<bool> Handle(RemoveProductToBasketCommand request, CancellationToken cancellationToken)
        {
            var currentUser = await userRepository.GetByEmailAsync(request.Email);
            if (currentUser is null) return false;

            return (await basketRepository.RemoveProductFromBasket(currentUser.Id, request.ProductId)).Value;
        }
    }
}
