using PaynowAPI.Objects.Request.Campaign;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.LeadManagement
{
    public class GetAudienceGroupResponse
    {
    }

    public class GetAudienceGroupSPResponse
    {
        // id  audience_group_name  members  created_on           status

        [Key]
        public string id { get; set; }
        public string audience_group_name { get; set; }
        public string members { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
    }

    public class AudienceMember
    {
        public string id { get; set; }
        public string contact_number { get; set; }
        public string contact_name { get; set; }
    }

    public class GetAudienceGroupItemResponse
    {
        [Key]
        public string id { get; set; }
        public string audience_group_name { get; set; }
        public List<AudienceMember> members { get; set; }
        public string created_on { get; set; }
        public string status { get; set; }
    }
}
