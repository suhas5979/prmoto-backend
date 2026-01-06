using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Doordash
{
    public class DoordashDeliveryWebhook
    {
        public DateTime created_at { get; set; }
        public string event_name { get; set; }
        public string external_delivery_id { get; set; }
        public int dasher_id { get; set; }
        public string dasher_name { get; set; }
        public string dasher_phone_number { get; set; }
        public string dasher_dropoff_phone_number { get; set; }
        public string dasher_pickup_phone_number { get; set; }
        public DasherLocation dasher_location { get; set; }
        public string dasher_vehicle_make { get; set; }
        public string dasher_vehicle_model { get; set; }
        public string dasher_vehicle_year { get; set; }
        public string pickup_address { get; set; }
        public string pickup_phone_number { get; set; }
        public string pickup_instructions { get; set; }
        public string pickup_external_business_id { get; set; }
        public string pickup_external_store_id { get; set; }
        public string dropoff_address { get; set; }
        public string dropoff_phone_number { get; set; }
        public string dropoff_instructions { get; set; }
        public string dropoff_contact_given_name { get; set; }
        public string dropoff_contact_family_name { get; set; }
        public bool dropoff_contact_send_notifications { get; set; }
        public int order_value { get; set; }
        public string currency { get; set; }
        public DateTime pickup_time_estimated { get; set; }
        public DateTime pickup_time_actual { get; set; }
        public DateTime dropoff_time_estimated { get; set; }
        public DateTime dropoff_time_actual { get; set; }
        public int fee { get; set; }
        public int tip { get; set; }
        public string support_reference { get; set; }
        public string tracking_url { get; set; }
        public bool contactless { get; set; }
        public DateTime updated_at { get; set; }
        public string dropoff_verification_image_url { get; set; }
    }

    public class DasherLocation
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }
}
