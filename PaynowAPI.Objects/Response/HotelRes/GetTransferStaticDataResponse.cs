using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace PaynowAPI.Objects.Response.HotelRes
{
   public class GetTransferStaticDataResponse
    {
		public Error5 Error { get; set; }
		public int Status { get; set; }
		public string TokenId { get; set; }
		public string TransferStaticData { get; set; }

	}
	public class Error5
	{
		public int ErrorCode { get; set; }
		public string ErrorMessage { get; set; }
	}
	[XmlRoot(ElementName = "BasicPortPropertyInfo")]
	public class BasicPortPropertyInfo
	{

		[XmlAttribute(AttributeName = "PortId")]
		public int PortId { get; set; }

		[XmlAttribute(AttributeName = "CountryCode")]
		public string CountryCode { get; set; }

		[XmlAttribute(AttributeName = "Destination")]
		public string Destination { get; set; }

		[XmlAttribute(AttributeName = "PortName")]
		public string PortName { get; set; }

		[XmlAttribute(AttributeName = "TBOCityID")]
		public int TBOCityID { get; set; }
	}

	[XmlRoot(ElementName = "ArrayOfBasicPortPropertyInfo")]
	public class ArrayOfBasicPortPropertyInfo
	{

		[XmlElement(ElementName = "BasicPortPropertyInfo")]
		public List<BasicPortPropertyInfo> BasicPortPropertyInfo { get; set; }

		[XmlAttribute(AttributeName = "xsd")]
		public string Xsd { get; set; }

		[XmlAttribute(AttributeName = "xsi")]
		public string Xsi { get; set; }
	}
}
