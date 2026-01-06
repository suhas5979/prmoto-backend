using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.Doordash;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Common
{
    public class IDFCPayoutUtil
    {

        public string generateToken()
        {
            string responseString;
            try
            {
                var accessKey = new Dictionary<string, string>{
                      {"developer_id", "80f343af-a7b3-4bf1-be24-0f10d6086d07"},
                      {"key_id", "931501aa-fcae-4134-9f4f-8916551eee9a"},
                      {"signing_secret", "CcIgZYNt3s7zIlJzCRP4siTHoudthTZp8cZM0Z8BCMw"}
                    };

                var decodedSecret = Base64UrlEncoder.DecodeBytes(accessKey["signing_secret"]);
                var securityKey = new SymmetricSecurityKey(decodedSecret);
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.RsaSha256);
                var header = new JwtHeader(credentials);
                header["dd-ver"] = "DD-JWT-V1";

                var payload = new JwtPayload(
                    issuer: accessKey["developer_id"],
                    audience: "doordash",
                    claims: new List<Claim> { new Claim("kid", accessKey["key_id"]) },
                    notBefore: null,
                    expires: System.DateTime.UtcNow.AddSeconds(300),
                    issuedAt: System.DateTime.UtcNow);

                var securityToken = new JwtSecurityToken(header, payload);
                var token = new JwtSecurityTokenHandler().WriteToken(securityToken);

                responseString = token;
            }
            catch (Exception ex)
            {
                return "N";
            }


            return responseString;
        }

        public string generateToken2()
        {
            string responseString;
            try
            {
                var accessKey = new Dictionary<string, string>{
                      {"developer_id", "80f343af-a7b3-4bf1-be24-0f10d6086d07"},
                      {"key_id", "931501aa-fcae-4134-9f4f-8916551eee9a"},
                      {"signing_secret", "CcIgZYNt3s7zIlJzCRP4siTHoudthTZp8cZM0Z8BCMw"}
                    };

                var decodedSecret = Base64UrlEncoder.DecodeBytes(accessKey["signing_secret"]);
                var securityKey = new SymmetricSecurityKey(decodedSecret);
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
                var header = new JwtHeader(credentials);
                header["dd-ver"] = "DD-JWT-V1";

                var payload = new JwtPayload(
                    issuer: accessKey["developer_id"],
                    audience: "doordash",
                    claims: new List<Claim> { new Claim("kid", accessKey["key_id"]) },
                    notBefore: null,
                    expires: System.DateTime.UtcNow.AddSeconds(300),
                    issuedAt: System.DateTime.UtcNow);

                var securityToken = new JwtSecurityToken(header, payload);
                var token = new JwtSecurityTokenHandler().WriteToken(securityToken);

                responseString = token;
            }
            catch (Exception ex)
            {
                return "N";
            }


            return responseString;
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
                        CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "DOORDASH_SERVER", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\RajnishTyagi\\Log\\", "RAZORPAY_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
            }
            catch (Exception ex)
            {
                // objLogic.LogWrite("BUMPPY ERROR  : " + ex.ToString(), "_DIRECT_PAYOUT");
                return ex.Message;
            }
            return responseString;
        }

        public string fetchQuote(string url, string external_delivery_id, string pickup_address,
            string pickup_business_name, string pickup_phone_number, string pickup_external_business_id, string pickup_external_store_id, string dropoff_address)
        {
            var token = generateToken();

            var createQuoteRequest = new CreateQuoteRequest
            {
                external_delivery_id = external_delivery_id,
                locale = "en-US",
                order_fulfillment_method = "standard",
                origin_facility_id = "MERCHANTA-CA-1",
                pickup_address = pickup_address,
                pickup_business_name = pickup_business_name,
                pickup_phone_number = pickup_phone_number,
                pickup_instructions = "Go to the bar for pick up.",
                pickup_reference_tag = "Order number 61",
                pickup_external_business_id = pickup_external_business_id,
                pickup_external_store_id = pickup_external_store_id,
                pickup_verification_metadata = new PickupVerificationMetadata
                {
                    verification_type = "SCAN_BARCODE",
                    verification_code = "12345",
                    verification_format = "CODE_39"
                },
                dropoff_address = dropoff_address,
                dropoff_business_name = "The Avery Condominium",
                dropoff_location = new DropoffLocation
                {
                    lat = 123.1312343,
                    lng = -37.2144343
                },
                dropoff_phone_number = "+16505555555",
                dropoff_instructions = "Enter gate code 1234 on the callbox.",
                dropoff_contact_given_name = "John",
                dropoff_contact_family_name = "Doe",
                dropoff_contact_send_notifications = true,
                dropoff_options = new DropoffOptions
                {
                    signature = "required",
                    id_verification = "required",
                    proof_of_delivery = "photo_required"
                },
                dropoff_address_components = new DropoffAddressComponents
                {
                    street_address = "901 Market Street",
                    sub_premise = "Apt. 121",
                    city = "San Francisco",
                    state = "CA",
                    zip_code = 94103,
                    country = "US"
                },
                dropoff_pin_code_verification_metadata = new DropoffPinCodeVerificationMetadata
                {
                    pin_code_type = "customer_phone_number",
                    pin_code_value = "1234"
                },
                shopping_options = new ShoppingOptions
                {
                    payment_method = "red_card",
                    payment_barcode = "12345",
                    payment_gift_cards = new List<string> { "123443434", "123443435" },
                    ready_for_pickup_by = DateTime.Parse("2024-10-23T14:20:28Z"),
                    dropoff_contact_loyalty_number = "1234-5678-9876-5432-1"
                },
                order_value = 1999,
                items = new List<Item>
                                {
                                    new Item
                                    {
                                        name = "Mega Bean and Cheese Burrito",
                                        description = "Mega Burrito contains the biggest beans of the land with extra cheese.",
                                        quantity = 2,
                                        external_id = "123-123443434b",
                                        external_instance_id = 12,
                                        volume = 5.3,
                                        weight = 2.8,
                                        length = 2.8,
                                        width = 2.8,
                                        height = 2.8,
                                        price = 1000,
                                        barcode = 12342830041,
                                        adjustment_details = new AdjustmentDetails
                                        {
                                            addition_source = "dasher"
                                        }
                                    }
                                },
                contactless_dropoff = false,
                action_if_undeliverable = "return_to_pickup",
                tip = 599,
                order_contains = new OrderContains
                {
                    alcohol = false,
                    pharmacy_items = false,
                    age_restricted_pharmacy_items = false,
                    tobacco = false,
                    hemp = false,
                    otc = false
                },
                dasher_allowed_vehicles = new List<string> { "car", "bicycle", "walking" },
                dropoff_requires_signature = false,
                dropoff_cash_on_delivery = 1999,
                order_route_items = new List<string> { "check" }
            };
            string requestUrl = "https://openapi.doordash.com/drive/v2/quotes";

            var payload = JsonConvert.SerializeObject(createQuoteRequest);
            return PostMethod1(url, token, payload);
            return "";
        }

        public string PutMethod(string url, string BASIC_AUTH, string jsonPayload)
        {
            string responseString;

            CommonFunction.WriteLog("C:\\NotificationLogs\\Log\\", "DOORDASH_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(jsonPayload));

            try
            {
                string data = jsonPayload;
                System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                WebRequest myReq = WebRequest.Create(url);
                myReq.Method = "PUT";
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



                CommonFunction.WriteLog("C:\\NotificationLogs\\Log\\", "DOORDASH_SERVER", "PostMethod2" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));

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
                        CommonFunction.WriteLog("C:\\NotificationLogs\\Log\\", "DOORDASH_SERVER", "Bad Request Response" + "  <................>\r\n" + JsonConvert.SerializeObject(responseString));
                        return responseString;
                    }
                }

                CommonFunction.WriteLog("C:\\NotificationLogs\\Log\\", "DOORDASH_SERVER", "WebException" + "  <................>\r\n" + webEx.Message);
                return "WebException: " + webEx.Message;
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
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                return "N";
            }
            return responseString;
        }

        public string PostMethodBinary(string url, string TOKEN, string fileUrl)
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
                request.ContentType = "image/png";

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
            catch (Exception ex)
            {
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "PostMethod4 EXCEPTION" + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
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



    }
}



