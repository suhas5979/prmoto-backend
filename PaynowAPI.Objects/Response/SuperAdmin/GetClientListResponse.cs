using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SuperAdmin
{
    public class GetClientListResponse
    {
        // id  client_name       client_mobile  userType      status  createdOn
        [Key]
        public string id { get; set; }
        public string client_name { get; set; }
        public string client_mobile { get; set; }
        public string userType { get; set; }
        public string onboardingType { get; set; }
        public string onboardedBy { get; set; }
        public string status { get; set; }
        public string createdOn { get; set; }
        public string billing_name { get; set; }
        public string exprired_on { get; set; }
        public string activated_on { get; set; }
        public string allowed_ip { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string credit { get; set; }
        
    }

    public class GetWhitelistedAudienceResponse
    {
        //  id  mobile_number  email_id                      status  created_on 
        [Key]
        public string id { get; set; }
        public string mobile_number { get; set; }
        public string email_id { get; set; }
        public string name { get; set; }
        public string status { get; set; }
        public string user_name { get; set; }
        public string user_code { get; set; }
        public string created_on { get; set; }
    }

    public class AddWhitelistedAudienceSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
