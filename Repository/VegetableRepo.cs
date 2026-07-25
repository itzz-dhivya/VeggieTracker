using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using VeggieTracker.Interfaces;
using VeggieTracker.Models;

namespace VeggieTracker.Repository
{
    public class VegetableRepo : IVegetableRepo
    {
        string connectionString = ConfigurationManager
                    .ConnectionStrings["VeggieDB"]
                    .ConnectionString;

        public List<Vegetable> GetAllVegetables()
        {
            List<Vegetable> list = new List<Vegetable>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Vegetables";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Vegetable
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    });
                }
            }
            return list;
        }

        public Vegetable GetVegetableById(int id)
        {
            Vegetable veg = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Vegetables WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    veg = new Vegetable
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Category = reader["Category"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString()
                    };
                }
            }
            return veg;
        }

        public void AddVegetable(Vegetable veg)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Vegetables (Name, Category, ImageUrl) " +
                               "VALUES (@Name, @Category, @ImageUrl)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", veg.Name);
                cmd.Parameters.AddWithValue("@Category", veg.Category);
                cmd.Parameters.AddWithValue("@ImageUrl", veg.ImageUrl ?? "");
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}