using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;

namespace Alten.eCommerce.Application.Commands
{
    public record AddWishCommand(string UserEmail, long ProductId) : IRequest<bool>;
    public class AddWishCommandHandler(IWishRepository wishRepository, IProductRepository productRepository, IUserRepository userRepository) : IRequestHandler<AddWishCommand, bool>
    {
        public async Task<bool> Handle(AddWishCommand request, CancellationToken cancellationToken)
        {
            UserEntity? currentUser = await userRepository.GetByEmailAsync(request.UserEmail);
            var wish = (await wishRepository.GetWishByUserIdAsync(currentUser!.Id)).FirstOrDefault();
            var product = await productRepository.GetProductByIdAsync(request.ProductId);
            if (product == null) return false;
            if (wish == null)
            {
                wish = new WishEntity
                {
                    UserId = currentUser.Id,
                    ProductId = request.ProductId,
                    Product =  product,
                    CreatedAt = DateTime.UtcNow.Ticks
                };
                await wishRepository.AddWishAsync(wish);
            }
            else
            {
                try
                {
                    var newWish = new WishEntity
                    {
                        User = currentUser,
                        UserId = currentUser.Id,
                        ProductId = request.ProductId,
                        Product = product,
                        CreatedAt = DateTime.UtcNow.Ticks
                    };
                    await wishRepository.AddWishAsync(newWish);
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
