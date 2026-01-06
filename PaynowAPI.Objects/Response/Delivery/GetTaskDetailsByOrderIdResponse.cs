using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Delivery
{
    public class GetTaskDetailsByOrderIdResponse
    {
        [Key]
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public GetTaskDetailsByOrderIdTaskDetailsResponse data { get; set; }
       
    }

    public class GetTaskDetailsByOrderIdTaskDetailsResponse
    {
        [Key]
        public string pk_task_id { get; set; }
        public string order_id { get; set; }
        public string user_type { get; set; }
        public string user_id { get; set; }
        public string task_description { get; set; }
        public string trans_type { get; set; }
        public string contact_number { get; set; }
        public string email_address { get; set; }
        public string customer_name { get; set; }
        public string delivery_date { get; set; }
        public string delivery_address { get; set; }
        public string team_id { get; set; }
        public string driver_id { get; set; }
        public string task_lat { get; set; }
        public string task_lng { get; set; }
        public string customer_signature { get; set; }
        public string status { get; set; }
        public string date_created { get; set; }
        public string date_modified { get; set; }
        public string ip_address { get; set; }
        public string auto_assign_type { get; set; }
        public string assign_started { get; set; }
        public string assignment_status { get; set; }
        public string dropoff_merchant { get; set; }
        public string dropoff_merchant_name { get; set; }
        public string dropoff_contact_name { get; set; }
        public string dropoff_contact_number { get; set; }
        public string drop_address { get; set; }
        public string dropoff_latitude { get; set; }
        public string dropoff_longitude { get; set; }
        public string recipient_name { get; set; }
        public string critical { get; set; }
        public string rating { get; set; }
        public string rating_comment { get; set; }
        public string rating_anonymous { get; set; }
        public string delivery_verification_code { get; set; }
        public string delivery_verified { get; set; }
        public string total_w_tax { get; set; }
        public string merchant_order_id { get; set; }
        public string merchant_order_status { get; set; }
        public string pickup_latitude { get; set; }
        public string pickup_longitude { get; set; }
        public string pickup_address { get; set; }
        public string taskDistance { get; set; }
        public string taskEstimatedTime { get; set; }
        public string device_id { get; set; }
        public string driver_name { get; set; }
        public string driver_mobile { get; set; }
    }

    public class ChangeTaskStatusPackyyAPIData
    {
        public string id { get; set; }
        public string message { get; set; }
        public string extra { get; set; }
    }

    public class ChangeTaskStatusPackyyAPIResponse
    {
        public string responseCode { get; set; }
        public string responseMessage { get; set; }
        public ChangeTaskStatusPackyyAPIData data { get; set; }
    }

}
