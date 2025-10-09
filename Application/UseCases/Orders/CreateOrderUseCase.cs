using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases.Orders
{
    public class CreateOrderUseCase
    {
        private readonly IOrderRepository _orderRepository;

        public CreateOrderUseCase(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OrderDto> ExecuteAsync(CreateOrderDto dto)
        {
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                UserId = dto.UserId,
                ConfigId = dto.ConfigId,
                OrderDate = DateTime.Now,
                TotalAmount = dto.TotalAmount,
                Status = "Pending",
                PromotionId = dto.PromotionId
            };

            var createdOrder = await _orderRepository.AddAsync(order);

            return new OrderDto
            {
                OrderId = createdOrder.OrderId,
                CustomerId = createdOrder.CustomerId,
                UserId = createdOrder.UserId,
                ConfigId = createdOrder.ConfigId,
                OrderDate = createdOrder.OrderDate,
                TotalAmount = createdOrder.TotalAmount,
                Status = createdOrder.Status,
                PromotionId = createdOrder.PromotionId
            };
        }
    }
}

