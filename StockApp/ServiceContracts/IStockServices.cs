using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IStockServices
    {
        public BuyOrderResponse CreateBuyOrder(BuyOrderRequest? buyOrderRequest);
        public List<BuyOrderResponse> GetBuyOrders();
        public SellOrderResponse CreateSellOrder(SellOrderRequest? sellOrderRequest);
        public List<SellOrderResponse> GetSellOrders();
    }
}
