using AboutEcommerceApplication.Domain.DataTransferObject;
using AboutEcommerceApplication.Service.Service.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AboutEcommerceApplication.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemsController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // POST: api/orderitems
        [HttpPost]
        public async Task<ActionResult<OrderItemResponse>> Create(
            [FromBody] CreateOrderItemRequest request)
        {
            var result = await _orderItemService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT: api/orderitems/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<OrderItemResponse>> Update(
            Guid id,
            [FromBody] UpdateOrderItemRequest request)
        {
            if (id != request.Id)
                return BadRequest("Id in URL does not match request body");

            var result = await _orderItemService.UpdateAsync(request);
            return Ok(result);
        }

        // GET: api/orderitems/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemResponse>> GetById(Guid id)
        {
            var result = await _orderItemService.GetByIdAsync(id);
            return Ok(result);
        }

        // GET: api/orderitems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItemResponse>>> GetAll()
        {
            var result = await _orderItemService.GetAllAsync();
            return Ok(result);
        }

        // DELETE: api/orderitems/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _orderItemService.DeleteAsync(id);
            return NoContent();
        }
    }
}
