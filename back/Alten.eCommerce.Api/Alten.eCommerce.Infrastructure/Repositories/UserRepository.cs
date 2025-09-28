using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Core.Token;
using Alten.eCommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public class UserRepository(eCommerceDbContext dbContext) : IUserRepository
    {
        public async Task<UserEntity> AddUserAsync(UserEntity userEntity)
        {
            if (userEntity == null)
                throw new ArgumentNullException(nameof(userEntity));
            var user = await GetByEmailAsync(userEntity.Email);
            if (user != null)
            {
                return user;
            }
            else
            {
                userEntity.Password = PasswordHashHandler.HashPassword(userEntity.Password);
                var userInDb = await dbContext.AddAsync(userEntity);
                dbContext.SaveChanges();

                return userInDb.Entity;
            }
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public Task<UserEntity> UpdateUserAsync(UserEntity userEntity)
        {
            throw new NotImplementedException();
        }
    }
}
