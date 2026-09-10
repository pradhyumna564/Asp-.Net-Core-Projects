using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class StockServices : IStockServices
    {
        public List<Buyorder> _buyOrder;
        public List<SellOrder> _sellOrder;

        public StockServices()
        {
            _buyOrder = new List<Buyorder>();
            _sellOrder = new List<SellOrder>();
        }

        public BuyOrderResponse CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if (buyOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(buyOrderRequest));
            }
            Buyorder buyorder = buyOrderRequest.ToBuyOrder();
            buyorder.BuyOrderID = new Guid();
            ValidationHelper.ModelValidation(buyorder);

            _buyOrder.Add(buyorder);

            return buyorder.ToBuyOrderResponse();
        }

        public List<BuyOrderResponse> GetBuyOrders()
        {
            return _buyOrder.OrderByDescending(temp => temp.DateAndTimeOfOrder).Select(temp => temp.ToBuyOrderResponse()).ToList();
        }

        public SellOrderResponse CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null)
            {
                throw new ArgumentNullException(nameof(sellOrderRequest));
            }

            ValidationHelper.ModelValidation(sellOrderRequest);

            SellOrder sellorder = sellOrderRequest.ToSellOrder();
            sellorder.SellOrderID = new Guid();
            _sellOrder.Add(sellorder);

            return sellorder.ToSellOrderResponse();
        }

        public List<SellOrderResponse> GetSellOrders()
        {
            return _sellOrder.OrderByDescending(temp => temp.DateAndTimeOfOrder).Select(temp => temp.ToSellOrderResponse()).ToList();
        }
    }
}
