using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetBeneficiary
    {
        [Key]
        public long BeneficiaryId { get; set; }
        public string lname { get; set; }
        public string mname { get; set; }
        public string name { get; set; }
        public long? customerMob { get; set; }
        public string customerName { get; set; }

        public long? benefMob { get; set; }
        public int? partnerId { get; set; }

        public long? agentId { get; set; }

        public string agentName { get; set; }
        public int channel { get; set; }

        public string benefAccNo { get; set; }
        public string title { get; set; }

        public string benefIfscCode { get; set; }
        public string address1 { get; set; }

        public string pincode { get; set; }
        public string city { get; set; }

        public string country { get; set; }
        public int ? CreatedBy { get; set; }
        public int ? ModifyBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifyOn { get; set; }

        [JsonIgnore]
        public int? RecordCount { get; set; }
    }
}
