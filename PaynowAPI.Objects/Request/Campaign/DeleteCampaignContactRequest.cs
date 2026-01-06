using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class DeleteCampaignContactRequest
    {
        public string userid { get; set; }
        public string contactNumber { get; set; }
    }
}
