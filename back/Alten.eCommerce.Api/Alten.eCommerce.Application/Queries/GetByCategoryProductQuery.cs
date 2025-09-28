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
    public record GetByCategoryProductQuery(string category) : IRequest<IEnumerable<ProductEntity>>;
    public class GetByCategoryProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetByCategoryProductQuery, IEnumerable<ProductEntity>>
    {
        public async Task<IEnumerable<ProductEntity>> Handle(GetByCategoryProductQuery request, CancellationToken cancellationToken)
        {
            return await productRepository.GetProductByCategoryAsync(request.category);
        }
    }
}
