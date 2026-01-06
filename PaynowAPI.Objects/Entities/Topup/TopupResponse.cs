using PaynowAPI.Objects.DbModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Topup
{
    public  class TopupResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public int? totalRecord { get; set; }
        public List<SP_GetTopupInfo> data { get; set; }
    }
}
