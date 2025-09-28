using Alten.eCommerce.Core.Dto;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Queries
{
    public record GetAllBasketProductByIdsQuery(IList<long> ProductIds, string UserEmail) :IRequest<IList<ProductBasketDto>>;
    public class GetAllBasketProductByIdsQueryHandeler(IBasketRepository basketRepository, IUserRepository userRepository, IProductRepository productRepository) : IRequestHandler<GetAllBasketProductByIdsQuery, IList<ProductBasketDto>>
    {
        public async Task<IList<ProductBasketDto>> Handle(GetAllBasketProductByIdsQuery request, CancellationToken cancellationToken)
        {
            var basketEntities = await basketRepository
                    .GetBasketWithProductByUserIdAsync((await userRepository.GetByEmailAsync( request.UserEmail ))!.Id);
            return basketEntities.GroupBy(userbaket => userbaket.ProductId)
                .Select(t => new ProductBasketDto
                {
                    Id = t.First().ProductId,
                    Name = t.First().Product!.Name,
                    Price = t.First().Product!.Price,
                    Quantity = t.First().Product!.Quantity,
                    Category = t.First().Product!.Category,
                    Description = t.First().Product!.Description,
                    Image = t.First().Product!.Image,
                    Code = t.First().Product!.Code,
                    CreatedAt = t.First().Product!.CreatedAt,
                    InternalReference = t.First().Product!.InternalReference,
                    InventoryStatus = t.First().Product!.InventoryStatus,
                    Rating = t.First().Product!.Rating,
                    ShellId = t.First().Product!.ShellId,
                    UpdatedAt = t.First().Product!.UpdatedAt,
                    BasketGuid = t.First().Id.ToString(),
                    BasketQuantity = t.Sum(i=>i.Quantity),
                } ).ToList();
        }
    }
}
