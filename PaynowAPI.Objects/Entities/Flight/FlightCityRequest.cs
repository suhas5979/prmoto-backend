using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public  class FlightCityRequest
    {
        [Required]
        public int countryId { get; set; }
    }
}
