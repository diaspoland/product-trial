using Alten.eCommerce.Core.Entities;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public interface IBasketRepository
    {
        Task<IList<Core.Entities.BasketEntity>> GetBasketByUserIdAsync(string userId);
        Task<IList<BasketEntity>> GetBasketWithProductByUserIdAsync(string userId);
        Task<Core.Entities.BasketEntity?> AddProductToBasket(string userId, long productId);
        Task<bool?> RemoveProductFromBasket(string userId, long productId);
        Task<bool?> ClearBasket(string userId);
        Task<Core.Entities.BasketEntity?> AddBasketAsync(Core.Entities.BasketEntity basket);
        Task<Core.Entities.BasketEntity?> UpdateBasketAsync(Core.Entities.BasketEntity basket);
    }
}