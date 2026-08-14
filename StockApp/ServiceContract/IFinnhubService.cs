namespace StockApp.ServiceContract
{
    public interface IFinnhubService
    {
        public Task<Dictionary<string, object>?> GetStockDataAsync(string stockSymbol);
    }
}
