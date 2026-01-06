using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Transactions
{
    public class GeneratePayinLinkResponse
    {
    }

    public class GeneratePayinLinkAPIResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public string upiIntent { get; set; }
        public string referenceId { get; set; }
    }

    public class GeneratePayinLinkSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class UpdatePayinLinkSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
