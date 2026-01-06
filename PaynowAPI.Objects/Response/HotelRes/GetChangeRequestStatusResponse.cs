using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
   public class GetChangeRequestStatusResponse
    {
        public HotelChangeRequestStatusResult HotelChangeRequestStatusResult { get; set; }
    }
    public class HotelChangeRequestStatusResult
    {
        public bool B2B2BStatus { get; set; }
        public object CancellationChargeBreakUp { get; set; }
        public int TotalServiceCharge { get; set; }
        public int ResponseStatus { get; set; }
        public Error14 Error { get; set; }
        public string TraceId { get; set; }
        public int ChangeRequestId { get; set; }
        public int ChangeRequestStatus { get; set; }
    }
    public class Error14
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
