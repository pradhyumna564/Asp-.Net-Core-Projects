namespace StockApp.Model
{
    public class Stock
    {
        public string? stockSymbol { get; set; }
        public double CurrentPrice { get; set; }
        public double HighestPrice { get; set; }
        public double LowestPrice { get; set; }
        public double OpenPrice { get; set; }
    }
}
