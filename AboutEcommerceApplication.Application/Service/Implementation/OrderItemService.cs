using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Domain.Entities;
using AboutEcommerceApplication.Infrastructure;
using AboutEcommerceApplication.Service.Service.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Service.Service.Implementation
{
    public class OrderItemService : IOrderItemService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;


        public OrderItemService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task <OrderItemResponse> CreateAsync (CreateOrderItemRequest request)
        {
            var orderItem = new OrderItem(
                request.ProductId,
                request.Quantity,
                request.UnitPrice
            );

            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();

            return _mapper.Map<OrderItemResponse>(orderItem);
        }

        public async Task <OrderItemResponse> UpdateAsync (UpdateOrderItemRequest request)
        {
            var orderItem = await _context.OrderItems
                .FirstOrDefaultAsync(x => x.Id == request.Id);

            if (orderItem == null)
                throw new KeyNotFoundException("Order item not found");

            orderItem.Update(
                request.ProductId,
                request.Quantity,
                request.UnitPrice
            ); 

            await _context.SaveChangesAsync();

            return _mapper.Map<OrderItemResponse>(orderItem);
        }

        public async Task<OrderItemResponse> GetByIdAsync(Guid id)
        {
            var orderItem = await _context.OrderItems
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (orderItem == null)
                throw new KeyNotFoundException("Order item not found");

            return _mapper.Map<OrderItemResponse>(orderItem);
        }

        public async Task<IEnumerable<OrderItemResponse>> GetAllAsync()
        {
            var orderItems = await _context.OrderItems
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderItemResponse>>(orderItems);
        }
        public async Task DeleteAsync(Guid id)
        {
            var orderItem = await _context.OrderItems
                .FirstOrDefaultAsync(x => x.Id == id);

            if (orderItem == null)
                throw new KeyNotFoundException("Order item not found");

            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
        }
    }
}
