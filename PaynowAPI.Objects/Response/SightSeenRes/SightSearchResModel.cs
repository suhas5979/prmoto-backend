using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.SightSeenRes
{
  // public class SightSearchResModel
  //  {
        public class Error
        {
            public int ErrorCode { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class GST
        {
            public int CGSTAmount { get; set; }
            public int CGSTRate { get; set; }
            public int CessAmount { get; set; }
            public double CessRate { get; set; }
            public int IGSTAmount { get; set; }
            public int IGSTRate { get; set; }
            public int SGSTAmount { get; set; }
            public int SGSTRate { get; set; }
            public int TaxableAmount { get; set; }
        }

        public class Price
        {
            public string CurrencyCode { get; set; }
            public double BasePrice { get; set; }
            public int Tax { get; set; }
            public int OtherCharges { get; set; }
            public int Discount { get; set; }
            public double PublishedPrice { get; set; }
            public double PublishedPriceRoundedOff { get; set; }
            public double OfferedPrice { get; set; }
            public double OfferedPriceRoundedOff { get; set; }
            public double AgentCommission { get; set; }
            public int AgentMarkUp { get; set; }
            public int ServiceTax { get; set; }
            public double TDS { get; set; }
            public int TotalGSTAmount { get; set; }
            public GST GST { get; set; }
        }

        public class SightseeingSearchResult
        {
            public int ResultIndex { get; set; }
            public string CityId { get; set; }
            public string CityName { get; set; }
            public string CountryCode { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public string SightseeingName { get; set; }
            public string SightseeingCode { get; set; }
            public string TourSummary { get; set; }
            public List<string> ImageList { get; set; }
            public Price Price { get; set; }
            public int Source { get; set; }
            public string TourDescription { get; set; }
            public bool IsPANMandatory { get; set; }
            public List<string> SightseeingCategories { get; set; }
        }

        //public class SightSearchResModel
        //{
        public class Response
        {
            public int ResponseStatus { get; set; }
            public Error Error { get; set; }
            public string TraceId { get; set; }
            public string PreferredCurrency { get; set; }
            public List<SightseeingSearchResult> SightseeingSearchResults { get; set; }
        }

        public class SightSearchResModel
        {
            public Response Response { get; set; }

        }
    }




