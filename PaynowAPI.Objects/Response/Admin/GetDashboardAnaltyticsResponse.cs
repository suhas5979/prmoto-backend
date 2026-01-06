using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetDashboardAnaltyticsResponse
    {
        //   received_orders_count  dispatched_orders_count  completed_orders_count  user_count
        [Key]
        public string id { get; set; }
        public string success_amount { get; set; }
        public string failed_amount { get; set; }
        public string pending_amount { get; set; }
        public string rejected_amount { get; set; }
        public string refunded_amount { get; set; }
        public string success_count { get; set; }
        public string failed_count { get; set; }
        public string pending_count { get; set; }
        public string rejected_count { get; set; }
        public string refunded_count { get; set; }
        public string received_orders_amount { get; set; }
        public string dispatched_orders_amount { get; set; }
        public string completed_orders_amount { get; set; }
        public string received_orders_count { get; set; }
        public string dispatched_orders_count { get; set; }
        public string completed_orders_count { get; set; }
        public string user_count { get; set; }

    }

    public class GetDashboardAnaltyticsSPResponse
    {
        //   received_orders_count  dispatched_orders_count  completed_orders_count  user_count
        [Key]
        public string id { get; set; }
        public string success_amount { get; set; }
        public string failed_amount { get; set; }
        public string pending_amount { get; set; }
        public string rejected_amount { get; set; }
        public string refunded_amount { get; set; }
        public string success_count { get; set; }
        public string failed_count { get; set; }
        public string pending_count { get; set; }
        public string rejected_count { get; set; }
        public string refunded_count { get; set; }
        public string received_orders_amount { get; set; }
        public string dispatched_orders_amount { get; set; }
        public string completed_orders_amount { get; set; }
        public string received_orders_count { get; set; }
        public string dispatched_orders_count { get; set; }
        public string completed_orders_count { get; set; }
        public string user_count { get; set; }

    }
}
