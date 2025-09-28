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
    public record GetByCodeProductQuery(string productCode) : IRequest<ProductEntity>;
    public class GetByCodeProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetByCodeProductQuery, ProductEntity>
    {
        public async Task<ProductEntity> Handle(GetByCodeProductQuery request, CancellationToken cancellationToken)
        {
            return await productRepository.GetProductByCodeAsync(request.productCode);
        }
    }
}
