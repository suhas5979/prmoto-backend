using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.Objects.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Common
{
    public class CommonFunction
    {

        public static async Task<HttpResponseMessage> GetHashKey(string HashKey_EncryptionUrl, string hashValue)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<String, String>> {
                      new KeyValuePair<String, String>("token",hashValue)
                     };
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                    response = await client.PostAsync(HashKey_EncryptionUrl, content);
                }
            }
            return response;

        }
        public static async Task< HttpResponseMessage> Encryption(string Encryption_privateUrl, string token)
        {
            HttpResponseMessage response = null;
            string resultEncrypt = string.Empty;
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<String, String>> {
                         new KeyValuePair<String, String>("token",token)
                        };
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                    response = await client.PostAsync(Encryption_privateUrl, content);
                }
            }
            return response;
        }

        public static async Task<HttpResponseMessage> DMT(string url, string encrypt, string auth)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {  
                string contentType = "application/json";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                client.DefaultRequestHeaders.Add("Auth", auth);
                var obj = new { eReq = encrypt.Trim() };
                var json = JsonConvert.SerializeObject(obj);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                response = await client.PostAsync(url, data);
            }
            return response;
        }

        public static async Task<HttpResponseMessage> Decryption(string Decryption_privateUrl, string token)
        {
            HttpResponseMessage response = null;
            string resultDecrypt = string.Empty;
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<String, String>> {
                      new KeyValuePair<String, String>("token",token)
                     };
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                    response = await client.PostAsync(Decryption_privateUrl, content);
                }
            }
            return response;
        }

        public static string AgenetId()
        {
            Random _r = new Random();
            int rand = _r.Next(1, 10000);
            string time = DateTime.Now.ToString("ss.ff");
            return rand + time.Replace(".", "");
        }
        public static bool WriteLog(string LogLocation,string strFileName, string strMessage)
        {
            //string logFilePath = @"I:\Rajneesh-Sir-Work\06-Nov\Log\" + strFileName + "\\" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "_LOG_" + strFileName.ToUpper() + ".txt";
            string logFilePath = LogLocation + strFileName + "\\" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "_LOG_" + strFileName.ToUpper() + ".txt";
            StreamWriter log;
            FileStream stream = null;
            DirectoryInfo logDirInfo = null;
            FileInfo logFileInfo;
            try
            {
                logFileInfo = new FileInfo(logFilePath);
                logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
                if (!logDirInfo.Exists) logDirInfo.Create();
                if (!logFileInfo.Exists)
                {
                    stream = logFileInfo.Create();
                }
                else
                {
                    stream = new FileStream(logFilePath, FileMode.Append);
                }
                log = new StreamWriter(stream);
                log.WriteLine(strMessage);
                log.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (stream != null)
                    stream.Dispose();
            }

        }

        public static HttpResponseMessage KycEncryption(string Encryption_privateUrl, string pkey, string diiv, string ddata, string token)
        {
            HttpResponseMessage response = null;
            string resultEncrypt = string.Empty;
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>> {
                         new KeyValuePair<string, string>("pkey",pkey),
                         new KeyValuePair<string, string>("diiv",diiv),
                         new KeyValuePair<string, string>("ddata",ddata),
                         new KeyValuePair<string, string>("token",token),
                        };
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                    response = client.PostAsync(Encryption_privateUrl, content).Result;
                }
            }
            return response;
        }
        public static async Task<HttpResponseMessage> KycDecryption(string Decryption_privateUrl, string key, string iv, string data)
        {

            HttpResponseMessage response = null;
            string resultDecrypt = string.Empty;
            using (var client = new HttpClient())
            {
                var postData = new List<KeyValuePair<string, string>> {
                      new KeyValuePair<string, string>("dkey",key),
                      new KeyValuePair<string, string>("diiv",iv),
                      new KeyValuePair<string, string>("ddata",data)
                     };
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                    response = await client.PostAsync(Decryption_privateUrl, content);
                }
            }
            return response;
        }

        public static async Task<HttpResponseMessage> SOR(string url, string token, string key, string partner, string iv, string body)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {
                var obj = new { body = body };
                var json = JsonConvert.SerializeObject(obj);
                
                //HttpContent data = new StringContent(json.ToString(), Encoding.UTF8, "application/json");
                string contentType = "application/json";
                //data.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                client.DefaultRequestHeaders.Add("token", token);
                client.DefaultRequestHeaders.Add("key", key);
                client.DefaultRequestHeaders.Add("partner", partner);
                client.DefaultRequestHeaders.Add("iv", iv);
                
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                response = await client.PostAsync(url, data);
            }
            return response;
        }

        //public static string Encrypt(string text)
        //{
        //    byte[] plaintextbytes = System.Text.ASCIIEncoding.ASCII.GetBytes(text);
        //    AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
        //    aes.BlockSize = 128;
        //    aes.KeySize = 256;
        //    aes.Key = System.Text.ASCIIEncoding.ASCII.GetBytes("14b9d0948dd2769182201bfe1b98d3e6");
        //}

        //public static async Task<HttpResponseMessage> GetDataAsync_BBPS(string url,IOptions<ConfigKeys> configKeys)
        //{
        //    HttpResponseMessage response = null;
        //    using (var client = new HttpClient())
        //    { 
        //        client.DefaultRequestHeaders.Clear();
        //        client.DefaultRequestHeaders.Add("AUTH", configKeys.Value.BBPS_AuthKey);
        //        client.DefaultRequestHeaders.Add("Ipaddress", configKeys.Value.BBPS_HeaderIPAddress);
        //        response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        //    }
        //    return response;
        //}
        public static async Task<HttpResponseMessage> AESConverter_BBPS(Object request, string url)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(request);
                string contentType = "application/json";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                response = await client.PostAsync(url, data);
            }
            return response;
        }
        //public static async Task<HttpResponseMessage> PostDataAsync_BBPS(Object value, string url, IOptions<ConfigKeys> configKeys)
        //{
        //    HttpResponseMessage response = null;
        //    using (var client = new HttpClient())
        //    {
        //        var json = JsonConvert.SerializeObject(value);
        //        string contentType = "application/json";
        //        client.DefaultRequestHeaders.Accept.Clear();
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
        //        client.DefaultRequestHeaders.Add("AUTH", configKeys.Value.BBPS_AuthKey);
        //        client.DefaultRequestHeaders.Add("Ipaddress", configKeys.Value.BBPS_HeaderIPAddress);
        //        var data = new StringContent(json, Encoding.UTF8, "application/json");
        //        response = await client.PostAsync(url, data);
        //    }
        //    return response;
        //}
        public static int SixDigitGenerateRandomNo()
        {
            int _min = 100000;
            int _max = 999999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max);
        }

        public static async Task<HttpResponseMessage> PostNotification(string url, string json)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            { 
                string contentType = "application/json";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                response = await client.PostAsync(url, data);
            }
            return response;
        }
        public static async Task< HttpResponseMessage> Sightseenfunction(string url, string encrypt, object auth)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {
                string contentType = "application/json";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType)); 
                
                var data = new StringContent(encrypt, Encoding.UTF8, "application/json");
                response = await client.PostAsync(url, data);
            }
            return response;
        }
        public static HttpResponseMessage Hotelfunction(string url, string encrypt, object auth)
        {
            HttpResponseMessage response = null;
            using (var client = new HttpClient())
            {

                string contentType = "application/json";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(contentType));
                // client.DefaultRequestHeaders.Add("Auth", auth);
                // var obj = new { eReq = encrypt.Trim() };
                //var json = JsonConvert.SerializeObject(encrypt);
                var data = new StringContent(encrypt, Encoding.UTF8, "application/json");
                response = client.PostAsync(url, data).Result;
            }
            return response;
        }
    }
}
