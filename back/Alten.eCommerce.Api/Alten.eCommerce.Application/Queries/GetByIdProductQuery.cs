using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Queries
{
    public record GetByIdProductQuery(long productId) : IRequest<ProductEntity>;
    public class GetByIdProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetByIdProductQuery, ProductEntity>
    {
        public async Task<ProductEntity> Handle(GetByIdProductQuery request, CancellationToken cancellationToken)
        {
            return await productRepository.GetProductByIdAsync(request.productId);
        }
    }
}
