using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetAllPropertyAccountLedgerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyAccountLedger> data { get; set; }
    }
    public class PropertyAccountLedger
    {
        [Key]
        public string tId { get; set; }
        public string property_name { get; set; }
        public string property_id { get; set; }
        public string fk_member_id { get; set; }
        public string typeid { get; set; }
        public string fees { get; set; }
        public string commission { get; set; }
        public string opening_bal { get; set; }
        public string trans_amount { get; set; }
        public string closing_bal { get; set; }
        public string account_typeid { get; set; }
        public string modeId { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string Category_id { get; set; }
        public string parent_category_id { get; set; }
        public string parent_category_type { get; set; }
        public string refrence { get; set; }
        public string pay_user_comment { get; set; }
        public string pay_mode { get; set; }
        public string member_id { get; set; }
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
        public string biller_id { get; set; }
        public string biller_category { get; set; }
        public string fund_type_id { get; set; }
        public string bumppy_b2c_id { get; set; }
        public string kyc_status { get; set; }
    }
}