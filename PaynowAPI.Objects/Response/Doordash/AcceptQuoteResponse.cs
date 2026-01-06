using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Doordash
{

    public class AcceptQuoteResponse
    {
        public string external_delivery_id { get; set; }
        public string locale { get; set; }
        public string order_fulfillment_method { get; set; }
        public string origin_facility_id { get; set; }
        public string pickup_address { get; set; }
        public string pickup_business_name { get; set; }
        public string pickup_phone_number { get; set; }
        public string pickup_instructions { get; set; }
        public string pickup_reference_tag { get; set; }
        public string pickup_external_business_id { get; set; }
        public string pickup_external_store_id { get; set; }
        public PickupVerificationMetadata pickup_verification_metadata { get; set; }
        public string dropoff_address { get; set; }
        public string dropoff_business_name { get; set; }
        public DropoffLocation dropoff_location { get; set; }
        public string dropoff_phone_number { get; set; }
        public string dropoff_instructions { get; set; }
        public string dropoff_contact_given_name { get; set; }
        public string dropoff_contact_family_name { get; set; }
        public bool dropoff_contact_send_notifications { get; set; }
        public DropoffOptions dropoff_options { get; set; }
        public DropoffAddressComponents dropoff_address_components { get; set; }
        public DropoffPinCodeVerificationMetadata dropoff_pin_code_verification_metadata { get; set; }
        public int order_value { get; set; }
        public string currency { get; set; }
        public List<Item> items { get; set; }
        public ShoppingOptions shopping_options { get; set; }
        public string delivery_status { get; set; }
        public string cancellation_reason { get; set; }
        public DateTime updated_at { get; set; }
        public DateTime pickup_time_estimated { get; set; }
        public DateTime pickup_time_actual { get; set; }
        public DateTime dropoff_time_estimated { get; set; }
        public DateTime dropoff_time_actual { get; set; }
        public DateTime return_time_estimated { get; set; }
        public DateTime return_time_actual { get; set; }
        public string return_address { get; set; }
        public int fee { get; set; }
        public List<FeeComponent> fee_components { get; set; }
        public int tax { get; set; }
        public List<TaxComponent> tax_components { get; set; }
        public string support_reference { get; set; }
        public string tracking_url { get; set; }
        public string dropoff_verification_image_url { get; set; }
        public string pickup_verification_image_url { get; set; }
        public string dropoff_signature_image_url { get; set; }
        public ShippingLabel shipping_label { get; set; }
        public List<DroppedItem> dropped_items { get; set; }
        public bool contactless_dropoff { get; set; }
        public string action_if_undeliverable { get; set; }
        public int tip { get; set; }
        public OrderContains order_contains { get; set; }
        public List<string> dasher_allowed_vehicles { get; set; }
        public bool dropoff_requires_signature { get; set; }
        public string promotion_id { get; set; }
        public int dropoff_cash_on_delivery { get; set; }
        public string order_route_type { get; set; }
        public List<string> order_route_items { get; set; }
        public int dasher_id { get; set; }
        public string dasher_name { get; set; }
        public string dasher_dropoff_phone_number { get; set; }
        public string dasher_pickup_phone_number { get; set; }
        public DasherLocation dasher_location { get; set; }
        public string dasher_vehicle_make { get; set; }
        public string dasher_vehicle_model { get; set; }
        public string dasher_vehicle_year { get; set; }
    }


}
