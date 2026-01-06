using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.User
{
    public class SSOVerifyTokenResponse
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<Profile> Data { get; set; }

        public class Profile
        {

            public string profile_id { get; set; }
            public string user_name { get; set; }
            public string user_email { get; set; }
            public string user_phone { get; set; }
            public string country_code { get; set; }
            public string timestamp { get; set; }
            public string parentAccountId { get; set; }
        }

    }

    public class SsoLoginSPResponse
    {

        public string Id { get; set; }
        public string userid { get; set; }
        public string Message { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string username { get; set; }
        public string profile_url { get; set; }
        public string devId { get; set; }
        public string devloperId { get; set; }
        public string keyId { get; set; }
        public string devloperSecret { get; set; }
        public string userType { get; set; }
    }

}
