using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetAllDueByMemberResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<AllDueByMemberItem> data { get; set; }
    }

    public class AllDueByMemberItem
    {
        [Key]
        public string member_id { get; set; }
        public string property_id { get; set; }
        public string due_amount { get; set; }
        public string last_date { get; set; }
        public string due_update { get; set; }
        public string member_code { get; set; }
        public string member_name { get; set; }
        public string member_phone { get; set; }
        public string member_flatno { get; set; }
        public string member_address { get; set; }
        public string property_name { get; set; }
        public string property_address { get; set; }
        public string registration_no { get; set; }
        public string contact_person { get; set; }
        public string contact_mobile { get; set; }
    }
}
