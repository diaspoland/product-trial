using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using MediatR;

namespace Alten.eCommerce.Application.Queries
{
    public record GetAllWishQuery (string userName): IRequest<IEnumerable<long>>;

    public class GetAllWishQueryHandler(IWishRepository wishRepository, IUserRepository userRepository) : IRequestHandler<GetAllWishQuery, IEnumerable<long>>
    {
        public async Task<IEnumerable<long>> Handle(GetAllWishQuery request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByEmailAsync(request.userName);
            return (await wishRepository
                    .GetWishByUserIdAsync(user!.Id))
                    .Select(w => w.ProductId).ToList();
        }
    }
}