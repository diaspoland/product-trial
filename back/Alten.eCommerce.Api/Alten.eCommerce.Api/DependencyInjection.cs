using Alten.eCommerce.Application;
using Alten.eCommerce.Core.Token;
using Alten.eCommerce.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Alten.eCommerce.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services, IConfiguration configuration)
        {
            // Add infrastructure services here, e.g., database context, repositories, etc.
            // services.AddDbContext<ApplicationDbContext>(options =>
            //     options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddApplicationDI()
                .AddInfrastructureDI(configuration);


            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = configuration["TokenConfig:Issuer"],
                        ValidAudience = configuration["TokenConfig:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["TokenConfig:SigningKey"]!))
                    };
                });
            services.AddAuthorization();
            services.AddScoped<JwtService>();

            return services;
        }
    }
}
