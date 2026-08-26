namespace StockApp.ServiceContract
{
    public interface IFinnhubService
    {
        public Task<Dictionary<string, object>?> GetStockDataAsync(string stockSymbol);
        Task<Dictionary<string, object>?> GetCompanyProfile(string stockSymbol);
    }
}
