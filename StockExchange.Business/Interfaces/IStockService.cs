using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IStockService
    {
        Task SaveStockDataAsync(string symbol);
    }
}
