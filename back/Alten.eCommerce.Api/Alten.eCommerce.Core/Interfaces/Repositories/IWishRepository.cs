using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Interfaces.Repositories
{
    public interface IWishRepository
    {
        Task<IList<Entities.WishEntity>> GetWishByUserIdAsync(string userId);
        Task<Entities.WishEntity?> AddProductToWish(string userId, long productId);
        Task<bool> RemoveProductFromWish(string userId, long productId);
        Task<bool> ClearWish(string userId);
        Task<Entities.WishEntity?> AddWishAsync(Entities.WishEntity wish);
        Task<Entities.WishEntity?> UpdateWishAsync(Entities.WishEntity wish);
    }
}
