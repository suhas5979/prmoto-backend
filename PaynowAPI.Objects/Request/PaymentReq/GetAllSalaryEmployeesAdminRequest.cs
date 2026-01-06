using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.PaymentReq
{
    public class GetAllSalaryEmployeesAdminRequest
    {
        public string adminId { get; set; }
        public string sector { get; set; }
    }
}
