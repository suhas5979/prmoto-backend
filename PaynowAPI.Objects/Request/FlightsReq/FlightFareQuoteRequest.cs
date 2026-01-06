using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
  public  class FlightFareQuoteRequest
    {
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        [Required]
        public string TraceId { get; set; }
        [Required]
        public string ResultIndex { get; set; }
    }
}
