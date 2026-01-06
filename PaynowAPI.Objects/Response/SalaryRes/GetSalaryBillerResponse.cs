using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetSalaryBillResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<SalaryBill> data { get; set; }
    }
    public class SalaryBill
    {
        [Key]
        public string id { get; set; }
        public string firmid { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string refno { get; set; }
        public string month { get; set; }
        public string amount { get; set; }
        public List<SalaryBillersCustomerParamItem> paramsList { get; set; }
    }

    public class SalaryBillItem
    {
        [Key]
        public string id { get; set; }
        public string firmid { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string paramsList { get; set; }
        public string refno { get; set; }
        public string month { get; set; }
        public string amount { get; set; }
    }

    public class SalaryBillersCustomerParamItem
    {
        [Key]
        public string paramName { get; set; }
        public string value { get; set; }
        public string dataType { get; set; }
        public string optional { get; set; }
        public string minLength { get; set; }
        public string maxLength { get; set; }
        public string regex { get; set; }
    }
}
