using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Entities.Flight
{
    public class FlightSearchModel
    {
        [Required]
        public string search { get; set; }
    }
}

