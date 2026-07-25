using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VeggieTracker.Models;

namespace VeggieTracker.Interfaces
{
    public interface IVegetableRepo
    {
        List<Vegetable> GetAllVegetables();
        Vegetable GetVegetableById(int id);
        void AddVegetable(Vegetable veg);
    }
}