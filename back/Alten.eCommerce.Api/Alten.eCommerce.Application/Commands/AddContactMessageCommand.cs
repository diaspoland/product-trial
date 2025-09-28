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
    public record AddContactMessageCommand(string Email, string Message) : IRequest<bool>;
    public class AddContactMessageCommandHandler(IContactRepository contactRepository) : IRequestHandler<AddContactMessageCommand, bool>
    {
        public async Task<bool> Handle(AddContactMessageCommand request, CancellationToken cancellationToken)
        {
            return await contactRepository.
                SaveContactMessageAsync(new ContactEntity { Email = request.Email, Message = request.Message });
        }
    }
}
