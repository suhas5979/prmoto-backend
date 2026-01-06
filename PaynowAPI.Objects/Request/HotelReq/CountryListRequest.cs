using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace PaynowAPI.Objects.Request.HotelReq
{
   public class CountryListRequest
    {

        [Required]
        public string ClientId { get; set; }
        [Required]
        public string EndUserIp { get; set; }
        [Required]
        public string TokenId { get; set; }
    }
}
