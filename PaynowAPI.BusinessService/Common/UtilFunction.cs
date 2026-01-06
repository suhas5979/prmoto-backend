using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PaynowAPI.BusinessService.Common
{
    public class UtilFunction
    {




        public string sendSMSAirtel(string mobile, string templateId, SmsConfig smsConfig, string[] vars)
        {
            string AIRTEL_SMS_URL = smsConfig.AIRTEL_SMS_URL;
            string AIRTEL_CUSTOMER_ID = smsConfig.AIRTEL_CUSTOMER_ID;
            string AIRTEL_ENTITY_ID = smsConfig.AIRTEL_ENTITY_ID;
            string AIRTEL_SOURCE_ADDRESS = smsConfig.AIRTEL_SOURCE_ADDRESS;
            string AIRTEL_MESSAGE_TYPE = smsConfig.AIRTEL_MESSAGE_TYPE;
            string AIRTEL_BASIC_AUTH = smsConfig.AIRTEL_BASIC_AUTH;

            string text = getSMSFromtemplateId(templateId, vars);
            SmsPayload obj = new SmsPayload
            {
                customerId = AIRTEL_CUSTOMER_ID,
                destinationAddress = new List<string> { mobile },
                message = text,
                sourceAddress = AIRTEL_SOURCE_ADDRESS,
                messageType = AIRTEL_MESSAGE_TYPE,
                dltTemplateId = templateId,
                entityId = AIRTEL_ENTITY_ID
            };
            // String payload = "{\r\n \"customerId\": \""+ AIRTEL_CUSTOMER_ID + "\",\r\n    \"destinationAddress\": [\r\n        \""+ mobile + "\"\r\n    ],\r\n    \"message\": \""+ text + "\",\r\n    \"sourceAddress\": \"BUMPPY\",\r\n    \"messageType\": \"SERVICE_IMPLICIT\",\r\n    \"dltTemplateId\": \""+ templateId + "\",\r\n    \"entityId\": \""+AIRTEL_ENTITY_ID+"\"\r\n}";

            string payload = JsonConvert.SerializeObject(obj);
            return PostMethod(AIRTEL_SMS_URL, AIRTEL_BASIC_AUTH, payload);

        }

        public string sendEmailSendGrid(string url, string TOKEN, string emailid, string subject, string content)
        {


            // Build JSON object
            var personalizations = new List<Personalization>
        {
            new Personalization
            {
                to = new List<To>
                {
                    new To
                    {
                        email = emailid
                    }
                }
            }
        };

            var message = new SendGridV3SendEmail
            {
                personalizations = personalizations,
                from = new From
                {
                    email = "admin@bumppy.com"
                },
                subject = subject,
                content = new List<Content>
            {
                new Content
                {
                    type = "text/plain",
                    value = content
                }
            }
            };

            // Convert object to JSON
            var payload = JsonConvert.SerializeObject(message, Formatting.Indented);

            return PostMethod4(url, TOKEN, payload);

        }

        public string getSMSFromtemplateId(string templateId, string[] vars)
        {
            string msg = "";
            switch (templateId)
            {
                case "1107165400211367602":
                    msg = "Your confirmation code is: " + vars[0] + " from " + vars[1] + " -BUMPPY";
                    break;
                case "1107161236177744110":
                    msg = "" + vars[0] + " is your One-Time-Password (OTP) to login at your BUMPPY account. It is valid for 10 mins. rgdr34jhgfdsa";
                    break;
                case "1107159495741019024":
                    msg = "OTP: " + vars[0] + " is your Bumppy app verification code";
                    break;
                case "1107159482699172012":
                    msg = "Transfer Rs." + vars[0] + " to " + vars[1] + " from your Bumppy Wallet. Wallet txn ID: " + vars[2] + "";
                    break;
                case "1107159482703123910":
                    msg = "Received Rs." + vars[0] + " from " + vars[1] + " in your Bumppy Wallet. Wallet txn ID: " + vars[3] + "";
                    break;
                //
                case "1107159482773942112":
                    msg = "Dear Customer , Thanks for Download Bumppy Media Mobile App . Please Enter the Re-feral Code and Earn Money";
                    break;
                case "1107165702209392825":
                    msg = "Your confirmation code is: " + vars[0] + " - BUMPPY -BUMPPY";
                    break;
                case "1107159482650090105":
                    msg = "Dear user(" + vars[0] + "), thanks to Participate in Event Your Bumppy login Details are username:" + vars[1] + ",password:" + vars[2] + "";
                    break;
                case "1107166133166398730":
                    msg = "Dear " + vars[0] + ", Your profile is now created on our system. Username : " + vars[1] + ", password : " + vars[2] + " & Tpin: " + vars[3] + " Thanks " + vars[4] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133142676410":
                    msg = "Dear " + vars[0] + ", Your wallet credited with amount " + vars[1] + " Your current balance is " + vars[2] + " Thanks " + vars[3] + " - BUMPPY -BUMPPY";
                    break;
                //
                case "1107166133226099263":
                    msg = "Dear " + vars[0] + ", Your TPIN is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133181473067":
                    msg = "Dear " + vars[0] + ", Your password is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133234673914":
                    msg = "Dear " + vars[0] + ", Your MPIN is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133112378706":
                    msg = "Dear " + vars[0] + ", You have requested for reset password and Reset Password is " + vars[1] + " From " + vars[2] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133242891405":
                    msg = "Dear " + vars[0] + ", Your Fund Request var for Rs. " + vars[1] + " has been Approved. Thanks " + vars[2] + " - BUMPPY -BUMPPY";
                    break;
                //
                case "1107166133266340459":
                    msg = "Dear " + vars[0] + ", Your account has been credited with Rs. " + vars[1] + ", Your current balance is Rs. " + vars[2] + " Thanks " + vars[3] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166133250199253":
                    msg = "Dear " + vars[0] + ", Your Fund Request " + vars[1] + " for " + vars[2] + " has been Rejected. Thanks " + vars[3] + " - BUMPPY -BUMPPY";
                    break;
                case "1107166144595266880":
                    msg = "Dear " + vars[0] + ", Your TPIN is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " -BUMPPY";
                    break;
                case "1107168655942615418":
                    msg = "You need to call " + vars[0] + "" + vars[1] + " Helpline " + vars[2] + " for any query -BUMPPY";
                    break;
                case "1107166144607585266":
                    msg = "Dear " + vars[0] + ", Your Fund Request " + vars[1] + " for Rs. " + vars[2] + " has been Approved. Thanks " + vars[3] + " -BUMPPY";
                    break;

                //
                case "1107166144582549655":
                    msg = "Dear " + vars[0] + ", Your wallet credited with amount " + vars[1] + " Your current balance is " + vars[2] + " Thanks var -BUMPPY";
                    break;
                case "1107166144624625413":
                    msg = "Dear " + vars[0] + ", Your Password is " + vars[1] + " User Id is " + vars[2] + " T-pin is " + vars[3] + ". Thanks for being our partner. " + vars[4] + " -BUMPPY";
                    break;
                case "1107166144602521243":
                    msg = "Dear " + vars[0] + ", Your MPIN is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " -BUMPPY";
                    break;
                case "1107166144586888884":
                    msg = "Dear " + vars[0] + ", Your profile is now created on our system. Username : " + vars[1] + ", password : " + vars[2] + " & Tpin: " + vars[3] + " Thanks " + vars[4] + " -BUMPPY";
                    break;
                case "1107166144591277231":
                    msg = "Dear " + vars[0] + ", Your password is: " + vars[1] + ". Please do not share with anyone. Thanks " + vars[2] + " -BUMPPY";
                    break;
                case "1107168863067748130":
                    msg = "Your Txn of Amt " + vars[0] + " against " + vars[1] + " dated " + vars[2] + " at " + vars[3] + " is successful with Agent (" + vars[4] + "). Check link for more details " + vars[5] + ". -BUMPPY";
                    break;
                case "1107169466578388879":
                    msg = "Load Request Approved from BUMPPY PAYMENTS for amount "+vars[0]+" with REF No "+vars[1]+" kindly check. -BUMPPY";
                    break;

                case "1107169528426860733":
                    msg = "Thank you for being a valued member of our retail community. We appreciate your partnership! -BUMPPY";
                    break;

                case "1107169528419931719":
                    msg = "We want to express our sincere thanks for choosing to work with us. Your loyalty is truly appreciated! -BUMPPY";
                    break;

                case "1107169528431551648":
                    msg = "Your trust in us is what keeps us going. Thank you for being an essential part of our success. -BUMPPY";
                    break;

                case "1107169528496743020":
                    msg = "Your success is our success. Thanks for choosing Bumppy Payments! -BUMPPY";
                    break;
                case "1107169544788959119":
                    msg = "Ganesh Chaturthi kai es Pavitra avsar par Apko or Apke Parivar ko Bumppy Payments ki or se Hardik Shubhkamna! Ganpati Bappa Morya! Thanks for choosing Bumppy Payments! -BUMPPY";
                    break;
                case "1107169544963232650":
                    msg = "good Afternoon from Bumpy Payments!  Hope your day is running smoothly, just like our payments! Thanks for choosing Bumppy Payments! - BUMPPY";
                    break;
                case "1107169544959270431":
                    msg = "Good morning from Bumpy Payments!  May your day be filled with positivity and successful transactions! Thanks for choosing Bumppy Payments! - BUMPPY";
                    break;
                case "1107169708837671375":
                    msg = "New Credit Request Received from "+vars[0]+" for amount "+vars[1]+" with REF No "+vars[2]+" kindly check. -BUMPPY";
                    break;
                case "1107169708852581255":
                    msg = "Credit Request Approved by Admin for amount "+vars[0]+" with REF No "+vars[1]+" kindly check. -BUMPPY";
                    break;
                case "1107169708859732224":
                    msg = "Credit Request Rejected By Admin for amount "+vars[0]+" with REF No "+vars[1]+" kindly check. -BUMPPY";
                    break;

                case "1107169708919661586":
                    msg = "Reminder , Kindly Reverse the Amount "+vars[0]+" for Credit Request with REF no "+vars[1]+" -BUMPPY";
                    break;

                case "1107169959913780831":
                    msg = "Wishing you a Dhanteras full of joy, happiness, and the blessings of Lord Kubera. Have a prosperous year ahead. Thanks for choosing Bumppy Payments! - BUMPPY";
                    break;

                case "1107169959919587158":
                    msg = "We hope you have a healthy, prosperous, and blessed Diwali. A very happy Diwali to you and your family from Bumppy Payments! Thanks for choosing Bumppy Payments! - BUMPPY";
                    break;

                case "1107169959924413836":
                    msg = "May we all learn how to protect each other and share our sorrows to lessen them. Happy Govardhan Puja to you and your family from Bumppy Payments! Thanks for choosing Bumppy Payments!";
                    break;

                case "1107169959930736041":
                    msg = "Happiness, good health, success, and prosperity is all that a sister wishes for her brother. May you all have a Happy Bhai Dooj from Bumppy Payments! Thanks for choosing Bumppy Payments! - BUMPPY";
                    break;

                default:
                    msg = "No Template";
                    break;
            }
            return msg;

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
            catch (WebException webEx)
            {
                if (webEx.Response is HttpWebResponse response)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest) // Handle 400 Bad Request
                    {
                        using (Stream receiveStream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                            {
                                responseString = reader.ReadToEnd();
                            }
                        }
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(webEx.ToString()));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                return "N";
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

            }
            return responseString;
        }

        public string PostMethod5(string url, string BASIC_AUTH)
        {
            string responseString;

            try
            {
                string data = "grant_type=client_credentials";

                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentLength = data.Length;
                myReq.ContentType = "application/x-www-form-urlencoded";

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
                // Log the error
                return ex.Message;
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));


            }
            return responseString;
        }


        public string PostMethod1(string url, string BASIC_AUTH, string jsonPayload)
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

                myReq.Headers.Add("Authorization", "Bearer " + BASIC_AUTH);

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

        public string PostMethod2(string url, string BASIC_AUTH, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\NotificationLogs\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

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
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));

                return ex.Message;
            }
            return responseString;
        }

        public string PostMethod3(string url, string[] headers, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "UTILITY", "PostMethod3" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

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



                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "UTILITY", "PostMethod3" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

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
            string responseString;
            try
            {

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 REQUEST" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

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

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (WebException webEx)
            {
                if (webEx.Response is HttpWebResponse response)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest) // Handle 400 Bad Request
                    {
                        using (Stream receiveStream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                            {
                                responseString = reader.ReadToEnd();
                            }
                        }
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public string PostMethodBinary(string url, string TOKEN, string fileUrl,string contentType = "image/png")
        {
            string responseString;
            try
            {

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 REQUEST" + "  <................>\r\n" + JsonConvert.SerializeObject(fileUrl));

                byte[] fileData;
                using (var webClient = new WebClient())
                {
                    fileData = webClient.DownloadData(fileUrl);
                }

                var request = (HttpWebRequest)WebRequest.Create(url);

                // Set Basic Authentication headers
                if (TOKEN != "")
                {
                    request.Headers["Authorization"] = $"OAuth {TOKEN}";
                }
                request.Headers["file_offset"] = "0";

                // Set the request method to POST
                request.Method = "POST";
                
                request.Headers.Add("file_offset", "0");
                request.ContentType = contentType;

                // Write the file data to the request stream
                using (var requestStream = request.GetRequestStream())
                {
                    requestStream.Write(fileData, 0, fileData.Length);
                    requestStream.Flush();
                    requestStream.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();
                using (var stream = response.GetResponseStream())
                {
                    using (var reader = new StreamReader(stream))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (WebException webEx)
            {
                if (webEx.Response is HttpWebResponse response)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest) // Handle 400 Bad Request
                    {
                        using (Stream receiveStream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                            {
                                responseString = reader.ReadToEnd();
                            }
                        }
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public async Task<string> PostMethodFormDataFileUpload(string url, string TOKEN, string fileUrl , string mediaType = "video")
        {
            string responseString = "";
            try
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 REQUEST" + "  <................>\r\n" + JsonConvert.SerializeObject(fileUrl));

                byte[] fileData;
                using (var webClient = new WebClient())
                {
                    fileData = await webClient.DownloadDataTaskAsync(fileUrl); // Download video from URL
                }

                if (fileData == null || fileData.Length == 0)
                {
                    throw new Exception("Downloaded file is empty.");
                }

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TOKEN);

                    using (var form = new MultipartFormDataContent())
                    {
                        if(mediaType== "video")
                        {
                            form.Add(new StringContent("whatsapp"), "messaging_product");
                            form.Add(new StringContent("video"), "type");

                            var fileContent = new ByteArrayContent(fileData);
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("video/mp4"); // Explicitly set content-type

                            form.Add(fileContent, "file", "video.mp4"); // Attach file
                        }
                        else
                        {
                            form.Add(new StringContent("whatsapp"), "messaging_product");
                            form.Add(new StringContent("document"), "type");

                            var fileContent = new ByteArrayContent(fileData);
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf"); // Explicitly set content-type

                            form.Add(fileContent, "file", "document.pdf"); // Attach file
                        }

                        HttpResponseMessage response = await client.PostAsync(url, form);
                        responseString = await response.Content.ReadAsStringAsync();

                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return "N";
            }

            return responseString;
        }

        public string PostMethodFormData(string url, string TOKEN, string param)
        {
            string responseString;

            try
            {

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData REQUEST" + "  <................>\r\n" + JsonConvert.SerializeObject(param));

                string boundary = "--------------------------" + DateTime.Now.Ticks.ToString("x");

                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentType = "multipart/form-data; boundary=" + boundary;

                myReq.Headers.Add("Authorization", "Bearer " + TOKEN);

                using (Stream requestStream = myReq.GetRequestStream())
                {
                    UTF8Encoding enc = new UTF8Encoding();

                    byte[] boundaryBytes = enc.GetBytes("--" + boundary + "\r\n");
                    requestStream.Write(boundaryBytes, 0, boundaryBytes.Length);

                    // Write the StringContent ("name" field)
                    string formDataHeader = $"Content-Disposition: form-data; name=\"name\"\r\n\r\n";
                    byte[] formDataHeaderBytes = enc.GetBytes(formDataHeader);
                    requestStream.Write(formDataHeaderBytes, 0, formDataHeaderBytes.Length);

                    byte[] nameBytes = enc.GetBytes(param);
                    requestStream.Write(nameBytes, 0, nameBytes.Length);

                    // Write the end boundary
                    byte[] trailer = enc.GetBytes("\r\n--" + boundary + "--\r\n");
                    requestStream.Write(trailer, 0, trailer.Length);
                }

                // Get the response
                WebResponse wr = myReq.GetResponse();
                using (Stream receiveStream = wr.GetResponseStream())
                {
                    using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                    {
                        responseString = reader.ReadToEnd();
                        Console.WriteLine(responseString);
                    }
                }


                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public string PostMethodFormData2(string url, string TOKEN, string param)
        {
            string responseString;

            try
            {

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData REQUEST" + "  <................>\r\n" + JsonConvert.SerializeObject(param));

                string boundary = "--------------------------" + DateTime.Now.Ticks.ToString("x");

                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentType = "multipart/form-data; boundary=" + boundary;

                myReq.Headers.Add("Authorization", "Bearer " + TOKEN);

                using (Stream requestStream = myReq.GetRequestStream())
                {
                    UTF8Encoding enc = new UTF8Encoding();

                    byte[] boundaryBytes = enc.GetBytes("--" + boundary + "\r\n");
                    requestStream.Write(boundaryBytes, 0, boundaryBytes.Length);

                    // Write the StringContent ("name" field)
                    string formDataHeader = $"Content-Disposition: form-data; name=\"url\"\r\n\r\n";
                    byte[] formDataHeaderBytes = enc.GetBytes(formDataHeader);
                    requestStream.Write(formDataHeaderBytes, 0, formDataHeaderBytes.Length);

                    byte[] nameBytes = enc.GetBytes(param);
                    requestStream.Write(nameBytes, 0, nameBytes.Length);

                    // Write the end boundary
                    byte[] trailer = enc.GetBytes("\r\n--" + boundary + "--\r\n");
                    requestStream.Write(trailer, 0, trailer.Length);
                }

                // Get the response
                WebResponse wr = myReq.GetResponse();
                using (Stream receiveStream = wr.GetResponseStream())
                {
                    using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                    {
                        responseString = reader.ReadToEnd();
                        Console.WriteLine(responseString);
                    }
                }


                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethodFormData EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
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

        public string PostMethodUrlEncoded(string url, Dictionary<string, string> request)
        {
            string responseString = string.Empty;

            try
            {
                string data = ConvertToUrlEncoded(request);

                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentType = "application/x-www-form-urlencoded";
                myReq.Timeout = -1; // Equivalent to MaxTimeout = -1
                byte[] byteArray = Encoding.UTF8.GetBytes(data);
                myReq.ContentLength = byteArray.Length;

                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(byteArray, 0, byteArray.Length);
                }

                using (HttpWebResponse wr = (HttpWebResponse)myReq.GetResponse())
                using (Stream receiveStream = wr.GetResponseStream())
                using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                {
                    responseString = reader.ReadToEnd();
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethodUrlEncoded" + "  <................>\r\n" + responseString);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return responseString;
        }

        public string DeleteMethod(string url, string TOKEN)
        {
            string responseString;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "DELETE";
                //  myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                if (TOKEN != "")
                {
                    myReq.Headers["Authorization"] = $"Bearer {TOKEN}";
                }

                UTF8Encoding enc = new UTF8Encoding();

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (WebException webEx)
            {
                if (webEx.Response is HttpWebResponse response)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest) // Handle 400 Bad Request
                    {
                        using (Stream receiveStream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                            {
                                responseString = reader.ReadToEnd();
                            }
                        }
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public string GetMethod(string url, string TOKEN)
        {
            string responseString;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "GET";
                //  myReq.ContentLength = data.Length;
                myReq.ContentType = "application/json; charset=UTF-8";

                if (TOKEN != "")
                {
                    myReq.Headers["Authorization"] = $"Bearer {TOKEN}";
                }

                UTF8Encoding enc = new UTF8Encoding();

                WebResponse wr = myReq.GetResponse();
                Stream receiveStream = wr.GetResponseStream();
                StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8);
                string content = reader.ReadToEnd();
                responseString = content;

                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD RESPONSE" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

            }
            catch (WebException webEx)
            {
                if (webEx.Response is HttpWebResponse response)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest) // Handle 400 Bad Request
                    {
                        using (Stream receiveStream = response.GetResponseStream())
                        {
                            using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                            {
                                responseString = reader.ReadToEnd();
                            }
                        }
                        CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "GET METHOD EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public string PostMethodMultipart(string url, string BASIC_AUTH, RunPaisaAPIRequestModel formData)
        {
            string responseString="";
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
                string requestBody = "beneficiaryName="+ formData.beneficiaryName +
                                     "&orderId="+ formData.orderId +
                                     "&amount="+ formData.amount +
                                     "&beneficiaryAccountNumber="+ formData.beneficiaryAccountNumber +
                                     "&beneficiaryIfscCode="+ formData.beneficiaryIfscCode +
                                     "&paymentMode="+ formData.paymentMode +
                                     "&callbackurl="+formData.callbackurl;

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

        public string unixToTimeStamp(long unixTimestamp)
        {
            DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).UtcDateTime; 
            string formattedDate = dateTime.ToString("yyyy-MM-dd HH:mm:ss");

            return formattedDate;
        }

        public string PostMethodUrlEncoded2(string url, Dictionary<string, string> headers, Dictionary<string, string> request)
        {
            string responseString = string.Empty;

            try
            {
                string data = ConvertToUrlEncoded(request);

                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(url);
                myReq.Method = "POST";
                myReq.ContentType = "application/x-www-form-urlencoded";
                myReq.Timeout = -1; // Equivalent to MaxTimeout = -1
                byte[] byteArray = Encoding.UTF8.GetBytes(data);
                myReq.ContentLength = byteArray.Length;

                foreach (var kvp in headers)
                {
                    myReq.Headers.Add(kvp.Key, kvp.Value);
                }

                using (Stream ds = myReq.GetRequestStream())
                {
                    ds.Write(byteArray, 0, byteArray.Length);
                }

                using (HttpWebResponse wr = (HttpWebResponse)myReq.GetResponse())
                using (Stream receiveStream = wr.GetResponseStream())
                using (StreamReader reader = new StreamReader(receiveStream, Encoding.UTF8))
                {
                    responseString = reader.ReadToEnd();
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "PAYNNOW_SERVER", "PostMethodUrlEncoded" + "  <................>\r\n" + responseString);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return responseString;
        }

        private string ConvertToUrlEncoded(Dictionary<string, string> request)
        {
            StringBuilder sb = new StringBuilder();
            foreach (var kvp in request)
            {
                if (sb.Length > 0)
                    sb.Append("&");

                sb.Append(HttpUtility.UrlEncode(kvp.Key) + "=" + HttpUtility.UrlEncode(kvp.Value));
            }
            return sb.ToString();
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

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "Time Diff  " + "  <................>\r\n" + timeDifference.TotalSeconds + " , "+timeDifference.Seconds + " , "+timeDifference.TotalMilliseconds + " , " + timeDifference.Milliseconds + JsonConvert.SerializeObject(timeDifference));

            return timeDifference.TotalSeconds >= -120 && timeDifference.TotalSeconds <= 120;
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

        public HashKeyDecoded2 decryptHashKey3(string cipherText)
        {
            HashKeyDecoded2 hashKeyDecoded = new HashKeyDecoded2
            {
                user_code = "",
                user_device = "",
                user_key_msg = "Invalid Hash Key",
                user_key_time = ""
            };

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "Encrypted " + "  <................>\r\n" + cipherText);

            string decryptedData = Decrypt(cipherText);

            
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Utility", "Decrypted " + "  <................>\r\n" + decryptedData);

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

        public HashKeyDecoded2 hashKeyCheck(string hashKey, string function = "", string url = "")
        {
            if (!string.IsNullOrEmpty(hashKey))
            {
                HashKeyDecoded2 decrypteData = decryptHashKey2(hashKey);
                if (decrypteData.user_key_msg == "Y")
                {
                    return decrypteData;
                }
            }
            return new HashKeyDecoded2 { user_key_msg = "N" };
        }

        public HashKeyDecoded2 hashKeyInsert(string hashKey, string function = "", string url = "")
        {
            if (!string.IsNullOrEmpty(hashKey))
            {
                HashKeyDecoded2 decrypteData = decryptHashKey3(hashKey);
                if (decrypteData.user_key_msg == "Y")
                {
                    return decrypteData;
                }
            }
            return new HashKeyDecoded2 { user_key_msg = "N" };
        }

        public Boolean LoadBase64(string base64, string imagename,string SLIPUPLOAD)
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



