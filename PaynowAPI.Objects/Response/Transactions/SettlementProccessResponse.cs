using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class SettlementProccessResponse
    {
    }

    public class SettlementProccessSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class PGSettlementV1Response
    {
        public string status { get; set; }
        public string msg { get; set; }
        public PGSettlementV1Item data { get; set; }
    }
    public class PGSettlementV1Item
    {
        public string id { get; set; }
        public string result { get; set; }
        public string tid { get; set; }
        public string returnid { get; set; }
    }

    public class PGSettlementV2Item
    {
        public string id { get; set; }
        public string msg { get; set; }
    }

    public class PGSettlementV1PaynnowResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public string status { get; set; }
        public string transaction_refid { get; set; }
        public string instructionIdentification { get; set; }
        public string amounttransfer { get; set; }
        public string endToEndIdentification { get; set; }

    }
}
