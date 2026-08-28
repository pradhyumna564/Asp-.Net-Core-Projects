using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTO
{
    public class SellOrderRequest
    {
        [Required(ErrorMessage = "StockName should be ")]
        public string? StockName { get; set; }

        [Required(ErrorMessage = "")]
        public string? StockSymbol { get; set; }
        public DateTime DateAndTimeOfOrder {  get; set; }

        [Range(1, 100000, ErrorMessage = "You can buy maximum of 100000 shares in single order. Minimum is 1.")]
        public uint Quantity { get; set; } = 0;

        [Range(1, 10000, ErrorMessage = "Price should be greater than 0 and less than 10000")]
        public double Price { get; set; }

        public SellOrder ToSellOrder()
        {
            return new SellOrder()
            {
                StockName = StockName,
                StockSymbol = StockSymbol,
                DateAndTimeOfOrder = DateAndTimeOfOrder,
                Quantity = Quantity,
                Price = Price
            };

        }
    }
}
