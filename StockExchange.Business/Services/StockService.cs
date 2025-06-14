using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace StockExchange.Business.Services
{
    public class StockService
    {
        private readonly IAlphaVantageClient _alphaVantageClient;
        private readonly IStockRepository _stockRepository;
        private readonly IStockPriceService _stockPriceService;

        public StockService(
            IAlphaVantageClient alphaVantageClient,
            IStockRepository stockRepository,
            IStockPriceService stockPriceService)
        {
            _alphaVantageClient = alphaVantageClient;
            _stockRepository = stockRepository;
            _stockPriceService = stockPriceService;
        }

        public async Task SaveStockDataAsync(string symbol)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            if (stock == null)
            {
                var companyName = await _alphaVantageClient.GetCompanyNameAsync(symbol);
                stock = new Stock
                {
                    Ticker = symbol,
                    Name = companyName
                };
                await _stockRepository.AddStockAsync(stock);
            }

            await _stockPriceService.SaveTimeSeriesAsync(symbol, stock.Id, "daily");
            await _stockPriceService.SaveTimeSeriesAsync(symbol, stock.Id, "weekly");
            await _stockPriceService.SaveTimeSeriesAsync(symbol, stock.Id, "5min");
        }


        public async Task<List<Stock>> SearchStocksAsync(string query)
        {
            var stocks = await _stockRepository.SearchStocksAsync(query); 
            return stocks;
        }

        public async Task<Stock> GetStockByTickerAsync(string ticker)
        {
            var stock = await _stockRepository.GetStockByTickerAsync(ticker); 
            return stock; 
        }

        public async Task<List<Stock>> GetAllStocksAsync()
        {
            return await _stockRepository.GetAllStocksAsync();
        }

        public async Task DeleteStockAsync(int stockId)
        {
            await _stockPriceService.DeleteStockPricesAsync(stockId);
            await _stockRepository.DeleteStockAsync(stockId);
        }
    }
}


