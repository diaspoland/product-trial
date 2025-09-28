using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Entities
{
    public class OrderEntity
    {
        public long Id { get; set; }
        public string UserId { get; set; }
        public List<ProductEntity> Products { get; set; } = new List<ProductEntity>();
        public decimal TotalPrice => Products.Sum(p => p.Price);
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
