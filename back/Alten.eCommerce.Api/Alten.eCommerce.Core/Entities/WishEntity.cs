using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Entities
{
    public class WishEntity
    {
        public int Id { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; }
        public UserEntity User { get; set; }
        [ForeignKey("Product")]
        public long ProductId { get; set; }
        public ProductEntity Product { get; set; }
        public long CreatedAt { get; set; } = DateTime.UtcNow.Ticks;
        public long? UpdatedAt { get; set; } = null;
    }
}
