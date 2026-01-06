using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class GetPropertyTowersRequest
    {
        public string propertyId { get; set; }
        public string ownerId { get; set; }
    }
}
