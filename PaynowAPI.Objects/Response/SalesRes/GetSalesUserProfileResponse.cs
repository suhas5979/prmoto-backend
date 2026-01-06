using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalesRes
{
    public class GetSalesUserProfileResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetSalesUserProfileItem data { get; set; }
    }
    public class GetSalesUserProfileItem
    {
            [Key]
            public string pan_card { get; set; }
            public string aadhaar_card { get; set; }
            public string name { get; set; }
            public string mobile { get; set; }
            public string code { get; set; }
            public string designation { get; set; }
            public string department { get; set; }
            public string region { get; set; }
            public string email { get; set; }
            public string reporting_manager { get; set; }
            public string home_address { get; set; }
            public string office_address { get; set; }
            public string dob { get; set; }
            public string maritial_status { get; set; }
            public string gender { get; set; }
            public string blood_group { get; set; }
            public string vaccination_status { get; set; }
            public string emergency_name { get; set; }
            public string emergency_mobile { get; set; }
            public string emergency_region { get; set; }
            public string profile_image { get; set; }
    }
}
