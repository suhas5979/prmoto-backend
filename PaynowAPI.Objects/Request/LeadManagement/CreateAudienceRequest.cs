using PaynowAPI.Objects.Request.Campaign;
using PaynowAPI.Objects.Response.LeadManagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.LeadManagement
{
    public class CreateAudienceRequest
    {
        public string userid { get; set; }
        public string audienceGroupName { get; set; }
        public List<AudienceMember> members { get; set; }
    }
}
