using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class AddMerchantAccountRequest
    {
        /*
         *   _userid VARCHAR(20),_mobile VARCHAR(20), _bankAccNo VARCHAR(20), _bankIfsc VARCHAR(20) ,
            _bankName VARCHAR(20) ,  _bankId VARCHAR(20) ,   _ipaddress VARCHAR(20) , _beneficiaryName VARCHAR(20) ,  _beneficiaryMobile VARCHAR(20) , _device VARCHAR(20)

        */

        public string userid { get; set; }
        public string mobile { get; set; }
        public string bankAccNo { get; set; }
        public string ifsc { get; set; }
        public string bankName { get; set; }
        public string bankId { get; set; }
        public string beneName { get; set; }
        public string beneMobile { get; set; }
        public string device { get; set; } 

    }
}
