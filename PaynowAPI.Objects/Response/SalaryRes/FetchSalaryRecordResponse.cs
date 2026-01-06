using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.SalaryRes
{

    public class FetchSalaryRecordResponse
    {
        [Key]
        public string status { get; set; }
        public string msg { get; set; }
        public List<FetchSalaryRecord> data { get; set; }
    }
    public class FetchSalaryRecord
    {
        [Key]
        public string pk_record_id { get; set; }
        public string fk_employee_id { get; set; }
        public string Employeename { get; set; }
        public string bankname { get; set; }
        public string bankifsc { get; set; }
        public string bankaccno { get; set; }
        public string salary_amount { get; set; }
        public string status { get; set; }
        public string category { get; set; }
        public string pf { get; set; }
        public string month { get; set; }
        public string indate { get; set; }
        public string update_date { get; set; }


    }
}
