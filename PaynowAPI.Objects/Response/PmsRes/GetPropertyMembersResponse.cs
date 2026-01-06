using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{

    public class GetPropertyMembersResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyMember> data { get; set; }
    }
    public class PropertyMember
    {
        public string Id { get; set; }
        public string member_code { get; set; }
        public string member_name { get; set; }
        public string member_phone { get; set; }
        public string member_emailid { get; set; }
        public string member_flatno { get; set; }
        public string member_address { get; set; }
        public string member_city { get; set; }
        public string member_district { get; set; }
        public string member_state { get; set; }
        public string memebr_country { get; set; }
        public string member_relation { get; set; }
        public string connection_mode { get; set; }
        public string family_plan { get; set; }
        public string family_member_no { get; set; }
        public string active_status { get; set; }
        public string membership_start { get; set; }
        public string membership_end { get; set; }
        public string referal_code { get; set; }
        public string referal_type { get; set; }
        public string loyalty_code { get; set; }
        public string loyalty_status { get; set; }
        public string loyalty_points { get; set; }
        public string bank_accountno { get; set; }
        public string bank_ifsccode { get; set; }
        public string virtual_account { get; set; }
        public string virtual_ifsccode { get; set; }
        public string upi_id { get; set; }
        public string property_id { get; set; }
        public string property_name { get; set; }
        public string biller_id { get; set; }
        public string biller_category { get; set; }
        public string fund_type_id { get; set; }
        public string bumppy_b2c_id { get; set; }
        public string kyc_status { get; set; }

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
