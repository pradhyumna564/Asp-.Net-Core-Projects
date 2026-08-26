namespace StockApp.ServiceContract
{
    public interface IFinnhubService
    {
        public Task<Dictionary<string, object>?> GetStockPriceQuote(string stockSymbol);
        Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol);
    }
}
