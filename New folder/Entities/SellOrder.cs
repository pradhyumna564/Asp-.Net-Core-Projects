using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public class SellOrder
    {
        public Guid SellOrderID { get; set; }

        [Required(ErrorMessage = "StockName should be ")]
        public string? StockName { get; set; }

        [Required(ErrorMessage = "")]
        public string? StockSymbol { get; set; }
        public DateTime DateAndTimeOfOrder { get;set;  } 

        [Range(1, 100000, ErrorMessage = "You can buy maximum of 100000 shares in single order. Minimum is 1.")]
        public uint Quantity { get; set; } = 0;

        [Range(1, 10000, ErrorMessage = "Price should be between range 1,10000")]
        public double Price { get; set; }

    }
}
