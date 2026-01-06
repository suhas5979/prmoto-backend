using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
  public  class FlightGetBookingDetailsReq
    {
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
        [Required]
        public string PNR { get; set; }
        [Required]
        public string BookingId { get; set; }
    }
}
