using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public class HotelInfoResponse
    {
        public HotelInfoResult HotelInfoResult { get; set; }
    }
    public class HotelInfoResult
    {
        public int ResponseStatus { get; set; }
        public Error7 Error { get; set; }
        public string TraceId { get; set; }
        public HotelDetails HotelDetails { get; set; }
    }
    public class HotelDetails
    {
        public string HotelCode { get; set; }
        public string HotelName { get; set; }
        public int StarRating { get; set; }
        public object HotelURL { get; set; }
        public string Description { get; set; }
        public List<Attraction> Attractions { get; set; }
        public List<string> HotelFacilities { get; set; }
        public object HotelPolicy { get; set; }
        public object SpecialInstructions { get; set; }
        public object HotelPicture { get; set; }
        public List<string> Images { get; set; }
        public string Address { get; set; }
        public string CountryName { get; set; }
        public string PinCode { get; set; }
        public string HotelContactNo { get; set; }
        public string FaxNumber { get; set; }
        public object Email { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public object RoomData { get; set; }
        public object RoomFacilities { get; set; }
        public object Services { get; set; }
    }
    public class Attraction
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class Error7
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
