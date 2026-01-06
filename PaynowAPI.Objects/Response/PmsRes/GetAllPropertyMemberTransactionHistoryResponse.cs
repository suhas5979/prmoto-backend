using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{

    public class GetAllPropertyMemberTransactionHistoryResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyMemberTransactionHistoryItem> data { get; set; }
    }
    public class PropertyMemberTransactionHistoryItem
    {
     
        public string fk_property_id { get; set; }
        public string rch_service { get; set; }
        public string rch_mobile { get; set; }
        public string rch_amount { get; set; }
        public string rch_status_desc { get; set; }
        [Key]
        public string rch_transaction_id { get; set; }
        public string rch_indate { get; set; }
        public string rch_after_balance { get; set; }
        public string Description { get; set; }
        public string other_charges { get; set; }
        public string Bankid { get; set; }
        public string tid { get; set; }
        public string rch_com_retailer { get; set; }
        public string rch_before_balance { get; set; }
        public string rch_bank_name { get; set; }
        public string property_name { get; set; }
        public string flat_no { get; set; }
    }


}
