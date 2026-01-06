using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
   public class FlightSendChangeResponse
    {
        public Response99 Response { get; set; }
    }

    public class Response99
    {
        public bool B2B2BStatus { get; set; }
        public Ticketcrinfo[] TicketCRInfo { get; set; }
        public int ResponseStatus { get; set; }
        public string TraceId { get; set; }
    }

    public class Ticketcrinfo
    {
        public int ChangeRequestId { get; set; }
        public int TicketId { get; set; }
        public int Status { get; set; }
        public string Remarks { get; set; }
        public int ChangeRequestStatus { get; set; }
    }

}


