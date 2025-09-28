using Alten.eCommerce.Core.Entities;
using Alten.eCommerce.Core.Interfaces.Repositories;
using Alten.eCommerce.Infrastructure.Data;

namespace Alten.eCommerce.Infrastructure.Repositories
{
    public class ContactRepository(eCommerceDbContext eCommerceDbContext) : IContactRepository
    {
        public async Task<bool> SaveContactMessageAsync(ContactEntity contact)
        {
            eCommerceDbContext.Contacts.Add(contact);
            return await eCommerceDbContext.SaveChangesAsync().ContinueWith(t => t.Result > 0);
        }
    }
}
