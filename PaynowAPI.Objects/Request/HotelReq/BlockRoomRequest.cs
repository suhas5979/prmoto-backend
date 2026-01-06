using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.HotelReq
{
  public  class BlockRoomRequest
    {
        public int ResultIndex { get; set; }
        public string HotelCode { get; set; }
        public string HotelName { get; set; }
        public string GuestNationality { get; set; }
        public string NoOfRooms { get; set; }
        public string ClientReferenceNo { get; set; }
        public string IsVoucherBooking { get; set; }
        public List<HotelRoomsDetail> HotelRoomsDetails { get; set; }
        public string EndUserIp { get; set; }
        public string TokenId { get; set; }
        public string TraceId { get; set; }
    }
    public class Price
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

    public class HotelRoomsDetail
    {
        public string RoomIndex { get; set; }
        public string RoomTypeCode { get; set; }
        public string RoomTypeName { get; set; }
        public string RatePlanCode { get; set; }
        public object BedTypeCode { get; set; }
        public int SmokingPreference { get; set; }
        public object Supplements { get; set; }
        public Price Price { get; set; }
    }
}
