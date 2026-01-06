using PaynowAPI.Objects.Response.FlightsRes;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public class FlightAuthenticationResponse
    {
        public int Status { get; set; }
        public string TokenId { get; set; }
        public Error Error { get; set; }
    }
    //public class Error
    //{
    //    public int ErrorCode { get; set; }
    //    public string ErrorMessage { get; set; }
    //}
}
