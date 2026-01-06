using Newtonsoft.Json;
using PaynowAPI.Objects.Request.Order;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PaynowAPI.BusinessService.Common
{
    public class OrderUtils
    {
        public string createTaskPeckky(string url, Dictionary<string, string> payload,string sessionId)
        {

            UtilFunction utilFunction = new UtilFunction();

            Dictionary<string, string> headers = new Dictionary<string, string>
            {
                { "Cookie", "PHPSESSID="+sessionId+";" }
            };

            return utilFunction.PostMethodUrlEncoded2(url, headers, payload);

        }

        public static string GetMd5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert byte array to hex string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // "x2" = lowercase hex
                }
                return sb.ToString();
            }
        }

        public string createOrderSummary(string discount , string couponCode , decimal subtotal,string couponCodeDiscount , string loyaltyPointsOff , string deliveryFee , string deliveryDistance , decimal taxes , decimal total , string orderId)
        {

            string orderSummary = $"🧾 **Order Summary**:\n" +
                                        $"- 🛒 Subtotal: Rs.{subtotal:F2}\n";
            if (discount != "" && Convert.ToDecimal(discount) > 0)
            {
                orderSummary += $"- 💰 Discount: Rs.{discount:F2}\n";
            }
            if (couponCode != "")
            {
                orderSummary += $"- 💰 Coupon Code Discount : Rs.{couponCodeDiscount:F2}\n";
            }

            if (loyaltyPointsOff != "" && Convert.ToDecimal(loyaltyPointsOff) > 0)
            {
                orderSummary += $"- 💰 Loyalty Points Off : Rs.{loyaltyPointsOff:F2}\n";
            }

            if (deliveryFee != "" && Convert.ToDecimal(deliveryFee) > 0)
            {
                orderSummary += $"- 🚚 Delivery Fee ({deliveryDistance}) : Rs.{deliveryFee:F2}\n";
            }

            orderSummary += $"- 💰 Taxes: Rs.{taxes:F2}\n" +
                    // $"- 🏷️ Other Fees: Rs.{otherFees:F2}\n" +
                    "----------------------\n" +
                    $"**💵 Total: Rs.{total:F2}**\n";

            var orderDetailsLink = "https://catalog.anlook.com/receipt?orderid=" + GetMd5Hash(orderId);
            orderSummary += "order details : " + orderDetailsLink;

            return orderSummary;

        }

        public string createPaymentLinkPayload(string custMobile, string orderSummary, string qrLink , string paymentLink,bool actionButton = true)
        {

            if (actionButton)
            {
                if (qrLink != "")
                {
                    var apiRequest2 = new SendPaymentLinkAPIRequest
                    {
                        messaging_product = "whatsapp",
                        recipient_type = "individual",
                        to = custMobile,
                        type = "interactive",
                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                        {
                            type = "cta_url",

                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                            {
                                type = "image",
                                image = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIImage
                                {
                                    link = qrLink
                                }
                            },
                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                            {
                                text = orderSummary
                            },
                            /*
                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                            {
                                text = "Thank You."
                            },
                            */
                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                            {
                                name = "cta_url",
                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                {
                                    display_text = "Pay Now",
                                    url = paymentLink
                                }
                            }
                        }
                    };

                    var payload = JsonConvert.SerializeObject(apiRequest2);

                    return payload;
                }
                else
                {
                    var apiRequest2 = new SendPaymentLinkAPIRequest
                    {
                        messaging_product = "whatsapp",
                        recipient_type = "individual",
                        to = custMobile,
                        type = "interactive",
                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                        {
                            type = "cta_url",
                            /*
                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                            {
                                type = "text",
                                text = "Payment"
                            },
                            */
                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                            {
                                text = orderSummary
                            },
                            /*
                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                            {
                                text = "Thank You."
                            },
                            */
                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                            {
                                name = "cta_url",
                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                {
                                    display_text = "Pay Now",
                                    url = paymentLink
                                }
                            }
                        }
                    };

                    var payload = JsonConvert.SerializeObject(apiRequest2);

                    return payload;
                }
            }
            else
            {
                if (qrLink != "")
                {
                    var apiRequest2 = new SendPaymentLinkAPIRequest
                    {
                        messaging_product = "whatsapp",
                        recipient_type = "individual",
                        to = custMobile,
                        type = "interactive",
                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                        {
                            type = "cta_url",

                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                            {
                                type = "image",
                                image = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIImage
                                {
                                    link = qrLink
                                }
                            },
                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                            {
                                text = orderSummary
                            },
                            /*
                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                            {
                                text = "Thank You."
                            },
                            */
                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                            {
                                name = "cta_url",
                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                {
                                    display_text = "Pay Now",
                                    url = ""
                                }
                            }
                              
                        }
                    };

                    var payload = JsonConvert.SerializeObject(apiRequest2);

                    return payload;
                }
                else
                {
                    var apiRequest2 = new SendPaymentLinkAPIRequest
                    {
                        messaging_product = "whatsapp",
                        recipient_type = "individual",
                        to = custMobile,
                        type = "interactive",
                        interactive = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIInteractive
                        {
                            type = "cta_url",
                            /*
                            header = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIHeader
                            {
                                type = "text",
                                text = "Payment"
                            },
                            */
                            body = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIBody
                            {
                                text = orderSummary
                            },
                            /*
                            footer = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIFooter
                            {
                                text = "Thank You."
                            },
                        */
                            action = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIAction
                            {
                                name = "cta_url",
                                parameters = new SendPaymentLinkAPIRequest.SendPaymentLinkAPIParameters
                                {
                                    display_text = "Pay Now",
                                    url = ""
                                }
                            }
                                
                        }
                    };

                    var payload = JsonConvert.SerializeObject(apiRequest2);

                    return payload;
                }
            }
      
        

        }
    }
}
