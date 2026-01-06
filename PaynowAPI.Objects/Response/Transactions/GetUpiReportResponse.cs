using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class GetUpiReportResponse
    {
    }

    public class GetUpiReportAPIResponse
    {
        public string merchantTransactionid { get; set; }
        public string creditorAccount { get; set; }
        public string ifsCcode { get; set; }
        public string transactiontype { get; set; }
        public string creditAmount { get; set; }
        public string debitAmount { get; set; }
        public string balance { get; set; }
        public string cgstAmount { get; set; }
        public string sgstAmount { get; set; }
        public string chargesAmount { get; set; }
        public string transactionAmount { get; set; }
        public string createdOn { get; set; }
        public string status { get; set; }
        public string refid { get; set; }
        public string utnno { get; set; }
        public string instructionIdentification { get; set; }
    }
}
