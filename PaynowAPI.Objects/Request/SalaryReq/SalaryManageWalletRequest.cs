using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SalaryReq
{
    public class SalaryManageWalletRequest
    {
         public string fk_firm_id { get; set; }
         public string wl_balance { get; set; }
         public string wl_status { get; set; }

    }
}
