using FILE.Models.BaseEntity;


namespace FILE.Models.BaseEntity
{    public class Food1 : BaseEntity
    {
        public string Name { get; }
        public string Food;
        public decimal Price { get; }
        public string Description { get; }

        public Food1(string name, decimal price, string description, int id, string food)
        {
            Name = name;
            Price = price;
            Description = description;
            Food = food;
        }
    }
}