using PaynowAPI.Objects.BBPS.Request;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
   
    public class GetPropertyBillResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<PropertyBill> data { get; set; }
    }
    public class PropertyBill
    {
        [Key]
        public string pk_biller_id { get; set; }
        public string towerid { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string mobile { get; set; }
        public string amount { get; set; }
        public string ref_no { get; set; }
        public List<PmsBillersCustomerParamItem> paramsList { get; set; }
    }

    public class PropertyBillItem
    {
        [Key]
        public string pk_biller_id { get; set; }
        public string towerid { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string mobile { get; set; }
        public string amount { get; set; }
        public string ref_no { get; set; }
        public string paramsList { get; set; }
    }

    public class PmsBillersCustomerParamItem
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
