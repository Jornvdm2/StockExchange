using Microsoft.Extensions.Logging;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;

namespace StockExchange.Business.Services
{
    public class StockService
    {
        private readonly IAlphaVantageClient _alphaVantageClient;
        private readonly IStockRepository _stockRepository;
        private readonly IStockPriceService _stockPriceService;
        private readonly ILogger<StockService> _logger;

        public StockService(
            IAlphaVantageClient alphaVantageClient,
            IStockRepository stockRepository,
            IStockPriceService stockPriceService,
            ILogger<StockService> logger)
        {
            _alphaVantageClient = alphaVantageClient;
            _stockRepository = stockRepository;
            _stockPriceService = stockPriceService;
            _logger = logger;
        }

        public async Task SaveStockDataAsync(string symbol)
        {
            try
            {
                var stock = await _stockRepository.GetStockByTickerAsync(symbol);
                if (stock == null)
                {
                    var companyName = await _alphaVantageClient.GetCompanyNameAsync(symbol);
                    if (string.IsNullOrWhiteSpace(companyName))
                    {
                        _logger.LogWarning("Could not retrieve company name for symbol {Symbol}", symbol);
                        throw new InvalidOperationException($"No company data found for symbol {symbol}.");
                    }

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving stock data for symbol {Symbol}", symbol);
                throw new InvalidOperationException("Failed to fetch and save stock data.", ex);
            }
        }

        public async Task<List<Stock>> SearchStocksAsync(string query)
        {
            try
            {
                return await _stockRepository.SearchStocksAsync(query);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching stocks with query: {Query}", query);
                throw new InvalidOperationException("Failed to search for stocks.", ex);
            }
        }

        public async Task<Stock> GetStockByTickerAsync(string ticker)
        {
            try
            {
                return await _stockRepository.GetStockByTickerAsync(ticker);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock with ticker: {Ticker}", ticker);
                throw new InvalidOperationException("Failed to retrieve stock information.", ex);
            }
        }

        public async Task<List<Stock>> GetAllStocksAsync()
        {
            try
            {
                return await _stockRepository.GetAllStocksAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all stocks");
                throw new InvalidOperationException("Failed to load stock list.", ex);
            }
        }

        public async Task DeleteStockAsync(int stockId)
        {
            try
            {
                await _stockPriceService.DeleteStockPricesAsync(stockId);
                await _stockRepository.DeleteStockAsync(stockId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock with ID {StockId}", stockId);
                throw new InvalidOperationException("Failed to delete stock.", ex);
            }
        }
    }
}


