
using StockExchange.Business.Domain;
using System.Collections.Generic;

namespace StockExchange.Presentation.Models
{
    public class SearchViewModel
    {
        public List<Stock> SearchResults { get; set; }
        public HashSet<int> WatchedStockIds { get; set; }
    }
}
