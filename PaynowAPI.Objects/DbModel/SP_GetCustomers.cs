using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetCustomers
    {
        [Key]

        public long CustomerId { get; set; }
        public long? customerMob { get; set; }
        public string lname { get; set; }
        public string name { get; set; }
        public string mname { get; set; }

        public string address { get; set; }
        public DateTime? dateOfBirth { get; set; }

        public int? agentId { get; set; }
        public int? partnerId { get; set; }

        public int? kycStatus { get; set; }
        public int? pancardStatus { get; set; }

        public int? identityDocType { get; set; }
        public string identityDocNo { get; set; }

        public int? addressDocType { get; set; }
        public string addressDocNo { get; set; }

        public int? cardStatus { get; set; }
        public string city { get; set; }

        public string alternateMobNo { get; set; }
        public string email { get; set; }

        public string gender { get; set; }
        public string title { get; set; }

        public string pincode { get; set; }
        public string district { get; set; }

        public string state { get; set; }
        public string versionNo { get; set; }

        public int? channel { get; set; }
        public bool isOTPValidated { get; set; }

        public string udf1 { get; set; }
        public string udf2 { get; set; }

        public string udf3 { get; set; }
        public string udf4 { get; set; }

        public string udf5 { get; set; }
        public string udf6 { get; set; }

        public string udf7 { get; set; }
        public string udf8 { get; set; }

        public string udf9 { get; set; }
        public string udf10 { get; set; }

        public int ? CreatedBy { get; set; }
        public int ? ModifyBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifyOn { get; set; }

        [JsonIgnore]
        public int? RecordCount { get; set; }


    }
}
