using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VeggieTracker.Models
{
   
        public class Market
        {
            public int Id { get; set; }
            public string MarketName { get; set; }
            public string Location { get; set; }
            public string City { get; set; }
        }
    }
