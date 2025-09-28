using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Repositories;
using MediatR;

namespace Alten.eCommerce.Application.Queries
{
    public record GetBasketByUserEmailQuery(string Email) : IRequest<IEnumerable<long>>;
    public class GetBasketByUserEmailQueryHandler(IBasketRepository basketRepository, IUserRepository userRepository) : IRequestHandler<GetBasketByUserEmailQuery, IEnumerable<long>>
    {
        public async Task<IEnumerable<long>> Handle(GetBasketByUserEmailQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByEmailAsync(request.Email);
            return (await basketRepository
                    .GetBasketByUserIdAsync(user!.Id))
                    .Select(w => w.ProductId).ToList();
        }
    }
}
