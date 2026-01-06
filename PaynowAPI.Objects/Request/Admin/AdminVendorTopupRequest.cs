using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class AdminVendorTopupRequest
    {
        public string adminid { get; set; }
        public string vendorid { get; set; }
        public string amount { get; set; }
    }
}
