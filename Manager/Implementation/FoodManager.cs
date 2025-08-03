using System.Collections.Generic;
using System.Linq;
using FILE.Models.BaseEntity;

namespace FILE.Models.Implementation
{
    public class FoodManager 
    {
        private readonly List<Food1> _menu = new List<Food1>();
        public IReadOnlyList<Food1> Menu => _menu.AsReadOnly();

        public FoodManager()
        {
            InitializeMenu();
        }

        private void InitializeMenu()
        {
            _menu.Add(new ("Pizza", 1099m, "Delicious cheese pizza", 1));
            _menu.Add(new ("Burger", 599m, "Juicy beef burger", 2));
            _menu.Add(new ("Pasta", 699m, "Italian pasta", 3));
            _menu.Add(new ("Salad", 799m, "Fresh garden salad", 4));
            _menu.Add(new ("Ice Cream", 899m, "Vanilla ice cream", 5));
        }

        public FoodManager GetFoodById(int id)
        {
            foreach (var food in _menu)
            {
                if (Food1.Id == id) 
                    return null;
            }
            return null;
        }
    }
}
