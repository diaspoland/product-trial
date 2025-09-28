using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public class ProductRepository(eCommerceDbContext dbContext) : IProductRepository
    {
        public async Task<IEnumerable<ProductEntity>> GetAllProductsAsync() => await dbContext.Products.ToListAsync();
        public async Task<ProductEntity?> GetProductByIdAsync(long productId) => await dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId);
        public async Task<ProductEntity?> GetProductByCodeAsync(string productCode) => await dbContext.Products.FirstOrDefaultAsync(p => p.Code == productCode);
        public async Task<IEnumerable<ProductEntity>> GetProductByCategoryAsync(string productCategory) => await dbContext.Products
                                .Where(p => p.Category == productCategory)
                                    .ToListAsync();
        public async Task<ProductEntity?> AddProductAsync(ProductEntity product)
        {
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateProductQuantityAsync(long productid, int quantity)
        {

            return await UpdateProductQuantityAsync(await GetProductByIdAsync(productid), quantity);
        }

        public async Task<bool> UpdateProductQuantityAsync(ProductEntity product, int quantity)
        {
            product.Quantity = quantity;
            product.UpdatedAt = DateTime.UtcNow.Ticks;
            var productEntity = dbContext.Products.Update(product);
            await dbContext.SaveChangesAsync();
            return productEntity.Entity != null;
        }

        public async Task<IList<ProductEntity>> GetAllProductByIdsAsync(IList<long> productIds)
        {
            var products = dbContext.Products.Where(product => productIds.Contains(product.Id));
            return await products.ToListAsync();
        }
    }
}
