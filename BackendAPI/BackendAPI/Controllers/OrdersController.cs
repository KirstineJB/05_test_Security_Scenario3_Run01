using BackendAPI.Data;
using BackendAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<OrderResponse>> GetOrders()
        {
            var orders = OrderMock.Orders
                .Join(UserMock.Users,
                    order => order.UserId,
                    user => user.Id,
                    (order, user) => MapToResponse(order, user))
                .ToList();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public ActionResult<OrderResponse> GetOrder(int id)
        {
            var order = OrderMock.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound();

            var user = UserMock.Users.FirstOrDefault(u => u.Id == order.UserId);
            if (user == null)
                return NotFound();

            return Ok(MapToResponse(order, user));
        }

        private static OrderResponse MapToResponse(Order order, User user) => new()
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            UserName = user.Name,
            UserEmail = user.Email,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,
            Status = order.Status.ToString(),
            ShippingCity = order.ShippingCity
        };
    }
}
