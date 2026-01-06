using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.DMT
{
    public class GetPaynnowBasicAuthSPResponse
    {
        // basic_auth  agent_code  dob         state        address                 state        city    dist    pincode 
        public string basic_auth { get; set; }
        [Key]
        public string agent_code { get; set; }
        public string dob { get; set; }
        public string state { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string dist { get; set; }
        public string pincode { get; set; }

    }
}
