using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class GetAllPropertyMemberTransactionHistoryRequest
    {
        public string memberId { get; set; }
        public string propertyId { get; set; }
        public string towerId { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
