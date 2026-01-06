using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SuperAdmin
{
    public class CreateClientRequest
    {
        public string userid { get; set; }
        public string clientName { get; set; }
        public string password { get; set; }
        public string clientNumber { get; set; }
        public string userType { get; set; }
        public string onboardingType { get; set; }
        public string onboardedBy { get; set; }
        public string billingName { get; set; }
        public string allowedIp { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
    }
}
