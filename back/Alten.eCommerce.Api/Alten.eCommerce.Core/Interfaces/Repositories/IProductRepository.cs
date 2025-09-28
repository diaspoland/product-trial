using Alten.eCommerce.Core.Entities;

namespace Alten.eCommerce.Core.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductEntity>> GetAllProductsAsync();
        Task<ProductEntity?> GetProductByIdAsync(long productId);
        Task<ProductEntity?> GetProductByCodeAsync(string productCode);
        Task<IEnumerable<ProductEntity>> GetProductByCategoryAsync(string productCategory);
        Task<ProductEntity?> AddProductAsync(ProductEntity product);
        Task<bool> UpdateProductQuantityAsync(long productid, int quantity);
        Task<bool> UpdateProductQuantityAsync(ProductEntity product, int quantity);
        Task<IList<ProductEntity>> GetAllProductByIdsAsync(IList<long> productIds);
    }
}
