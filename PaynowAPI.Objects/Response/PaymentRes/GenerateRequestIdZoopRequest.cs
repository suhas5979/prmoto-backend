using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.PaymentRes
{
    public class GenerateRequestIdZoopRequest
    {
        public string userid { get; set; }
        public string orderid { get; set; }
        public string doc_bytedata { get; set; }
        public string doc_info { get; set; }
        public string signer_name { get; set; }
        public string signer_email { get; set; }
        public string signer_city { get; set; }
        public string purpose { get; set; }
        public string response_url { get; set; }
        public string redirect_url { get; set; }
        public string white_label { get; set; }
        public string org_name { get; set; }
        public List<GenerateRequestIdZoopSign> sign { get; set; }
    }

    public class GenerateRequestIdZoopDocument
    {
        public string data { get; set; }
        public string info { get; set; }
        public List<GenerateRequestIdZoopSign> sign { get; set; }
    }

    public class GenerateRequestIdZoopEmailTemplate
    {
        public string org_name { get; set; }
    }

    public class GenerateRequestIdRequestZoop
    {
        public GenerateRequestIdZoopDocument document { get; set; }
        public string signer_name { get; set; }
        public string signer_email { get; set; }
        public string signer_city { get; set; }
        public string purpose { get; set; }
        public string response_url { get; set; }
        public string redirect_url { get; set; }
        public string white_label { get; set; }
        public GenerateRequestIdZoopEmailTemplate email_template { get; set; }
    }

    public class GenerateRequestIdZoopSign
    {
        public int page_num { get; set; }
        public int x_coord { get; set; }
        public int y_coord { get; set; }
    }
}
