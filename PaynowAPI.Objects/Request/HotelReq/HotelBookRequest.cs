using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
  public  class HotelBookRequest
    {
        public int ResultIndex { get; set; }
        public string HotelCode { get; set; }
        public string HotelName { get; set; }
        public string GuestNationality { get; set; }
        public string NoOfRooms { get; set; }
        public string ClientReferenceNo { get; set; }
        public string IsVoucherBooking { get; set; }
        public List<HotelRoomsDetail2> HotelRoomsDetails { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
        public string TraceId { get; set; }

    }
    public class Price11
    {
        public string CurrencyCode { get; set; }
        public string RoomPrice { get; set; }
        public string Tax { get; set; }
        public string ExtraGuestCharge { get; set; }
        public string ChildCharge { get; set; }
        public string OtherCharges { get; set; }
        public string Discount { get; set; }
        public string PublishedPrice { get; set; }
        public string PublishedPriceRoundedOff { get; set; }
        public string OfferedPrice { get; set; }
        public string OfferedPriceRoundedOff { get; set; }
        public string AgentCommission { get; set; }
        public string AgentMarkUp { get; set; }
        public string ServiceTax { get; set; }
        public string TDS { get; set; }
    }
    public class HotelPassenger
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public object Middlename { get; set; }
        public string LastName { get; set; }
        public string Phoneno { get; set; }
        public string Email { get; set; }
        public int PaxType { get; set; }
        public bool LeadPassenger { get; set; }
        public int Age { get; set; }
        public object PassportNo { get; set; }
        public object PassportIssueDate { get; set; }
        public object PassportExpDate { get; set; }
        public string PAN { get; set; }
    }
    public class HotelRoomsDetail2
    {
        public string RoomIndex { get; set; }
        public string RoomTypeCode { get; set; }
        public string RoomTypeName { get; set; }
        public string RatePlanCode { get; set; }
        public object BedTypeCode { get; set; }
        public int SmokingPreference { get; set; }
        public object Supplements { get; set; }
        public Price11 Price { get; set; }
        public List<HotelPassenger> HotelPassenger { get; set; }
    }
}
