using PaynowAPI.Objects.DbModel.SP_Flights;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public  class FlightCitiesResponse
    {
        public string responseCode { get; set; }
        public string responseMsg { get; set; }
        public List<SP_FindAirports> data { get; set; }
    }
}
