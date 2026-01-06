using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class PlaceOrderRequest
    {
        // _userid VARCHAR(20) , _productId VARCHAR(200) ,  _productName VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
        // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes TEXT, _orderid VARCHAR(200) , _phone_no_id VARCHAR(200),_orderType VARCHAR(2000)

        public string userid { get; set; }
        public string currency { get; set; }
        public string custMobile { get; set; }
        public string custName { get; set; }
        public string orderId { get; set; }
        public List<PlaceOrderItem> items { get; set; }


    }

    public class ClearCartRequest
    {
        public string userid { get; set; }
        public string orderId { get; set; }
    }

    public class RemoveItemFromCartRequest
    {
        public string userid { get; set; }
        public string orderId { get; set; }
        public string itemId { get; set; }
        public string sizeId { get; set; }
    }

    public class PlaceOrderRequest2
    {
        public string userid { get; set; }
        public string orderId { get; set; }


    }

    public class PlaceOrderItem
    {
        public string productId { get; set; }
        public string sizeId { get; set; }
        public string productName { get; set; }
        public string actualName { get; set; }
        public string sizeWords { get; set; }
        public string quantity { get; set; }
        public string itemPrice { get; set; }
        public string itemImage { get; set; }
        public string customization { get; set; }
        // public string customizedCake { get; set; }
        public string hasVarient { get; set; }


    }

    public class PlacePosOrderRequest
    {
        // _userid VARCHAR(20) , _productId VARCHAR(200) ,  _productName VARCHAR(200) ,  _quantity VARCHAR(200) ,  _itemPrice VARCHAR(200) ,
        // _currency VARCHAR(200) ,  _mobile VARCHAR(200) ,  _custName VARCHAR(200) ,  _apiRes TEXT, _orderid VARCHAR(200) , _phone_no_id VARCHAR(200),_orderType VARCHAR(2000)

        public string userid { get; set; }
        public string currency { get; set; }
        public string custMobile { get; set; }
        public string custName { get; set; }
        public string orderId { get; set; }
        public string orderStatus { get; set; }
        public string receivedAmount { get; set; }
        public string paymentReference { get; set; }
        public string paymentMode { get; set; }
        public string address { get; set; }
        public string tableNo { get; set; }
        public List<PlaceOrderItem> items { get; set; }

    }

    public class PrintKotRequest
    {
        public string orderId { get; set; }

    }

    public class GetPosOrderDetailsRequest
    {

        public string orderId { get; set; }


    }
}
