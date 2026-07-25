using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VeggieTracker.Models
{
   
        public class PriceEntry
        {
            public int Id { get; set; }
            public int VegetableId { get; set; }
            public int MarketId { get; set; }
            public decimal Price { get; set; }
            public string Unit { get; set; }
            public DateTime EntryDate { get; set; }
            public int AddedBy { get; set; }

            // For display
            public string VegetableName { get; set; }
            public string MarketName { get; set; }
        }
    }
