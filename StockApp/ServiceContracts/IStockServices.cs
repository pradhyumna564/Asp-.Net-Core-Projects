using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IStockServices
    {
        public Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest);
        public Task<List<BuyOrderResponse>> GetBuyOrders();
        public Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest);
        public Task<List<SellOrderResponse>> GetSellOrders();
    }
}
