using FILE.Models.BaseEntity;

namespace FILE.Models.Implementation
{
    public class OrderManager 
    {
        private readonly List<Order1> _orders = new List<Order1>();

        public void PlaceOrder(int customerId, IEnumerable<Food1> items, decimal totalAmount)
        {
            var order = new order(customerId, items, DateTime.Now, totalAmount, _orders.Count + 1);
            _orders.Add(order);
        }

        public IReadOnlyList<Order1> GetOrdersByCustomer(int customerId)
        {
            var result = new List<Order1>();
            foreach (var order in _orders)
            {
                if (order.CustomerId == customerId)
                {
                    result.Add(order);
                }
            }
            return result.AsReadOnly();
        }

        public IReadOnlyList<Order1> GetAllOrders()
        {
            return _orders.AsReadOnly();
        }
    }
}