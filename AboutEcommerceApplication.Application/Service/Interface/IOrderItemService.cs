using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Service.Service.Interface
{
    public interface IOrderItemService
    {
        Task<OrderItemResponse> CreateAsync(CreateOrderItemRequest request);

        Task<OrderItemResponse> UpdateAsync(UpdateOrderItemRequest request);

        Task<OrderItemResponse> GetByIdAsync(Guid id);

        Task<IEnumerable<OrderItemResponse>> GetAllAsync();

        Task DeleteAsync(Guid id);
    }

}
