using System.Collections.Generic;
using FILE.Manager.Interfaces;
using FILE.Models.BaseEntity;



namespace FILE.Manager.Interfaces
{
    public interface IFoodManager
    {
        IReadOnlyList<Food1> Menu { get; }
        Food1 GetFoodById(int id);
    }
}