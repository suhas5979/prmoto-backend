using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class GetInOutAmountTowerResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public GetInOutAmountTowerItem data { get; set; }
    }

    public class GetInOutAmountTowerItem
    {
        [Key]
        public string in_amount { get; set; }
        public string out_amount { get; set; }
        public string property_name { get; set; }
    }
}
