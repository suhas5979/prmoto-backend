using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class GetOrganizationDetailsSPResponse
    {
        //  id  organization_name  gst               pan_no      created_on           county_code  payment_gateway  brand_image 
        [Key]
        public string id { get; set; }
        public string organization_name { get; set; }
        public string gst { get; set; }
        public string pan_no { get; set; }
        public string created_on { get; set; }
        public string county_code { get; set; }
        public string payment_gateway { get; set; }
        public string brand_image { get; set; }
    }
}
