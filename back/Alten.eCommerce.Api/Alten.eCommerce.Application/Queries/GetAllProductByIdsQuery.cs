using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Queries
{
    public record GetAllProductByIdsQuery(IList<long> ProductIds) : IRequest<IList<Core.Entities.ProductEntity>>;
    public class GetAllProductByIdsQueryHandler(IProductRepository productRepository) : IRequestHandler<GetAllProductByIdsQuery, IList<Core.Entities.ProductEntity>>
    {
        public async Task<IList<Core.Entities.ProductEntity>> Handle(GetAllProductByIdsQuery request, CancellationToken cancellationToken)
        {
            return await productRepository.GetAllProductByIdsAsync(request.ProductIds);
        }
    }

}
