using ServiceOrder.Models;

namespace ServiceOrder.Data
{
    /// <summary>
    /// Stores and provides access to orders in memory.
    /// </summary>
    /// <remarks>
    /// Changes are not persisted after the application stops.
    /// </remarks>
    public class OrderStore
    {
        private readonly List<Order> _orders;

        // Synchronizes access to the shared order collection.
        private readonly object _lock = new object();


        /// <summary>
        /// Initializes the store with the supplied order records.
        /// </summary>
        /// <param name="orders">The initial list of orders.</param>
        public OrderStore(List<Order> orders)
        {
            _orders = new List<Order>(orders);
        }

        /// <summary>
        /// Retrieves all orders currently stored in memory.
        /// </summary>
        /// <returns>
        /// A shallow copy of the stored order list.
        /// </returns>
        public List<Order> GetAll()
        {
            lock (_lock)
            {
                return new List<Order>(_orders);
            }
        }

        /// <summary>
        /// Retrieves an order by its unique identifier.
        /// </summary>
        /// <param name="id">The identifier of the order.</param>
        /// <returns>
        /// The matching order, or null if no order is found.
        /// </returns>
        public Order? GetById(string id)
        {
            lock (_lock)
            {
            return _orders.FirstOrDefault(order => order.OrderId == id);

            }
        }

        /// <summary>
        /// Attempts to add a validated order to the store.
        /// </summary>
        /// <param name="order">The validated order to add.</param>
        /// <returns>
        /// True if the order was added;
        /// false if its identifier already exists.
        /// </returns>
        public bool TryAdd(Order order)
        {
            lock (_lock)
            {
                // Check for an existing order with the same identifier.
                if (_orders.Any(existingOrder =>
                existingOrder.OrderId == order.OrderId))
                {
                    return false;
                }

                _orders.Add(order);

                return true;
            }
        }
    }
}
