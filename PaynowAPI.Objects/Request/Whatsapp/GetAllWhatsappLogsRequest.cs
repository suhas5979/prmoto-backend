using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Whatsapp
{
    public class GetAllWhatsappLogsRequest
    {
        public string userid { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string page { get; set; }
        public string offset { get; set; }
    }

    public class GetAllWhatsappLogsV1Request
    {
        public string userid { get; set; }
        public string campaignId { get; set; }
        public string status { get; set; }
    }

    public class GetAllCampagnsSuperAdminV1Request
    {
        public string userid { get; set; }
    }

    public class GetAllWhatsappLogsAdminRequest
    {
        public string adminId { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
    }
}
