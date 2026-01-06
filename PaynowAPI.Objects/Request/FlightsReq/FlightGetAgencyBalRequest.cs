using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.FlightsReq
{
  public  class FlightGetAgencyBalRequest
    {
        [Required]
        public string ClientId { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public int TokenAgencyId { get; set; }
        [Required]
        public int TokenMemberId { get; set; }
        [Required]
        public string TokenId { get; set; }
    }
}
