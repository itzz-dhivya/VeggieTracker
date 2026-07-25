using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using VeggieTracker.Models;
using VeggieTracker.Repository;

namespace VeggieTracker.Controllers
{
    public class PriceController : Controller
    {
        // GET - Add Price Page
        public ActionResult Add()
        {
            try
            {
                VegetableRepo vegRepo = new VegetableRepo();
                List<Vegetable> vegetables = vegRepo.GetAllVegetables();
                List<Market> markets = GetMarkets();

                ViewBag.Vegetables = vegetables;
                ViewBag.Markets = markets;
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Vegetables = new List<Vegetable>();
                ViewBag.Markets = new List<Market>();
                return View();
            }
        }

        // POST - Save Price
        [HttpPost]
        public ActionResult Add(FormCollection form)
        {
            try
            {
                PriceEntry price = new PriceEntry();
                price.VegetableId = Convert.ToInt32(form["VegetableId"]);
                price.MarketId = Convert.ToInt32(form["MarketId"]);
                price.Price = Convert.ToDecimal(form["Price"]);
                price.Unit = form["Unit"] != null ?
                                    form["Unit"].ToString() : "Kg";

                if (Session["UserId"] != null)
                    price.AddedBy = Convert.ToInt32(Session["UserId"]);
                else
                    price.AddedBy = 1;

                PriceRepo priceRepo = new PriceRepo();
                priceRepo.AddPrice(price);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Vegetables = new VegetableRepo().GetAllVegetables();
                ViewBag.Markets = GetMarkets();
                return View();
            }
        }

        // Helper - Get Markets
        private List<Market> GetMarkets()
        {
            List<Market> markets = new List<Market>();

            string connectionString = ConfigurationManager
                        .ConnectionStrings["VeggieDB"]
                        .ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Markets", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    markets.Add(new Market
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        MarketName = reader["MarketName"].ToString()
                    });
                }
            }
            return markets;
        }
    }
}