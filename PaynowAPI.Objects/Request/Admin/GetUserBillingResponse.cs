using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class GetUserBillingResponse
    {
        public string id { get; set; }
        public string user_name { get; set; }
        public string billingStatus { get; set; }
        public string billingAmount { get; set; }
        public string updatedOn { get; set; }
    }
}
