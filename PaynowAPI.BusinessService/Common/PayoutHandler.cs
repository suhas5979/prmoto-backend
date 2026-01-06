

using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Text;

namespace PaynowAPI.BusinessService.Common
{
    public class PayoutHandler
    {
        public string PostMethod2(string url, string BASIC_AUTH, string jsonPayload)
        {
            string responseString;
            try
            {
                string data = jsonPayload;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                UTF8Encoding enc = new UTF8Encoding();

                myReq.Headers.Add("Authorization", "Basic " + BASIC_AUTH);

                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(enc.GetBytes(data), 0, data.Length);
                }

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

    }
}
