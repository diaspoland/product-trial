using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Infrastructure.Data;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public class BasketRepository(eCommerceDbContext dbContext) : IBasketRepository
    {
        public async Task<BasketEntity?> AddBasketAsync(BasketEntity basket)
        {
            var wishEntity = await dbContext.Baskets.AddAsync(basket);
            await dbContext.SaveChangesAsync();
            return wishEntity.Entity;
        }

        public async Task<BasketEntity?> AddProductToBasket(string userId, long productId)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == userId);
            var product = dbContext.Products.FirstOrDefault(p => p.Id == productId);
            var newbasket = new BasketEntity
            {
                User = user,
                UserId = user.Id,
                ProductId = productId,
                Product = product,
                CreatedAt = DateTime.Now
            };
            var entityAdded = await dbContext.Baskets.AddAsync(newbasket);
            await dbContext.SaveChangesAsync();
            return entityAdded.Entity;
        }

        public async Task<bool?> ClearBasket(string userId)
        {
            dbContext.Baskets.RemoveRange(dbContext.Baskets
                .Where(b => b.UserId == userId));
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IList<BasketEntity>> GetBasketByUserIdAsync(string userId)
                => await dbContext.Baskets
                            .Where(b => b.UserId == userId)
                            .ToListAsync();
        public async Task<IList<BasketEntity>> GetBasketWithProductByUserIdAsync(string userId)
                => await dbContext.Baskets
                            .Where(b => b.UserId == userId)
                            .Include(b => b.Product)
                            .ToListAsync();
        public async Task<bool?> RemoveProductFromBasket(string userId, long productId)
        {
            using (var transaction = await dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var product_baskets = dbContext.Baskets
                        .Where(b => b.UserId == userId && b.ProductId == productId)
                        .Include(p => p.Product)
                        .ToList();

                    var productsCount = product_baskets.GroupBy(p => p.ProductId)
                                                    .Select(p => new
                                                    {
                                                        Product = p.First().Product,
                                                        Quantity = p.Count()
                                                    });

                    dbContext.Baskets.RemoveRange(product_baskets);
                    foreach (var item in productsCount)
                    {
                        item.Product!.Quantity += item.Quantity;
                        dbContext.Products.Update(item.Product);
                    }
                    await dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                }
            }
            return true;
        }

        public Task<BasketEntity?> UpdateBasketAsync(BasketEntity basket)
        {
            throw new NotImplementedException();
        }
    }
}
