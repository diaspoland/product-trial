using Alten.eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Interfaces.Repositories
{
    public interface IContactRepository
    {
        Task<bool> SaveContactMessageAsync(ContactEntity contact);
    }
}
