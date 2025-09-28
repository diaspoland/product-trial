using Alten.eCommerce.Core.Entities;

namespace Alten.eCommerce.Core.Dto
{
    public class ProductBasketDto : ProductEntity
    {
        public string BasketGuid { get; set; }
        public int BasketQuantity { get; set; }
    }
}
