using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Entities
{
    public class ContactEntity
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
    }
}
