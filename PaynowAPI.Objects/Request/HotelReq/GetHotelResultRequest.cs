using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
  public class GetHotelResultRequest
    {
        public string CheckInDate { get; set; }
        public string NoOfNights { get; set; }
        public string CountryCode { get; set; }
        public string CityId { get; set; }
        public object ResultCount { get; set; }
        public string PreferredCurrency { get; set; }
        public string GuestNationality { get; set; }
        public string NoOfRooms { get; set; }
        public List<RoomGuest> RoomGuests { get; set; }
        public int MaxRating { get; set; }
        public int MinRating { get; set; }
        public object ReviewScore { get; set; }
        public bool IsNearBySearchAllowed { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
    }
    public class RoomGuest
    {
        public int NoOfAdults { get; set; }
        public int NoOfChild { get; set; }
        public object ChildAge { get; set; }
    }
}

