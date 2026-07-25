using System;
using System.Collections.Generic;
using System.Web.Mvc;
using VeggieTracker.Interfaces;
using VeggieTracker.Models;
using VeggieTracker.Repository;

namespace VeggieTracker.Controllers
{
    public class HomeController : Controller
    {
        IPriceRepo priceRepo = new PriceRepo();

        // GET - Today's Price List (Home Page)
        public ActionResult Index()
        {
            List<PriceEntry> prices = priceRepo.GetTodayPrices();
            return View(prices);
        }

        // GET - Filter by Market
        public ActionResult FilterByMarket(int marketId)
        {
            List<PriceEntry> prices = priceRepo.GetPriceByMarket(marketId);
            return View("Index", prices);
        }
    }
}