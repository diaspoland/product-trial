using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alten.eCommerce.Core.Entities
{
    public class BasketEntity
    {
        public Guid Id { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; }
        public UserEntity User { get; set; }
        [ForeignKey("Product")]
        public long ProductId { get; set; }
        public ProductEntity Product { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
