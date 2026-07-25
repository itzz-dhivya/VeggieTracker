using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using VeggieTracker.Interfaces;
using VeggieTracker.Models;

namespace VeggieTracker.Repository
{
    public class PriceRepo : IPriceRepo
    {
        string connectionString = ConfigurationManager
                    .ConnectionStrings["VeggieDB"]
                    .ConnectionString;

        public List<PriceEntry> GetTodayPrices()
        {
            List<PriceEntry> list = new List<PriceEntry>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT pe.Id, pe.Price, pe.Unit, pe.EntryDate,
                                v.Name AS VegetableName,
                                m.MarketName
                                FROM PriceEntries pe
                                INNER JOIN Vegetables v ON pe.VegetableId = v.Id
                                INNER JOIN Markets m ON pe.MarketId = m.Id
                                WHERE CAST(pe.EntryDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new PriceEntry
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Unit = reader["Unit"].ToString(),
                        EntryDate = Convert.ToDateTime(reader["EntryDate"]),
                        VegetableName = reader["VegetableName"].ToString(),
                        MarketName = reader["MarketName"].ToString()
                    });
                }
            }
            return list;
        }

        public List<PriceEntry> GetPriceByMarket(int marketId)
        {
            List<PriceEntry> list = new List<PriceEntry>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT pe.Id, pe.Price, pe.Unit, pe.EntryDate,
                                v.Name AS VegetableName,
                                m.MarketName
                                FROM PriceEntries pe
                                INNER JOIN Vegetables v ON pe.VegetableId = v.Id
                                INNER JOIN Markets m ON pe.MarketId = m.Id
                                WHERE pe.MarketId = @MarketId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MarketId", marketId);
                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new PriceEntry
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Unit = reader["Unit"].ToString(),
                        EntryDate = Convert.ToDateTime(reader["EntryDate"]),
                        VegetableName = reader["VegetableName"].ToString(),
                        MarketName = reader["MarketName"].ToString()
                    });
                }
            }
            return list;
        }

        public void AddPrice(PriceEntry price)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO PriceEntries
                                (VegetableId, MarketId, Price, Unit, EntryDate, AddedBy)
                                VALUES
                                (@VegetableId, @MarketId, @Price, @Unit, @EntryDate, @AddedBy)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@VegetableId", price.VegetableId);
                cmd.Parameters.AddWithValue("@MarketId", price.MarketId);
                cmd.Parameters.AddWithValue("@Price", price.Price);
                cmd.Parameters.AddWithValue("@Unit", price.Unit);
                cmd.Parameters.AddWithValue("@EntryDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@AddedBy", price.AddedBy);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}