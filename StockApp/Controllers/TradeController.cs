using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StockApp.Models;
using StockApp.ServiceContract;

namespace StockApp.Controllers
{
    public class TradeController : Controller
    {
        private readonly TradingOptions _tradingOptions;
        private readonly IFinnhubService _finnhubService;
        private readonly IConfiguration _configuration;
        public TradeController(IOptions<TradingOptions> tradingOptions,IFinnhubService finnhubService, IConfiguration configuration)
        {
            _finnhubService = finnhubService;
            _configuration = configuration;
            _tradingOptions = tradingOptions.Value;
        }

        [Route("/")]
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(_tradingOptions.DeafultStockSymbol))
            {
                _tradingOptions.DeafultStockSymbol = "MSFT";
            }
            Dictionary<string, object>? GetCompanyProfile = await _finnhubService.GetStockDataAsync(_tradingOptions.DeafultStockSymbol);

            StockTrade stockTrade = new StockTrade
            {
                //stockSymbol = "AAPL",
                //CurrentPrice = Convert.ToDouble(stockData["c"].ToString()),
                //HighestPrice = Convert.ToDouble(stockData["h"].ToString()),
                //LowestPrice = Convert.ToDouble(stockData["l"].ToString()),
                //OpenPrice = Convert.ToDouble(stockData["o"].ToString())
            };
            return View(stockTrade);
        }
    }
}
