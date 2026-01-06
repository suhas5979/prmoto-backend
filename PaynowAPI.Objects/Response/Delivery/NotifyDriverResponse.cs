using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Delivery
{
    public class NotifyDriverResponse
    {
    }

    public class NotifyDriverPeckkyResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
        public string details { get; set; }
        public string request { get; set; }
    }

    public class GetDriverOrderDetailsDetails
    {
        public string task_id { get; set; }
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
        public string dropoff_contact_name { get; set; }
        public string dropoff_contact_number { get; set; }
        public string drop_address { get; set; }
        public string dropoff_lat { get; set; }
        public string dropoff_lng { get; set; }
        public string recipient_name { get; set; }
        public string critical { get; set; }
        public string rating { get; set; }
        public object rating_comment { get; set; }
        public string rating_anonymous { get; set; }
        public string delivery_verification_code { get; set; }
        public string delivery_verified { get; set; }
        public string delivery_date_only { get; set; }
        public string driver_name { get; set; }
        public string device_id { get; set; }
        public string driver_phone { get; set; }
        public string driver_email { get; set; }
        public string device_platform { get; set; }
        public string enabled_push { get; set; }
        public string driver_lat { get; set; }
        public string driver_lng { get; set; }
        public string driver_photo { get; set; }
        public string driver_vehicle { get; set; }
        public string merchant_id { get; set; }
        public string merchant_name { get; set; }
        public string merchant_address { get; set; }
        public string team_name { get; set; }
        public string total_w_tax { get; set; }
        public object delivery_charge { get; set; }
        public object payment_type { get; set; }
        public string order_status { get; set; }
        public object opt_contact_delivery { get; set; }
        public object delivery_instruction { get; set; }
        public object merchant_idNew { get; set; }
        public string delivery_time { get; set; }
        public string trans_type_raw { get; set; }
        public string merchant_lat { get; set; }
        public string merchant_lng { get; set; }
        public string customer_signature_url { get; set; }
        public GetDriverOrderDetailsMapIcons map_icons { get; set; }
        public string driver_enabled_notes { get; set; }
        public string driver_enabled_signature { get; set; }
        public string driver_enabled_addphoto { get; set; }
        public int task_photo { get; set; }
        public int history_notes { get; set; }
        public string enabled_resize_photo { get; set; }
        public string photo_resize_width { get; set; }
        public string photo_resize_height { get; set; }
    }

    public class GetDriverOrderDetailsMapIcons
    {
        public string driver { get; set; }
        public string customer { get; set; }
        public string merchant { get; set; }
    }

    public class GetDriverOrderDetailsResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
        public GetDriverOrderDetailsDetails details { get; set; }
        public string request { get; set; }
    }
}
