using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;


namespace PaynowAPI.Objects.DbModel
{
  public  class sp_InsertVirtualPayments
    {
        [Key]
        public string CustomerCode { get; set; }
        public string BeneAccountNo { get; set; }
        public string BeneAccountIfsc { get; set; }
        public string BeneFullName { get; set; }
        public string TransferType { get; set; }
        public string TransferUniqueNo { get; set; }
        public string TransferTimestamp { get; set; }
        public string TransferCcy { get; set; }
        public decimal TransferAmt { get; set; }
        public string RmtrAccountNo { get; set; }
        public string RmtrAccountIfsc { get; set; }
        public string RmtrAccountType { get; set; }
        public string RmtrFullName { get; set; }
        public string RmtrAddress { get; set; }
        public string RmtrToBeneNote { get; set; }
        public string AttemptNo { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedOn { get; set; }
        public string UserId { get; set; }

        [JsonIgnore]
        public int? RecordCount { get; set; }
    }
}
