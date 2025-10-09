using Application.DTOs;
using Application.UseCases.Orders;
using Microsoft.AspNetCore.Mvc;

namespace ElectricitycarManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly CreateOrderUseCase _createOrderUseCase;
        private readonly GetOrdersByCustomerUseCase _getOrdersByCustomerUseCase;

        public OrdersController(
            CreateOrderUseCase createOrderUseCase,
            GetOrdersByCustomerUseCase getOrdersByCustomerUseCase)
        {
            _createOrderUseCase = createOrderUseCase;
            _getOrdersByCustomerUseCase = getOrdersByCustomerUseCase;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
        {
            var order = await _createOrderUseCase.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetByCustomer), new { customerId = order.CustomerId }, order);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetByCustomer(int customerId)
        {
            var orders = await _getOrdersByCustomerUseCase.ExecuteAsync(customerId);
            return Ok(orders);
        }
    }
}

