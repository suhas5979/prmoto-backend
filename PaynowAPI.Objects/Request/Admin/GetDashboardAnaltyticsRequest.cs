using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class GetDashboardAnaltyticsRequest
    {
        public string adminId { get; set; }
        public string userid { get; set; }
        public string interval { get; set; }
    }
}
