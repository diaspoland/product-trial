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
    public record GetAccountByEmailForMetricsQuery(string Email) : IRequest<Core.Dto.DashboardMetricsDto?>;
    public class GetAccountByEmailForMetricsQueryHandler(IUserRepository userRepository,
        IBasketRepository basketRepository, IWishRepository wishRepository) : IRequestHandler<GetAccountByEmailForMetricsQuery, Core.Dto.DashboardMetricsDto?>
    {
        public async Task<Core.Dto.DashboardMetricsDto?> Handle(GetAccountByEmailForMetricsQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByEmailAsync(request.Email);
            if (user is null) return null;
            var baskets = await basketRepository.GetBasketByUserIdAsync(user.Id);
            var wishes = await wishRepository.GetWishByUserIdAsync(user.Id);
            return new Core.Dto.DashboardMetricsDto
            {
                FirstName = user.FirstName,
                NumberOfCartProduct = baskets.Sum(t => t.Quantity),
                NumberOfWishProduct = wishes.Count
            };
        }
    }
}
