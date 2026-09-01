namespace StockApp.Models
{
    public class StockTrade
    {
        public string? companyName {  get; set; }
        public string? StockSymbol { get; set; }
        public string? StockName { get; set; }
        public double CurrentPrice { get; set; } = 0;
        public double HighestPrice { get; set; } = 0;
        public double LowestPrice { get; set; } = 0;
        public double OpeningPrice { get; set; } = 0;
        public uint Quantity { get; set; } = 0;
    }
}
