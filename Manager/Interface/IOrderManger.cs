using System.Collections.Generic;
using FILE.Models.BaseEntity;
namespace FILE.Manager.Interfaces
{
    public interface IOrderManager
    {
        void PlaceOrder(int customerId, IEnumerable<Food1> items, decimal totalAmount);
        IReadOnlyList<Order1> GetOrdersByCustomer(int customerId);
        IReadOnlyList<Order1> GetAllOrders();
    }
}