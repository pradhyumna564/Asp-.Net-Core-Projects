using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Entities;
using ServiceContracts;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class receives the request to buy the stock with the required data
    /// </summary>
    public class BuyOrderRequest
    {
        [Required(ErrorMessage = "StockSymbol should not be null")]
        public string? StockSymbol { get; set; }
        [Required(ErrorMessage = "StockName should not be null")]
        public string? StockName { get; set; }
        public DateTime? DateAndTimeOfOrder { get; set; }

        [Range(1, 100000, ErrorMessage = "You can buy maximum of 100000 shares in single order. Minimum is 1.")]
        public uint Quantity { get; set; } = 0;

        [Range(1, 10000, ErrorMessage = "Price should be greater than 0 and less than 10000")]
        public double Price { get; set; }

        public Buyorder ToBuyOrder()
        {
            return new Buyorder()
            {
                StockSymbol = StockSymbol,
                StockName = StockName,
                Price = Price,
                DateAndTimeOfOrder = DateAndTimeOfOrder,
                Quantity = Quantity
            };
        }
    }
}
