using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public ICollection<OrderItem> Items { get; private set; }

        private Order() { }

        //adding some items to order
        public Order(List<OrderItem> items)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Items = items;
        }
    }
}
