using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Admin
{
    public class GetAllClientListRequest
    {
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class GetClientConfigurationsRequest
    {
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class GetAllWhitelistedAudienceListRequest
    {
        public string userid { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
    }

    public class AddWhitelistedAudienceListRequest
    {
        public string userid { get; set; }
        public string mobile { get; set; }
        public string name { get; set; }
    }

    public class RemoveWhitelistedAudienceListRequest
    {
        public string userid { get; set; }
        public string audienceId { get; set; }
    }

    public class CreditTopupV1Request
    {
        public string adminId { get; set; }
        public string userId { get; set; }
        public string topupAmount { get; set; }
        public string transactionReference { get; set; }
        public string transactionRemarks { get; set; }
    }

    public class CreditTopupReportV1Request
    {
        public string adminId { get; set; }
        public string userId { get; set; }
    }
}
