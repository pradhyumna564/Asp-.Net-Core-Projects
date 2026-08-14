using Microsoft.AspNetCore.Mvc;
using StockApp.Model;
using StockApp.Services;

namespace StockApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinnhubServices _finnhubService;
        public HomeController(FinnhubServices finnhubService)
        {
            _finnhubService = finnhubService;
        }

        [Route("/")]
        public async Task<IActionResult> Index()
        {
            Dictionary<string, object>? stockData = await _finnhubService.GetStockDataAsync("AAPL");

            Stock stock = new Stock
            {
                stockSymbol = "AAPL",
                CurrentPrice = Convert.ToDouble(stockData["c"].ToString()),
                HighestPrice = Convert.ToDouble(stockData["h"].ToString()),
                LowestPrice = Convert.ToDouble(stockData["l"].ToString()),
                OpenPrice = Convert.ToDouble(stockData["o"].ToString())
            };
            return View(stock);
        }
    }
}
