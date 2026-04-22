using Microsoft.AspNetCore.Mvc;
using OrderManager.Domain.Entities;
using OrderManager.Infrastructure.Messaging;
using OrderManager.Infrastructure.Repositories;

namespace OrderManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderRepository _orderRepository;

        public OrdersController(OrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderRepository.GetAllAsync();

            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order,
            [FromServices] AuditRepository audit,
            [FromServices] MessageBusService bus)
        {
            await _orderRepository.AddAsync(order);

            await audit.Loggin("CreatedOrder", $"Pedido {order.Id} criado!", order.TenantId);

            await bus.PublishOrderCreated(new { order.Id, order.Value, order.TenantId });

            return Ok(new { Message = "Pedido processado!" });
        }
    }
}
