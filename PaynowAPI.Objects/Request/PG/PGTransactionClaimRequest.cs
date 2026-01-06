using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PG
{
    public class PGTransactionClaimRequest
    {
        // _usercode VARCHAR(100),_orderid VARCHAR(100),_status VARCHAR(100) , _custName VARCHAR(200) , 
        // _cardNo VARCHAR(20), _aadhaarNo VARCHAR(20)
        public string userid { get; set; }
        public string orderid { get; set; }
        public string status { get; set; }
        public string custName { get; set; }
        public string cardNo { get; set; }
        public string aadhaarNo { get; set; }
    }
}
