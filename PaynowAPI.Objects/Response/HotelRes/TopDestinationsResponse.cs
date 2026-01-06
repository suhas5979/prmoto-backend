using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
namespace PaynowAPI.Objects.Response.HotelRes
{
  public  class TopDestinationsResponse
    {
        public Error22 Error { get; set; }
        public int Status { get; set; }
        public string TokenId { get; set; }
        public string TopDestination { get; set; }
    }
    public class Error22
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
    [XmlRoot(ElementName = "City")]
    public class City
    {

        [XmlElement(ElementName = "cityId")]
        public string cityId { get; set; }

        [XmlElement(ElementName = "cityName")]
        public string cityName { get; set; }

        [XmlElement(ElementName = "countryCode")]
        public string countryCode { get; set; }

        [XmlElement(ElementName = "countryName")]
        public string countryName { get; set; }

        [XmlElement(ElementName = "cityCode")]
        public string cityCode { get; set; }

        [XmlElement(ElementName = "NewCityId")]
        public string NewCityId { get; set; }
    }

    [XmlRoot(ElementName = "Cities")]
    public class Cities
    {

        [XmlElement(ElementName = "City")]
        public List<City> City { get; set; }
    }
}
