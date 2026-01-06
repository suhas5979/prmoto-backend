using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetMerchantAccountResponse
    {

        public string status { get; set; }
        public string msg { get; set; }
        public List<GetMerchantAccountItem> data { get; set; }

    }
    public class GetMerchantAccountItem
    {

        // id  bn_remitter_no  bn_bene_name       bn_bene_mobile  bn_acc_no         bn_bank_name             bn_indate            bn_verify_status
        [Key]
        public string id { get; set; }
        public string bn_remitter_no { get; set; }
        public string bn_bene_name { get; set; }
        public string bn_bene_mobile { get; set; }
        public string bn_acc_no { get; set; }
        public string bn_bank_name { get; set; }
        public string bn_indate { get; set; }
        public string bn_verify_status { get; set; }


    }
}
