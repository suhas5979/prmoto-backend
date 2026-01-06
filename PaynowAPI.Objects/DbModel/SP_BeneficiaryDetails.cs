using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_BeneficiaryDetails
    {
        [Key]
        public string txnId { get; set; }
        public string mobileNo { get; set; }
        public string accountNo { get; set; }
        public string ifscCode { get; set; }
        public string productCode { get; set; }
        public string title { get; set; }
        public string name { get; set; }
        public string mName { get; set; }
        public string lName { get; set; }
        public string dailyLimit { get; set; }
        public string monthlyLimit { get; set; }
        public string dailyCount { get; set; }
        public string monthlyCount { get; set; }
        public string status { get; set; }
        public string address1 { get; set; }
        public string pincode { get; set; }
        public string city { get; set; }
        public string country { get; set; }
    }
}
