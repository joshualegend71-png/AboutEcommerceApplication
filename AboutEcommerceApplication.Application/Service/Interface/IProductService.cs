using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Service.Service.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync();
        Task<ProductResponse?> GetByIdAsync(Guid id);
        Task<ProductResponse> CreateAsync(CreateProductRequest request);
        Task<ProductResponse?> UpdateAsync(UpdateProductRequest request);
        Task<bool> DeleteAsync(Guid id);
    }
}
