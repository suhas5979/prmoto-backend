using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
    public class SightSeenSearchReq
    {
        public string CityId { get; set; }
        public string CountryCode { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public object ChildAge { get; set; }
        public int PreferredLanguage { get; set; }
        public string PreferredCurrency { get; set; }
        public bool IsBaseCurrencyRequired { get; set; }
        public object Sources { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
        public string ClientId { get; set; }
        public string KeyWord { get; set; }
    }
}
