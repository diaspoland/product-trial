using Alten.eCommerce.Core.Entities;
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
    public record AddBasketItemCommand(string UserEmail, long ProductId, int Quantity) : IRequest<bool>;
    public class AddBasketItemCommandHandler(IProductRepository productRepository, IBasketRepository basketRepository, IUserRepository userRepository) : IRequestHandler<AddBasketItemCommand, bool>
    {
        public async Task<bool> Handle(AddBasketItemCommand request, CancellationToken cancellationToken)
        {
            UserEntity? currentUser = await userRepository.GetByEmailAsync(request.UserEmail);
            var basket = (await basketRepository.GetBasketByUserIdAsync(currentUser!.Id)).FirstOrDefault();
            var product = await productRepository.GetProductByIdAsync(request.ProductId);
            
            if (product == null) return false;
            else
            {
                if (product.Quantity < request.Quantity) return false;
            }
            if (basket == null)
            {
                basket = new BasketEntity
                {
                    UserId = currentUser.Id,
                    ProductId = request.ProductId,
                    Product = product,
                    Quantity = request.Quantity,
                    CreatedAt = DateTime.Now
                };
                await basketRepository.AddBasketAsync(basket);
                await productRepository.UpdateProductQuantityAsync(product, product.Quantity - request.Quantity);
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
                        Quantity = request.Quantity,
                        CreatedAt = DateTime.Now
                    };
                    await basketRepository.AddBasketAsync(newbasket);
                    await productRepository.UpdateProductQuantityAsync(product, product.Quantity - request.Quantity);
                }
                catch (Exception ex)
                {
                    //Logging - TODO
                    return false;
                }
            }
            return true;
        }
    }
}
