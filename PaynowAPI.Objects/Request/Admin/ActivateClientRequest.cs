using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    class ActivateClientRequest
    {
    }

    public class GetTransactionsReportAdminRequest
    {
        public string adnminId { get; set; }
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string pageIndex { get; set; }
        public string recordPerPage { get; set; }
    }
}
