using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public  class LogoutResponse
    {
        public Error21 Error { get; set; }
        public int Status { get; set; }

    }
    public class Error21
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
