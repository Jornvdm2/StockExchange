using StockExchange.Business.ExternalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Business.Interfaces
{
    public interface IAlphaVantageClient
    {
        Task<ApiResponse> GetDailyStockDataAsync(string symbol);
        Task<ApiResponse> GetWeeklyStockDataAsync(string symbol);
        Task<ApiResponse> GetIntradayStockDataAsync(string symbol);
        Task<string> GetCompanyNameAsync(string symbol);
    }

}
