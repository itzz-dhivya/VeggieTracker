using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeggieTracker.Interfaces;
using VeggieTracker.Models;
using VeggieTracker.Repository;

namespace VeggieTracker.Controllers
{
    // Controllers/VegetableController.cs
    public class VegetableController : Controller
    {
        IVegetableRepo vegRepo = new VegetableRepo();

        // GET - All Vegetables List
        public ActionResult Index()
        {
            List<Vegetable> vegs = vegRepo.GetAllVegetables();
            return View(vegs);
        }

        // GET - Add Vegetable Page
        public ActionResult Add()
        {
            return View();
        }

        // POST - Save Vegetable
        [HttpPost]
        public ActionResult Add(Vegetable veg)
        {
            if (ModelState.IsValid)
            {
                vegRepo.AddVegetable(veg);
                return RedirectToAction("Index");
            }
            return View(veg);
        }
    }
}