using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetOrderSummaryDataSPResponse
    {
        // id  daily_order_id  orderType      currency  order_date
        // update   customer_mobile  customer_name      orderid  totalOrderPrice  payment_status  charges  gst
        [Key]
        public string id { get; set; }
        public string daily_order_id { get; set; }
        public string orderType { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string orderid { get; set; }
        public string totalOrderPrice { get; set; }
        public string payment_status { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public string delivery_fee { get; set; }
        public string payment_mode { get; set; }
    }


    public class GetOrderSummaryDataV1SPResponse
    {
        // id  daily_order_id  orderType      currency  order_date
        // update   customer_mobile  customer_name      orderid  totalOrderPrice  payment_status  charges  gst
        [Key]
        public string id { get; set; }
        public string daily_order_id { get; set; }
        public string orderType { get; set; }
        public string currency { get; set; }
        // public string order_date { get; set; }
        // public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string orderid { get; set; }
        public string totalOrderPrice { get; set; }
        public string payment_status { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        // public string fromDate { get; set; }
        // public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public string delivery_fee { get; set; }
        public string payment_mode { get; set; }
        public string platform { get; set; }
    }

    public class GetOrderSummaryDataResponse
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }       
        public object Response { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public GetOrderSummaryDataResponse2 Data2 { get; set; }
    }

    public class GetOrderSummaryDataResponseV2
    {
        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public object Response { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public GetOrderSummaryDataResponseV1 Data2 { get; set; }
    }

    public class GetOrderSummaryDataResponse2
    {
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public string totalCashCollectedAmount { get; set; }
        public string totalUPICollectedAmount { get; set; }
        public string totalCardCollectedAmount { get; set; }
        public string totalDeliveryCharges { get; set; }
        public string totalPlatformCharges { get; set; }
        public string totalMessageCharges { get; set; }
    }

    public class GetOrderSummaryDataResponseV1
    {
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string totalSummaryAmount { get; set; }
        public string totalCashCollectedAmount { get; set; }
        public string totalUPICollectedAmount { get; set; }
        public string totalPaytmCollectedAmount { get; set; }
        public string totalGooglePayCollectedAmount { get; set; }
        public string totalPhonePeCollectedAmount { get; set; }
        public string totalCardCollectedAmount { get; set; }
        public string totalDeliveryCharges { get; set; }
        public string totalPlatformCharges { get; set; }
        public string totalMessageCharges { get; set; }
        public long homeDeliveries { get; set; }
        public long takeways { get; set; }
        public long dinnings { get; set; }
        public long carOrders { get; set; }
    }
}
