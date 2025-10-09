using Application.DTOs;
using Domain.Interfaces;

namespace Application.UseCases.Orders
{
    public class GetOrdersByCustomerUseCase
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrdersByCustomerUseCase(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<IEnumerable<OrderDto>> ExecuteAsync(int customerId)
        {
            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customerId);

            return orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                UserId = o.UserId,
                ConfigId = o.ConfigId,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                PromotionId = o.PromotionId
            });
        }
    }
}

