using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<Entities.UserEntity?> GetByEmailAsync(string email);
        Task<Entities.UserEntity> AddUserAsync(Entities.UserEntity userEntity);
        Task<Entities.UserEntity> UpdateUserAsync(Entities.UserEntity userEntity);
    }
}
