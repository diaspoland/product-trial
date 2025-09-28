using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Repositories;
using MediatR;

namespace Alten.eCommerce.Application.Commands
{
    public record AddProductInBasketCommand(string UserEmail, long ProductId) : IRequest<bool>;
    public class AddProductInBasketCommandHandler(IProductRepository productRepository, IUserRepository userRepository, IBasketRepository basketRepository) : IRequestHandler<AddProductInBasketCommand, bool>
    {
        public async Task<bool> Handle(AddProductInBasketCommand request, CancellationToken cancellationToken)
        {
            UserEntity? currentUser = await userRepository.GetByEmailAsync(request.UserEmail);
            var basket = (await basketRepository.GetBasketByUserIdAsync(currentUser!.Id)).FirstOrDefault();
            var product = await productRepository.GetProductByIdAsync(request.ProductId);
            if (product == null) return false;
            if (basket == null)
            {
                basket = new BasketEntity
                {
                    UserId = currentUser.Id,
                    ProductId = request.ProductId,
                    Product = product,
                    CreatedAt = DateTime.Now
                };
                await basketRepository.AddBasketAsync(basket);
            }
            else
            {
                try
                {
                    var newbasket = new BasketEntity
                    {
                        User = currentUser,
                        UserId = currentUser.Id,
                        ProductId = request.ProductId,
                        Product = product,
                        CreatedAt = DateTime.Now
                    };
                    await basketRepository.AddBasketAsync(newbasket);
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return true;

        }
    }
}
