using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.PmsReq
{
    public class AddPropertyExpenseRequest
    {
        [Required]
        public string propertyid { get; set; }
        public string towerid { get; set; }
        public string category { get; set; }
        public string amount { get; set; }
        public string due_date { get; set; }
        public string description { get; set; }
    }
}
