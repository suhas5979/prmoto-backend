using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Doordash
{

    public class CreateQuoteResponse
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


    public class AdjustmentDetails
    {
        public string addition_source { get; set; }
    }

    public class DasherLocation
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }

    public class DropoffAddressComponents
    {
        public string street_address { get; set; }
        public string sub_premise { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public int zip_code { get; set; }
        public string country { get; set; }
    }

    public class DropoffLocation
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }

    public class DropoffOptions
    {
        public string signature { get; set; }
        public string id_verification { get; set; }
        public string proof_of_delivery { get; set; }
        public string catering_setup { get; set; }
    }

    public class DropoffPinCodeVerificationMetadata
    {
        public string pin_code_type { get; set; }
        public string pin_code_value { get; set; }
    }

    public class DroppedItem
    {
        public string external_id { get; set; }
        public string type { get; set; }
        public string reason { get; set; }
    }

    public class FeeComponent
    {
        public string type { get; set; }
        public int amount { get; set; }
    }

    public class Item
    {
        public string name { get; set; }
        public string description { get; set; }
        public int quantity { get; set; }
        public string external_id { get; set; }
        public int external_instance_id { get; set; }
        public double volume { get; set; }
        public double weight { get; set; }
        public double length { get; set; }
        public double width { get; set; }
        public double height { get; set; }
        public int price { get; set; }
        public long barcode { get; set; }
        public ItemOptions item_options { get; set; }
        public AdjustmentDetails adjustment_details { get; set; }
    }

    public class ItemOptions
    {
        public List<string> substitute_item_ids { get; set; }
        public string weight_unit { get; set; }
        public string substitution_preference { get; set; }
    }

    public class OrderContains
    {
        public bool alcohol { get; set; }
        public bool pharmacy_items { get; set; }
        public bool age_restricted_pharmacy_items { get; set; }
        public bool tobacco { get; set; }
        public bool hemp { get; set; }
        public bool otc { get; set; }
    }

    public class PickupVerificationMetadata
    {
        public string verification_type { get; set; }
        public string verification_code { get; set; }
        public string verification_format { get; set; }
    }


    public class ShippingLabel
    {
        public string label_format { get; set; }
        public string label_size { get; set; }
        public string print_density { get; set; }
        public string label_string { get; set; }
    }

    public class ShoppingOptions
    {
        public string payment_method { get; set; }
        public string payment_barcode { get; set; }
        public List<string> payment_gift_cards { get; set; }
        public DateTime ready_for_pickup_by { get; set; }
        public string dropoff_contact_loyalty_number { get; set; }
    }

    public class TaxComponent
    {
        public string type { get; set; }
        public int amount { get; set; }
    }


}
