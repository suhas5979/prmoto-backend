using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.NotificationRes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PaynowAPI.BusinessService.Common
{
    public class NotificationUtil
    {

        public NotificationResponse sendSMSAirtel(List<string> mobile, GetNotificationTemplatesByTriggerNameItem template, SmsConfig smsConfig, string[] vars)
        {
            string AIRTEL_SMS_URL = smsConfig.AIRTEL_SMS_URL;
            string AIRTEL_CUSTOMER_ID = smsConfig.AIRTEL_CUSTOMER_ID;
            string AIRTEL_ENTITY_ID = template.entity_id;
            string AIRTEL_SOURCE_ADDRESS = smsConfig.AIRTEL_SOURCE_ADDRESS;
            string AIRTEL_MESSAGE_TYPE = template.template_type;
            string AIRTEL_BASIC_AUTH = smsConfig.AIRTEL_BASIC_AUTH;

            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " sendSMSAirtel 1" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + "Japnaam");


            string text = prepareSMS(template.template_message, vars);
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " sendSMSAirtel 2" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + text);

            SmsPayload obj = new SmsPayload
            {
                customerId = AIRTEL_CUSTOMER_ID,
                destinationAddress = mobile,
                message = text,
                sourceAddress = AIRTEL_SOURCE_ADDRESS,
                messageType = AIRTEL_MESSAGE_TYPE,
                dltTemplateId = template.template_id,
                entityId = AIRTEL_ENTITY_ID
            };
            // String payload = "{\r\n \"customerId\": \""+ AIRTEL_CUSTOMER_ID + "\",\r\n    \"destinationAddress\": [\r\n        \""+ mobile + "\"\r\n    ],\r\n    \"message\": \""+ text + "\",\r\n    \"sourceAddress\": \"BUMPPY\",\r\n    \"messageType\": \"SERVICE_IMPLICIT\",\r\n    \"dltTemplateId\": \""+ templateId + "\",\r\n    \"entityId\": \""+AIRTEL_ENTITY_ID+"\"\r\n}";
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " sendSMSAirtel 3" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + text);
            string payload = JsonConvert.SerializeObject(obj);
            string strResponse =  PostMethod(AIRTEL_SMS_URL, AIRTEL_BASIC_AUTH, payload);

            NotificationResponse ret = new NotificationResponse
            {
                provider = "Airtel",
                response = strResponse,
                status = strResponse,
                text = text
            };

            return ret;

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
                    msg = "Load Request Approved from BUMPPY PAYMENTS for amount " + vars[0] + " with REF No " + vars[1] + " kindly check. -BUMPPY";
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
                    msg = "New Credit Request Received from " + vars[0] + " for amount " + vars[1] + " with REF No " + vars[2] + " kindly check. -BUMPPY";
                    break;
                case "1107169708852581255":
                    msg = "Credit Request Approved by Admin for amount " + vars[0] + " with REF No " + vars[1] + " kindly check. -BUMPPY";
                    break;
                case "1107169708859732224":
                    msg = "Credit Request Rejected By Admin for amount " + vars[0] + " with REF No " + vars[1] + " kindly check. -BUMPPY";
                    break;

                case "1107169708919661586":
                    msg = "Reminder , Kindly Reverse the Amount " + vars[0] + " for Credit Request with REF no " + vars[1] + " -BUMPPY";
                    break;

                default:
                    msg = "No Template";
                    break;
            }
            return msg;

        }

        public string prepareSMS(string template,string[] vars)
        {
            return replaceVars(template, vars);
        }

        static string replaceVars(string templateMessage, string[] vars)
        {

            string replacedString = templateMessage;
            for (int i = 0; i < vars.Length && replacedString.Contains("{#var#}"); i++)
            {
                string placeholder = "{#var#}";
                string newString = "";
                newString += replacedString.Substring(0, replacedString.IndexOf(placeholder)) + vars[i];
                newString += replacedString.Substring(replacedString.IndexOf(placeholder) + placeholder.Length, replacedString.Length- replacedString.IndexOf(placeholder) - placeholder.Length);
                // replacedString = replacedString.Substring(0, replacedString.IndexOf(placeholder)) + "" + replacedString.Substring(replacedString.IndexOf(placeholder)+placeholder.Length, replacedString.Length);
                // replacedString = replacedString.Re(placeholder, vars[i]);
                replacedString = newString;
              //  CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + replacedString);

            }

            return replacedString;
        }


        public string PostMethod(string url, string AIRTEL_BASIC_AUTH, string jsonPayload)
        {
            CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " PostMethod 1" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + jsonPayload);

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
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " PostMethod 2" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + responseString);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " PostMethod 3 Exception" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + ex.Message);

                return "N";
            }
          //  CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "Notification", " notification" + " " + System.DateTime.Now.ToString() + " IP:  <................>\r\n" + responseString);
            return responseString;
        }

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

        public class NotificationResponse
        {
            public string status { get; set; }
            public string response { get; set; }
            public string provider { get; set; }
            public string text { get; set; }
        }
    }
}
