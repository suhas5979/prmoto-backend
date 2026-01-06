using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace PaynowAPI.Objects.Request.FlightAdmin
{
    public class CreateAuthorsRequest
    {
        public string p_name { get; set; }
        public string p_username { get; set; }
        public string p_email { get; set; }
        public string p_bio { get; set; }
        public string p_profile_image { get; set; }
        public string p_website_url { get; set; }
        public string p_social_links { get; set; }
        public string slug { get; set; }
    }
}
