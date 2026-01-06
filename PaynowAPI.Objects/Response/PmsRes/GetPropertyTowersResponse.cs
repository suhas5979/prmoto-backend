using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetPropertyTowersResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyTower> data { get; set; }
    }
    public class PropertyTower
    {
        public string Id { get; set; }
        public string property_name { get; set; }
        public string parent_category_type { get; set; }
        public string parent_category_id { get; set; }
        public string parent_category_name { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string pincode { get; set; }
        public string property_type { get; set; }
        public string Biller_id { get; set; }
        public string registration_no { get; set; }
        public string gst_no { get; set; }
        public string register_date { get; set; }
        public string contact_person { get; set; }
        public string contact_mobile { get; set; }
        public string contact_otherinfo { get; set; }
        public string property_image { get; set; }

        // total_towers  total_members  total_due  total_collection  total_member_paid  total_amount_paid  total_expense  total_bills
        public string total_towers { get; set; }
        public string total_members { get; set; }
        public string total_due { get; set; }
        public string total_collection { get; set; }
        public string total_member_paid { get; set; }
        public string total_amount_paid { get; set; }
        public string total_expense { get; set; }
        public string total_bills { get; set; }


    }
}