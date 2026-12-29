using Microsoft.AspNetCore.Mvc;
using ServiceOrder.Models;
using ServiceOrder.Data;

namespace ServiceOrder.Controllers
{
    /// <summary>
    /// Handles HTTP requests related to orders.
    /// </summary>
    /// <remarks>
    /// Provides API endpoints for accessing and managing order data.
    /// </remarks>
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly OrderStore _orderStore;

        /// <summary>
        /// Initializes the controller with the order store.
        /// </summary>
        /// <param name="orderStore">
        /// The shared store used to access order data.
        /// </param>
        public OrderController(OrderStore orderStore)
        {
            _orderStore = orderStore;
        }

        /// <summary>
        /// Retrieves all available orders.
        /// </summary>
        /// <returns>
        /// An HTTP 200 OK response containing a list of orders.
        /// </returns>
        [HttpGet]
        public IActionResult GetOrders()
        {
            
                List<Order> orders = _orderStore.GetAll();

                return Ok(orders);
        }

        /// <summary>
        /// Retrieves a single order by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the requested order.</param>
        /// <returns>
        /// HTTP 200 OK if the order exists,
        /// or HTTP 404 Not Found otherwise.
        /// </returns>
        [HttpGet("{id}")]
        public IActionResult GetOrderById(string id)
        {
            Order? order = _orderStore.GetById(id);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Order not found."
                });
            }

            return Ok(order);
        }

        /// <summary>
        /// Creates a new order.
        /// </summary>
        /// <param name="order">The order supplied by the client.</param>
        /// <returns>
        /// HTTP 201 Created if the order is added,
        /// HTTP 400 Bad Request if validation fails,
        /// or HTTP 409 Conflict if the identifier already exists.
        /// </returns>
        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            if (!_orderStore.TryAdd(order))
            {
                return Conflict(new
                {
                    message = "An order with this ID already exists."
                });
            }

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = order.OrderId },
                order
                );
            }
    }
}
