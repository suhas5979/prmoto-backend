using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PmsRes
{
    public class AddPropertyExpenseResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public AddPropertyExpenseItem data { get; set; }
    }

    public class AddPropertyExpenseItem
    {
        [Key]
        public string Result { get; set; }
        public string Message { get; set; }
        public string extra { get; set; }
    }
}
