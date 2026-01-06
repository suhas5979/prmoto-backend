using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Campaign
{
    public class GetWhiteListedAudienceResponse
    {
        [Key]
        public string mobile_number { get; set; }

    }
}
