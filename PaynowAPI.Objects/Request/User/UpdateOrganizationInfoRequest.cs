using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.User
{
    public class UpdateOrganizationInfoRequest
    {
        public string userid { get; set; }
        public string organizationName { get; set; }
        public string gst { get; set; }
        public string pan_no { get; set; }
        public string brand_image { get; set; }
        public string pament_gateway { get; set; }
    }
}
