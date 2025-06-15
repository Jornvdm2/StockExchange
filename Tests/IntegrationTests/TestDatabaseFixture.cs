using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockExchange.Tests.IntegrationTests
{
    public class TestDatabaseFixture
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public TestDatabaseFixture()
        {
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            _connectionString = _configuration.GetConnectionString("TestConnection");
        }

        public string ConnectionString => _connectionString;

        public IStockRepository GetStockRepository()
        {
            return new StockRepository(_connectionString);
        }

        public IUser_StockRepository GetUserStockRepository()
        {
            return new User_StockRepository(_connectionString);
        }

        public ITransactionService GetTransactionService()
        {
            return new TransactionService(new TransactionRepository(_connectionString), NullLogger<TransactionService>.Instance);
        }

        public IStockPriceService GetStockPriceService()
        {
            return new StockPriceService(
                new StockPriceRepository(_connectionString),
                new LocalAlphaVantageClient(),
                NullLogger<StockPriceService>.Instance
            );
        }
        public IStockPriceRepository GetStockPriceRepository()
        {
            return new StockPriceRepository(_connectionString);
        }
        public IUserRepository GetUserRepository() 
        {
            return new UserRepository(_connectionString);
        }
        public ITransactionRepository GetTransactionRepository()
        {
            return new TransactionRepository(_connectionString);
        }
    }
}
