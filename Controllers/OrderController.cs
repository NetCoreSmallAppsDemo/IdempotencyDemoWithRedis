using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdempotencyDemoWithRedis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController 
        : ControllerBase
    {
       public OrderController() { }

       [HttpPost]
       public IActionResult CreateOrder(CreateOrderRequest createOrderRequest)
        {
            var order = new Order()
            {
                Id = Guid.NewGuid(),
                Price = createOrderRequest.Price,
                ProductName = createOrderRequest.ProductName

            };

            return Ok(order);
        }
    }
}
