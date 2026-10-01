using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using Services.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class StockServices : IStockServices
    {
        public readonly StockMarketDbContext _db;

        public StockServices(StockMarketDbContext stockMarketDbContext)
        {
            _db = stockMarketDbContext;
        }

        public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if (buyOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(buyOrderRequest));
            }
            Buyorder buyorder = buyOrderRequest.ToBuyOrder();
            buyorder.BuyOrderID = new Guid();
            ValidationHelper.ModelValidation(buyorder);

            _db.BuyOrders.Add(buyorder);
            await _db.SaveChangesAsync();

            return buyorder.ToBuyOrderResponse();
        }

        public async Task<List<BuyOrderResponse>> GetBuyOrders()
        {
            List<Buyorder> buyOrder = await _db.BuyOrders.OrderByDescending(temp => temp.DateAndTimeOfOrder).ToListAsync();

            return buyOrder.Select(temp=>temp.ToBuyOrderResponse()).ToList();
        }

        public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(sellOrderRequest));
            }

            ValidationHelper.ModelValidation(sellOrderRequest);

            SellOrder sellorder = sellOrderRequest.ToSellOrder();
            sellorder.SellOrderID = new Guid();

            _db.SellOrders.Add(sellorder);
            await _db.SaveChangesAsync();

            return sellorder.ToSellOrderResponse();
        }

        public async Task<List<SellOrderResponse>> GetSellOrders()
        {
            return await _db.SellOrders.OrderByDescending(temp => temp.DateAndTimeOfOrder).Select(temp => temp.ToSellOrderResponse()).ToListAsync();
        }
    }
}
