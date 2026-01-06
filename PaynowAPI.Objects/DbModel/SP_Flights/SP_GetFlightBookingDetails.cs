using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.DbModel.SP_Flights
{
    public class SP_GetFlightBookingDetails
    {
        [Key]
        public long OrderId { get; set; }

        public string PNR { get; set; }

        public string BookingId { get; set; }
        public string ResponseStatus { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public int RecordCount { get; set; }
    }
}
