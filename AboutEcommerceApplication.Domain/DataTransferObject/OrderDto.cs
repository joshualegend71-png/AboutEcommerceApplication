using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Domain.DataTransferObject
{
    public partial class OrderResponse : CreateOrderRequest
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
    }

    public partial class CreateOrderRequest
    {
        public List<OrderItemResponse> Items { get; set; } = new();
    }

    public partial class UpdateOrderRequest
    {
        public Guid Id { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
    }
}
