using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public  class SendChangeResponse
    {
        public HotelChangeRequestResult HotelChangeRequestResult { get; set; }
    }
    public class HotelChangeRequestResult
    {
        public bool B2B2BStatus { get; set; }
        public object CancellationChargeBreakUp { get; set; }
        public int TotalServiceCharge { get; set; }
        public int ResponseStatus { get; set; }
        public Error13 Error { get; set; }
        public string TraceId { get; set; }
        public int ChangeRequestId { get; set; }
        public int ChangeRequestStatus { get; set; }
    }
    public class Error13
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
