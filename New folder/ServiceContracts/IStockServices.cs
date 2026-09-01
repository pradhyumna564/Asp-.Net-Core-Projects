using ServiceContracts.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IStockServices
    {
        public BuyOrderReponse CreateBuyOrder(BuyOrderRequest? buyOrderRequest);
        public List<BuyOrderReponse> GetBuyOrders();
        public SellOrderResponse CreateSellOrder(SellOrderRequest? sellOrderRequest);
        public List<SellOrderResponse> GetSellOrders();
    }
}
