using PaynowAPI.Objects.Request.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Campaign
{
    public class UploadBulkContactRequest
    {
        public List<AddCampaignContactRequest> contacts { get; set; }
    }
}
