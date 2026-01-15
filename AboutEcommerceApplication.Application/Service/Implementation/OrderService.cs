using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Domain.Entities;
using AboutEcommerceApplication.Infrastructure;
using AboutEcommerceApplication.Service.Service.Interface;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AboutEcommerceApplication.Service.Service.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(AppDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
        {
            var items = request.Items
        .Select(item => new OrderItem(
            item.ProductId,
            item.Quantity,
            item.UnitPrice
        ))
        .ToList();

        var order = new Order(items);
               
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<OrderResponse> UpdateAsync(UpdateOrderRequest request)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == request.Id);

            if (order == null)
                throw new KeyNotFoundException("Order not found");

            // Remove existing items
            _context.OrderItems.RemoveRange(order.Items);

        // Add updated items
            var updatedItems = request.Items
                .Select(i => new OrderItem(
                    i.ProductId,
                    i.Quantity,
                    i.UnitPrice
                ))
                .ToList();

        await _context.SaveChangesAsync();

            return _mapper.Map<OrderResponse>(order);
        }

        public async Task<OrderResponse?> GetByIdAsync(Guid id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            return order == null ? null : _mapper.Map<OrderResponse>(order);
        }

        public async Task<IEnumerable<OrderResponse>> GetAllAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderResponse>>(orders);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
