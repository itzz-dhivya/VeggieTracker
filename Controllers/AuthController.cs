using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeggieTracker.Models;

namespace VeggieTracker.Controllers
{
   
        // Controllers/AuthController.cs
        public class AuthController : Controller
        {
            string connectionString = ConfigurationManager
                        .ConnectionStrings["VeggieDB"]
                        .ConnectionString;

            // GET - Login Page
            public ActionResult Login()
            {
                return View();
            }

            // POST - Login Submit
            [HttpPost]
            public ActionResult Login(User user)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Users WHERE Email=@Email " +
                                   "AND Password=@Password";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        // Save in Session
                        Session["UserId"] = reader["Id"].ToString();
                        Session["UserName"] = reader["Name"].ToString();
                        Session["UserRole"] = reader["Role"].ToString();

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ViewBag.Error = "Invalid Email or Password!";
                        return View();
                    }
                }
            }

            // Logout
            public ActionResult Logout()
            {
                Session.Clear();
                return RedirectToAction("Login");
            }
        }
    }
