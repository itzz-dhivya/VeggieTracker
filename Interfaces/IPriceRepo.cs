using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VeggieTracker.Models;

namespace VeggieTracker.Interfaces
{
    public interface IPriceRepo
    {
        List<PriceEntry> GetTodayPrices();
        List<PriceEntry> GetPriceByMarket(int marketId);
        void AddPrice(PriceEntry price);
    }
}