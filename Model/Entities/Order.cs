using System.Collections.Generic;

namespace FILE.Models.BaseEntity
{
    public class Order1
    {
        public int UserId { get; }
        public string Food { get; }
        public string Order{ get; }
        public IReadOnlyList<Food1> Foods { get; }
        public decimal TotalAmount { get; }

        public Order1(int userId, string food, IEnumerable<Food1> items, decimal totalAmount, int id,string order)
        {
            UserId = userId;
            Food = food;
            Foods = new List<Food1>(items).AsReadOnly();
            TotalAmount = totalAmount;
            Order = order;
        }
    }
}
