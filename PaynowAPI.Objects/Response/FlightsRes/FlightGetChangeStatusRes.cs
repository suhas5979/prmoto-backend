using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.FlightsRes
{
   public class FlightGetChangeStatusRes
    {
        public Response111 Response { get; set; }
    }

    public class Response111
    {
        public int ResponseStatus { get; set; }
        public string TraceId { get; set; }
        public int ChangeRequestId { get; set; }
        public int TicketId { get; set; }
        public int ChangeRequestStatus { get; set; }
    }

}


