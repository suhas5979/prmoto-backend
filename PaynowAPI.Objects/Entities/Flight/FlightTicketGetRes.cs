using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
   public class FlightTicketGetRes
    {
        public string PNR { get; set; }
        public int BookingId { get; set; }
        public int ResponseStatus { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
