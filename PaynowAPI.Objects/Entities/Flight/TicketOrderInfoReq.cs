using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public class TicketOrderInfoReq
    {
        public string PNR { get; set; }
        public int BookingId { get; set; }
    }
}