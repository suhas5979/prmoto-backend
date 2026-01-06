using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.EServices
{
    public class EPanAuthenticationRequest
    {
        public string RetailerID { get; set; }
        public string FirmName { get; set; }
    }
    public class EPanAuthenticationRequest2
    {
        public string Token { get; set; }
        public string RetailerID { get; set; }
        public string LogoUrl { get; set; }
        public string Copyright { get; set; }
        public string FirmName { get; set; }
        public string ServiceId { get; set; }
    }
}
