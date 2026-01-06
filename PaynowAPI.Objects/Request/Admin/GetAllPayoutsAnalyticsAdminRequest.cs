using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class GetAllPayoutsAnalyticsAdminRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
