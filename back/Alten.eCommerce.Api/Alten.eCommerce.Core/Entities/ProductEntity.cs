using Alten.eCommerce.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Entities
{
    
    public class ProductEntity
    {
        public long Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Image { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string InternalReference { get; set; }
        public  int ShellId { get; set; }
        public Inventory InventoryStatus { get; set; }
        public int Rating { get; set; }
        public long CreatedAt { get; set; } = DateTime.UtcNow.Ticks;
        public long UpdatedAt { get; set; } = 0;
    }
}
