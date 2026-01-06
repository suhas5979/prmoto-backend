using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.GetLago;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PaynowAPI.BusinessService.Common
{
    public class GetLagoUtility
    {

        public string assignPlanToCustomer(string custId, string planCode, string subId, string subName, string billingTime)
        {
            var subscription = new GetLagoSubscription
            {
                external_customer_id = custId,
                plan_code = planCode,
                external_id = subId,
                name = subName,
                subscription_at = DateTime.Now,
                billing_time = billingTime
            };

            var apiRequest = new GetLagoAssignPlanRequest
            {
                subscription = subscription
            };
            var requestUrl = "https://api2.shreedevs.com/api/v1/subscriptions";

            var AUTH_TOKEN = "b8357fee-c5e6-442a-bb29-a1e701bc7e3c";

            var payload = JsonConvert.SerializeObject(apiRequest);

            return PostMethod4(requestUrl, AUTH_TOKEN, payload);
        }

        public string PostMethod(string url, string AIRTEL_BASIC_AUTH, string jsonPayload)
        {
            string responseString;
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);

                // Set Basic Authentication headers
                if (AIRTEL_BASIC_AUTH != "")
                {
                    request.Headers["Authorization"] = $"Basic {AIRTEL_BASIC_AUTH}";
                }


                // Set the request method to POST
                request.Method = "POST";
                request.ContentType = "application/json";

                // Write the JSON payload to the request body
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonPayload);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();
                using (var stream = response.GetResponseStream())
                {
                    using (var reader = new StreamReader(stream))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                return "N";
            }
            return responseString;
        }

        public string PostMethod2(string url, string BASIC_AUTH, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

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



                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

        public string PostMethod3(string url, string[] headers, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

            try
            {
                string data = jsonPayload;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                UTF8Encoding enc = new UTF8Encoding();

                // myReq.Headers.Add("Authorization", "Basic " + BASIC_AUTH);

                myReq.Headers.Add("app-id", headers[0]);
                myReq.Headers.Add("api-key", headers[1]);

                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(enc.GetBytes(data), 0, data.Length);
                }

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;



                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

        public string PostMethod4(string url, string TOKEN, string jsonPayload)
        {
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));
            string responseString;
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);

                // Set Basic Authentication headers
                if (TOKEN != "")
                {
                    request.Headers["Authorization"] = $"Bearer {TOKEN}";
                }


                // Set the request method to POST
                request.Method = "POST";
                request.ContentType = "application/json";

                // Write the JSON payload to the request body
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonPayload);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();
                using (var stream = response.GetResponseStream())
                {
                    using (var reader = new StreamReader(stream))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
            return responseString;
        }

        public string GetMethod(string url)
        {
            string responseString;
            try
            {
                //  string data = jsonPayload;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "GET";
                //  myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                UTF8Encoding enc = new UTF8Encoding();
                /*
                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(enc.GetBytes(data), 0, data.Length);
                }
                */

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;

                //    CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

        public string PostMethodMultipart(string url, string BASIC_AUTH, RunPaisaAPIRequestModel formData)
        {
            string responseString = "";
            try
            {
                // Create the WebRequest
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "multipart/form-data";
                request.Headers.Add("client_id", "1234567890");
                request.Headers.Add("token", "4dlGs6hSf0ZaviFDJWBkP2rtnKoI9mQCHjMxqRcyX5Tw3b2NgVe3pzO1Y8EU7LA1677087110");
                request.Headers.Add("Cookie", "ci_session=e1f3iha44f50icebtb7kvbhds9ajn8s2");
                request.AllowAutoRedirect = true;

                // Build the request body
                string requestBody = "beneficiaryName=" + formData.beneficiaryName +
                                     "&orderId=" + formData.orderId +
                                     "&amount=" + formData.amount +
                                     "&beneficiaryAccountNumber=" + formData.beneficiaryAccountNumber +
                                     "&beneficiaryIfscCode=" + formData.beneficiaryIfscCode +
                                     "&paymentMode=" + formData.paymentMode +
                                     "&callbackurl=" + formData.callbackurl;

                byte[] byteArray = Encoding.UTF8.GetBytes(requestBody);
                request.ContentLength = byteArray.Length;

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader reader = new StreamReader(responseStream))
                        {
                            string responseText = reader.ReadToEnd();
                            responseString = responseText;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return responseString;

        }

        public List<string> ValidatePassword(string password)
        {
            List<string> messages = new List<string>();

            if (!Regex.IsMatch(password, "[a-z]"))
            {
                messages.Add("Password must contain at least one lowercase letter.");
            }

            if (!Regex.IsMatch(password, "[A-Z]"))
            {
                messages.Add("Password must contain at least one uppercase letter.");
            }

            if (!Regex.IsMatch(password, "\\d"))
            {
                messages.Add("Password must contain at least one digit.");
            }

            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
            {
                messages.Add("Password must contain at least one special character.");
            }

            if (password.Length < 8)
            {
                messages.Add("Password must have a minimum length of 8 characters.");
            }

            return messages;
        }



        public class SmsPayload
        {
            public string customerId { get; set; }
            public List<string> destinationAddress { get; set; }
            public string message { get; set; }
            public string sourceAddress { get; set; }
            public string messageType { get; set; }
            public string dltTemplateId { get; set; }
            public string entityId { get; set; }
        }

        public class SmsConfig
        {
            public string AIRTEL_SMS_URL { get; set; }
            public string AIRTEL_CUSTOMER_ID { get; set; }
            public string AIRTEL_ENTITY_ID { get; set; }
            public string AIRTEL_SOURCE_ADDRESS { get; set; }
            public string AIRTEL_MESSAGE_TYPE { get; set; }
            public string AIRTEL_BASIC_AUTH
            {
                get; set;
            }

        }


        /* Encryption */

        private static readonly byte[] secretKey = {
    0x01, 0x23, 0x45, 0x67, 0x89, 0xAB, 0xCD, 0xEF,
    0xFE, 0xDC, 0xBA, 0x98, 0x76, 0x54, 0x32, 0x10
};

        public string Encrypt(string plainText)
        {
            byte[] encryptedBytes;

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = secretKey;
                aesAlg.GenerateIV(); // Generate a random initialization vector (IV)

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Convert the plaintext to bytes
                byte[] plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);

                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    // Write the IV to the beginning of the output stream
                    msEncrypt.Write(aesAlg.IV, 0, aesAlg.IV.Length);

                    // Create a CryptoStream that writes encrypted data to the MemoryStream
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        // Write the encrypted data to the CryptoStream
                        csEncrypt.Write(plainBytes, 0, plainBytes.Length);
                    }

                    // Get the encrypted bytes from the MemoryStream
                    encryptedBytes = msEncrypt.ToArray();
                }
            }

            // Convert the combined IV and encrypted data to Base64 string
            return Convert.ToBase64String(encryptedBytes);
        }

        public string Decrypt(string cipherText)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = secretKey;

                byte[] iv = new byte[aesAlg.BlockSize / 8];
                byte[] encryptedData = new byte[cipherBytes.Length - iv.Length];

                Array.Copy(cipherBytes, iv, iv.Length);
                Array.Copy(cipherBytes, iv.Length, encryptedData, 0, encryptedData.Length);

                aesAlg.IV = iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (var msDecrypt = new System.IO.MemoryStream(encryptedData))
                using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }

        public static bool IsWithin2Minutes(string dateTimeString)
        {
            if (!DateTime.TryParseExact(dateTimeString, "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime inputDateTime))
            {
                return false;
            }
            DateTime now = DateTime.Now;
            TimeSpan timeDifference = now - inputDateTime;
            return timeDifference.TotalMinutes <= 120;
        }

        public HashKeyDecoded decryptHashKey(string cipherText)
        {
            HashKeyDecoded hashKeyDecoded = new HashKeyDecoded
            {
                user_code = "",
                user_device = "",
                user_key_msg = "Invalid Hash Key",
                user_key_time = ""
            };

            string decryptedData = Decrypt(cipherText);

            if (decryptedData.Contains("|"))
            {
                string[] vars = decryptedData.Split('|');
                string timeStamp = vars[1];
                if (IsWithin2Minutes(timeStamp))
                {

                    hashKeyDecoded.user_key_msg = "Y";
                    hashKeyDecoded.user_code = vars[0];
                    hashKeyDecoded.user_device = vars[2];
                    hashKeyDecoded.user_key_time = vars[1];
                    return hashKeyDecoded;
                }
                else
                {
                    hashKeyDecoded.user_key_msg = "Hash Key Expired";
                    return hashKeyDecoded;
                }
            }

            return hashKeyDecoded;

        }

        public HashKeyDecoded2 decryptHashKey2(string cipherText)
        {
            HashKeyDecoded2 hashKeyDecoded = new HashKeyDecoded2
            {
                user_code = "",
                user_device = "",
                user_key_msg = "Invalid Hash Key",
                user_key_time = ""
            };

            string decryptedData = Decrypt(cipherText);

            if (decryptedData.Contains("|"))
            {
                string[] vars = decryptedData.Split('|');
                string timeStamp = vars[1];
                if (IsWithin2Minutes(timeStamp))
                {

                    hashKeyDecoded.user_key_msg = "Y";
                    hashKeyDecoded.user_code = vars[0];
                    hashKeyDecoded.user_device = vars[2];
                    hashKeyDecoded.user_key_time = vars[1];
                    hashKeyDecoded.latitude = vars[3];
                    hashKeyDecoded.longitude = vars[4];
                    hashKeyDecoded.user_ip = vars[5];
                    hashKeyDecoded.user_mac = vars[6];
                    hashKeyDecoded.location = vars[7];
                    return hashKeyDecoded;
                }
                else
                {
                    hashKeyDecoded.user_key_msg = "Hash Key Expired";
                    return hashKeyDecoded;
                }
            }

            return hashKeyDecoded;

        }

        public class HashKeyDecoded
        {
            public string user_code { get; set; }
            public string user_device { get; set; }
            public string user_key_time { get; set; }
            public string user_key_msg { get; set; }

        }

        public class HashKeyDecoded2
        {
            public string user_code { get; set; }
            public string user_device { get; set; }
            public string user_mac { get; set; }
            public string user_ip { get; set; }
            public string user_key_time { get; set; }
            public string user_key_msg { get; set; }
            public string latitude { get; set; }
            public string longitude { get; set; }
            public string location { get; set; }

        }

        public HashKeyDecoded2 hashKeyCheck(string hashKey, string function, string url)
        {
            if (!string.IsNullOrEmpty(hashKey))
            {
                HashKeyDecoded2 decrypteData = decryptHashKey2(hashKey);
                // insertUserTrack(decrypteData, function, url);
                if (decrypteData.user_key_msg == "Y")
                {
                    return decrypteData;
                }
            }
            return new HashKeyDecoded2 { user_key_msg = "N" };
        }

        public Boolean LoadBase64(string base64, string imagename, string SLIPUPLOAD)
        {
            try
            {

                // convert string to stream
                byte[] buffer = Convert.FromBase64String(base64);
                MemoryStream ms = new MemoryStream(buffer);
                //write to file
                FileStream file = new FileStream(SLIPUPLOAD + "\\" + imagename + ".jpeg", FileMode.Create, FileAccess.Write);
                ms.WriteTo(file);
                file.Close();
                ms.Close();
            }
            catch (Exception ex)
            {
                return false;

            }
            return true;

        }

        public string decryptYesBankAepsRequest(string cipherText)
        {
            //  YesBankAEPSDecryptedPaynnowRequest obj = new YesBankAEPSDecryptedPaynnowRequest();

            string decryptedData = Decrypt(cipherText);

            try
            {
                /*
                obj = JsonConvert.DeserializeObject<YesBankAEPSDecryptedPaynnowRequest>(decryptedData);
                return obj;
                */

                string json = decryptedData;

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "decryptYesBankAepsRequest" + "  <................>\r\n" + json);

                // var intermediateJson = JsonConvert.DeserializeObject<string>(json);

                return json;
            }
            catch (Exception e)
            {
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "Exception Block " + "  <................>\r\n" + e.ToString());
                return "";
            }

            return "";

        }

        public string decryptYesBankAepsRequest2(string cipherText)
        {
            YesBankAEPSDecryptedPaynnowRequest obj = new YesBankAEPSDecryptedPaynnowRequest();

            string decryptedData = Decrypt(cipherText);



            return decryptedData;

        }

        public string[] getTokenDetailsFromEnryptedData(string cipherText)
        {

            string decryptedData = Decrypt(cipherText);

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "getTokenDetailsFromEnryptedData" + "  <................>\r\n" + decryptedData);

            if (decryptedData.Contains("|"))
            {
                var returnRes = decryptedData.Split('|');
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "getTokenDetailsFromEnryptedData" + "  <................>\r\n" + JsonConvert.SerializeObject(returnRes));
                return returnRes;
            }

            return new string[] { };

        }


    }
}



