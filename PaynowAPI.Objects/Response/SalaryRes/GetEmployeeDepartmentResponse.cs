using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class GetEmployeeDepartmentResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<DepartmentList> data { get; set; }
    }
    public class DepartmentList
    {
        [Key]
        public string id { get; set; }
        public string cat1 { get; set; }


    }
}
