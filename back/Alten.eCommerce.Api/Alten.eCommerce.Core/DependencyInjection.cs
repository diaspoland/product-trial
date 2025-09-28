using Microsoft.Extensions.DependencyInjection;

namespace Alten.eCommerce.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services)
        {
            // Add core services here, e.g., domain services, business logic, etc.
            return services;
        }
    }
}
