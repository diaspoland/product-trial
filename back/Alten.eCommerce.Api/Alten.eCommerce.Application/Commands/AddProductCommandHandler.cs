using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Application.Commands
{
    public record AddProductCommand(ProductEntity Product): IRequest<ProductEntity>;

    public class AddProductCommandHandler(IProductRepository productRepository) : IRequestHandler<AddProductCommand, ProductEntity>
    {
        public async Task<ProductEntity> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            request.Product.CreatedAt = DateTime.UtcNow.Ticks;
            var product = await productRepository.AddProductAsync(request.Product);
            return product;
        }
    }
}
