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
    public record GetAllProductQuery : IRequest<IEnumerable<ProductEntity>>;
    public class GetAllProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetAllProductQuery, IEnumerable<ProductEntity>>
    {
        public async Task<IEnumerable<ProductEntity>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            return await productRepository.GetAllProductsAsync();
        }
    }
}
