using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GetAllSalaryEmployeesAdminResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<GetAllSalaryEmployeesAdminItem> data { get; set; }
    }

    public class GetAllSalaryEmployeesAdminItem
    {
        //  id    rch_amount  rch_indate           rch_insert_date      status  duration  rch_transaction_id  user_code  user_name                 user_mobile

        [Key]
        public string id { get; set; }
        public string employee_mobile { get; set; }
        public string employee_code { get; set; }
        public string employee_name { get; set; }
        public string previous_salary { get; set; }
        


    }
}
