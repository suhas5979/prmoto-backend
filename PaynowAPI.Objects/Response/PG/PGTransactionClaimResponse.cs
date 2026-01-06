using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.PG
{
    public class PGTransactionClaimResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public PGTransactionClaimItem data { get; set; }
    }
    public class PGTransactionClaimItem
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }
}
