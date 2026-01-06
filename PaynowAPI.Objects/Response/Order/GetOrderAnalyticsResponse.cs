using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetOrderAnalyticsResponse
    {
        public GetOrderAnalyticsSP1Response data1 { get; set; }
        public List<GetOrderAnalyticsSP2Response> data2 { get; set; }
    }

    public class GetOrderAnalyticsSP1Response
    {
        [Key]
        public string received_orders_amount { get; set; }
        public string dispatched_orders_amount { get; set; }
        public string completed_orders_amount { get; set; }
        public string received_orders_count { get; set; }
        public string dispatched_orders_count { get; set; }
        public string completed_orders_count { get; set; }
    }

    public class GetOrderAnalyticsSP2Response
    {
        //     id  item            item_count 
        [Key]
        public string id { get; set; }
        public string item { get; set; }
        public string item_count { get; set; }
    }

    public class GetOrderAnalyticsSP3Response
    {
        //      id  userid  status    orderAmount  payment_status  payment_mode  delivery_partner_status 
        [Key]
        public string id { get; set; }
        public string userid { get; set; }
        public string status { get; set; }
        public string orderAmount { get; set; }
        public string payment_status { get; set; }
        public string payment_mode { get; set; }
        public string delivery_partner_status { get; set; }
        public string order_type { get; set; }
        
    }

    public class GetOrderAnalyticsResponse2
    {
        //      accepted = 0, cart = 0, completed = 0, delivered = 0, Paid = 0, ready_for_takeway = 0, received = 0, rejected = 0,totalOrders = 0;
        [Key]
        public string acceptedOrders { get; set; }
        public string initiatedOrders { get; set; }
        public string completedOrders { get; set; }
        public string deliveredOrders { get; set; }
        public string paidOrders { get; set; }
        public string readyForTakewayOrders { get; set; }
        public string receivedOrders { get; set; }
        public string rejectedOrders { get; set; }
        public string totalOrders { get; set; }
        public string acceptedOrdersAmount { get; set; }
        public string initiatedOrdersAmount { get; set; }
        public string completedOrdersAmount { get; set; }
        public string deliveredOrdersAmount { get; set; }
        public string paidOrdersAmount { get; set; }
        public string readyForTakewayOrdersAmount { get; set; }
        public string receivedOrdersAmount { get; set; }
        public string rejectedOrdersAmount { get; set; }
        public string totalOrdersAmount { get; set; }
    }
}
