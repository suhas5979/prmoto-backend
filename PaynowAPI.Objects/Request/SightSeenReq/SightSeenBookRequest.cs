using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.SightSeenReq
{
  //  class SightSeenBookRequest
  //  {
        public class Passenger1
        {
            public string Title { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int PaxType { get; set; }
            public int Age { get; set; }
            public bool LeadPassenger { get; set; }
            public string Phoneno { get; set; }
            public string PassportNo { get; set; }
            public string Email { get; set; }
            public int AgeBandIndex { get; set; }
            public string PAN { get; set; }
            public int PaxId { get; set; }
            public string DateOfBirth { get; set; }
        }
        public class SightSeenBookRequest
        {
            public string SightseeingCode { get; set; }
            public string TourLanguages { get; set; }
            public List<Passenger1> Passenger { get; set; }
            public string GuestNationality { get; set; }
            public bool IsVoucherBooking { get; set; }
            public bool IsBaseCurrencyRequired { get; set; }
            public bool IsCorporate { get; set; }
            public int ResultIndex { get; set; }
            public int TourIndex { get; set; }
            public string EndUserIp { get; set; }
            public string TokenId { get; set; }
            public string TraceId { get; set; }
        }
    }






