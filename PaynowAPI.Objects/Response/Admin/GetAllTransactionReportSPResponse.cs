using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllTransactionReportSPResponse
    {
        [Key]
        public string id { get; set; }
        public string opening { get; set; }
        public string credit { get; set; }
        public string debit { get; set; }
        public string closing { get; set; }
        public string refrence { get; set; }
        public string type { get; set; }
        public string payment_mode { get; set; }
        public string rrn { get; set; }
        public string datetime { get; set; }
        public string customer_name { get; set; }
        public string organization_name { get; set; }
        // customer_mobile  settlement_status  settlement_amount  category  charges  tax_gst    CGST    SGST
        public string customer_mobile { get; set; }
        public string settlement_status { get; set; }
        public string settlement_amount { get; set; }
        public string category { get; set; }
        public string charges { get; set; }
        public string tax_gst { get; set; }
        public string CGST { get; set; }
        public string SGST { get; set; }
        // gateway_charges  gateway_gst  message_charges  message_gst
        public string gateway_charges { get; set; }
        public string gateway_gst { get; set; }
        public string message_charges { get; set; }
        public string message_gst { get; set; }
        public string message_count { get; set; }
        public string per_message_cost { get; set; }
        public string totalDeduction { get; set; }


        // customer_mobile  settlement_status  settlement_amount  category  charges  tax_gst    CGST    SGST  
    }
}
