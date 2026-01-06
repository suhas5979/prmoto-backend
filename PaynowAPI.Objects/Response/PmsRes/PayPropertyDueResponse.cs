using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class PayPropertyDueResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public PayPropertyDue data { get; set; }

       
    }
    public class PayPropertyDue
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
        public string wl_balance { get; set; }

    }
}
