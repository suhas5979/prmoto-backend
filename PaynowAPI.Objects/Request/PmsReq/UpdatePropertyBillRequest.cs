using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{

    public class UpdatePropertyBillRequest
    {
        [Key]
        public string id { get; set; }
        public string towerid { get; set; }
        public string service { get; set; }
        public string provider { get; set; }
        public string consumerid { get; set; }
        public string mobile { get; set; }
        public string amount { get; set; }
        public string ref_no { get; set; }
        public string paramsList { get; set; }
    }

}
