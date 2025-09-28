using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public class WishRepository(eCommerceDbContext eCommerceDbContext) : IWishRepository
    {
        public async Task<WishEntity?> AddProductToWish(string userId, long productId)
        {
            throw new NotImplementedException();
        }

        public async Task<WishEntity?> AddWishAsync(WishEntity wish)
        {
            var wishEntity = await eCommerceDbContext.Wishes.AddAsync(wish);
            await eCommerceDbContext.SaveChangesAsync();
            return wishEntity.Entity;
        }

        public async Task<bool> ClearWish(string userName)
        {
            eCommerceDbContext.Wishes.RemoveRange(eCommerceDbContext.Wishes
                .Where(w => w.UserId == userName));
            await eCommerceDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IList<WishEntity>> GetWishByUserIdAsync(string userId)
        {
            return await eCommerceDbContext.Wishes
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> RemoveProductFromWish(string userId, long productId)
        {
            eCommerceDbContext.Wishes.RemoveRange(eCommerceDbContext.Wishes
                .Where(w => w.UserId == userId && w.ProductId == productId));
            await eCommerceDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<WishEntity?> UpdateWishAsync(WishEntity wish)
        {
            if (wish != null)
            {
                var existingWish = await eCommerceDbContext.Wishes
                    .FirstOrDefaultAsync(w => w.Id == wish.Id);
                if (existingWish != null)
                {
                    existingWish.UpdatedAt = DateTime.UtcNow.Ticks;
                    eCommerceDbContext.Wishes.Update(existingWish);
                    await eCommerceDbContext.SaveChangesAsync();
                    return existingWish;
                }
            }
            return null;
        }
    }
}
