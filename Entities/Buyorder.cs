using System.ComponentModel.DataAnnotations;

namespace Entities
{
    /// <summary>
    /// It's a entity model class with required data for service will be hidden from the client 
    /// </summary>
    public class Buyorder
    {
        public Guid BuyOrderID { get; set; }

        [Required]
        public string? StockSymbol { get; set; }
        [Required]
        public string? StockName { get; set; }
        public DateTime? DateAndTimeOfOrder { get; set; }
        [Range(1, 100000, ErrorMessage = "You can buy maximum of 100000 shares in single order. Minimum is 1.")]
        public uint Quantity { get; set; } = 0;

        [Range(1, 10000,ErrorMessage = "Price should be between range 1,10000")]
        public double Price { get; set; }
    }
}
