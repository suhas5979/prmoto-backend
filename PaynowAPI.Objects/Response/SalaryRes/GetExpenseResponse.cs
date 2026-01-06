using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{
    public class GetExpenseResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<Expenselist> data { get; set; }
    }
    public class Expenselist
    {
        [Key]
        public string e_name { get; set; }
        public string e_designation { get; set; }
        public string e_category { get; set; }
        public string amount { get; set; }
        public string e_description { get; set; }
        public string e_status { get; set; }
    

    }
}
