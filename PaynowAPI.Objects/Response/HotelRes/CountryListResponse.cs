using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace PaynowAPI.Objects.Response.HotelRes
{
  public class CountryListResponse
    {
        public string CountryList { get; set; }
        public Error1 Error { get; set; }
        public int Status { get; set; }
        public string TokenId { get; set; }



    }
    public class Error1
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    [XmlRoot(ElementName = "Country")]
    public class Country
    {

        [XmlElement(ElementName = "Code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "Countries")]
    public class Countries
    {

        [XmlElement(ElementName = "Country")]
        public List<Country> Country { get; set; }
    }
}
