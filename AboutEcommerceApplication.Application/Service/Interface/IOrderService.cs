using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Service.Service.Interface
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateAsync(CreateOrderRequest request);
        Task<OrderResponse> UpdateAsync(UpdateOrderRequest request);
        Task<OrderResponse?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderResponse>> GetAllAsync();
        Task<bool> DeleteAsync(Guid id);

    }
}
