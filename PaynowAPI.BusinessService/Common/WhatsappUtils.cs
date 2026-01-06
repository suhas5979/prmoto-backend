using Newtonsoft.Json;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Common
{
    public class WhatsappUtils
    {


        public string executeWhatsappTemplate(string url, string TOKEN, string templateName ,  List<string> contacts, List<string> parameters, List<string> headerParameter , string languageCode)
        {

            var components = new List<WhatsappExecuteTemplateAPIRequest.Component>();
            var headerComponents = new List<WhatsappExecuteTemplateAPIRequest.Component>();

            var parameters2 = new List<WhatsappExecuteTemplateAPIRequest.Parameter>();
            var headerParameters2 = new List<WhatsappExecuteTemplateAPIRequest.Parameter>();

            foreach (var e in parameters)
            {
                parameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                {
                    type = "text",
                    text = e
                });
            }


            foreach (var e in headerParameter)
            {
                if (e.Contains(".png"))
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "image",
                        image = new WhatsappExecuteTemplateAPIRequest.ImageTemplateParameterImage
                        {
                            link = e
                        }
                    });
                }else if (e.StartsWith("1") || e.StartsWith("2") || e.StartsWith("3") || e.StartsWith("4") || e.StartsWith("5") || e.StartsWith("6") || e.StartsWith("7") || e.StartsWith("8") || e.StartsWith("9") || e.StartsWith("0") )
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "video",
                        video = new WhatsappExecuteTemplateAPIRequest.TemplateParameterVideo
                        {
                            id = e
                        }
                    });
                }
                else
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "text",
                        text = e
                    });
                }
            }
            if(headerParameters2.Count() > 0)
            {
                components.Add(new WhatsappExecuteTemplateAPIRequest.Component
                {
                    parameters = headerParameters2,
                    type = "header"
                });
            }

            if (parameters2.Count() > 0)
            {
                components.Add(new WhatsappExecuteTemplateAPIRequest.Component
                {
                    parameters = parameters2,
                    type = "body"
                });
            }



            var contactFiltered = contacts.Select(cont => cont.Replace(" ", "")).ToList();
            // Build JSON object
            var req = new WhatsappExecuteTemplateAPIRequest
            {
                messaging_product = "whatsapp",
                type = "template",
                template = new WhatsappExecuteTemplateAPIRequest.Template
                {
                    components = components,
                    language = new WhatsappExecuteTemplateAPIRequest.Language
                    {
                        code = languageCode,
                    },
                    name = templateName
                },
                to = contactFiltered
            };

            // Convert object to JSON
            var payload = JsonConvert.SerializeObject(req, Formatting.Indented);

            UtilFunction utilFunction = new UtilFunction();
            CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "NEW REQUEST" + "  <................>\r\n" + payload);

            return utilFunction.PostMethod4(url, TOKEN, payload);

        }

        public string executeWhatsappTemplateV1(string url, string TOKEN, string templateName, List<string> contacts, List<string> parameters, List<string> headerParameter, string languageCode,string format)
        {

            var components = new List<WhatsappExecuteTemplateAPIRequest.Component>();
            var headerComponents = new List<WhatsappExecuteTemplateAPIRequest.Component>();

            var parameters2 = new List<WhatsappExecuteTemplateAPIRequest.Parameter>();
            var headerParameters2 = new List<WhatsappExecuteTemplateAPIRequest.Parameter>();

            foreach (var e in parameters)
            {
                parameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                {
                    type = "text",
                    text = e
                });
            }


            foreach (var e in headerParameter)
            {
                if (e.Contains(".png"))
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "image",
                        image = new WhatsappExecuteTemplateAPIRequest.ImageTemplateParameterImage
                        {
                            link = e
                        }
                    });
                }
                else if (format == "video")
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "video",
                        video = new WhatsappExecuteTemplateAPIRequest.TemplateParameterVideo
                        {
                            id = e
                        }
                    });
                }else if (format == "document")
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "document",
                        document = new WhatsappExecuteTemplateAPIRequest.TemplateParameterDocument
                        {
                            id = e
                        }
                    });
                }
                else if (e.StartsWith("1") || e.StartsWith("2") || e.StartsWith("3") || e.StartsWith("4") || e.StartsWith("5") || e.StartsWith("6") || e.StartsWith("7") || e.StartsWith("8") || e.StartsWith("9") || e.StartsWith("0"))
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "video",
                        video = new WhatsappExecuteTemplateAPIRequest.TemplateParameterVideo
                        {
                            id = e
                        }
                    });
                }
                else
                {
                    headerParameters2.Add(new WhatsappExecuteTemplateAPIRequest.Parameter
                    {
                        type = "text",
                        text = e
                    });
                }
            }
            if (headerParameters2.Count() > 0)
            {
                components.Add(new WhatsappExecuteTemplateAPIRequest.Component
                {
                    parameters = headerParameters2,
                    type = "header"
                });
            }

            if (parameters2.Count() > 0)
            {
                components.Add(new WhatsappExecuteTemplateAPIRequest.Component
                {
                    parameters = parameters2,
                    type = "body"
                });
            }



            var contactFiltered = contacts.Select(cont => cont.Replace(" ", "")).ToList();
            // Build JSON object
            var req = new WhatsappExecuteTemplateAPIRequest
            {
                messaging_product = "whatsapp",
                type = "template",
                template = new WhatsappExecuteTemplateAPIRequest.Template
                {
                    components = components,
                    language = new WhatsappExecuteTemplateAPIRequest.Language
                    {
                        code = languageCode,
                    },
                    name = templateName
                },
                to = contactFiltered
            };

            // Convert object to JSON
            var payload = JsonConvert.SerializeObject(req, Formatting.Indented);

            UtilFunction utilFunction = new UtilFunction();
            CommonFunction.WriteLog("C:\\NotificationLogs\\", "Utility", "NEW REQUEST" + "  <................>\r\n" + payload);

            return utilFunction.PostMethod4(url, TOKEN, payload);

        }

        private bool ContainOnlyDigits(string input)
        {
            bool containsNumbers = true;
            if (!Regex.IsMatch(input, @"/d"))
            {
                containsNumbers = false;
            }
            return containsNumbers;
        }
        public string createWhatsappTemplate(string url, string TOKEN,  string payload)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.PostMethod4(url, TOKEN, payload);

        }

        public string createWhatsappImageTemplate1(string url, string TOKEN)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.PostMethod4(url, TOKEN, "");

        }

        public string createWhatsappImageTemplate2(string url, string TOKEN, string image,string contentType= "image/png")
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.PostMethodBinary(url, TOKEN, image, contentType);

        }

        public async Task<MediaUploadMetaResponse> uploadMediaAsync(string url, string TOKEN, string image, string mediaType = "video")
        {

            UtilFunction utilFunction = new UtilFunction();

            string apiResponse =  await utilFunction.PostMethodFormDataFileUpload(url, TOKEN, image, mediaType);

            var response = JsonConvert.DeserializeObject<MediaUploadMetaResponse>(apiResponse);

            return response;

        }

        public string editWhatsappTemplate(string url, string TOKEN, string payload)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.PostMethod4(url, TOKEN, payload);

        }

        public string sendMessage(string url, string TOKEN, string payload)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.PostMethod4(url, TOKEN, payload);

        }

        public static string RemoveEmojis(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var result = new StringBuilder();
            foreach (var ch in input.Normalize(NormalizationForm.FormD))
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch);
                if (unicodeCategory != System.Globalization.UnicodeCategory.OtherSymbol &&
                    unicodeCategory != System.Globalization.UnicodeCategory.Surrogate &&
                    unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    result.Append(ch);
                }
            }
            return result.ToString().Normalize(NormalizationForm.FormC);
        }

        public static string formatAddress(WhatsappOrderAddressFormValuesRequest addressJsonDecoded)
        {
            var addressString = "";
            /*
            if (addressJsonDecoded.values != null && addressJsonDecoded.values.house_number != null && addressJsonDecoded.values.house_number != "")
            {
                addressString += " House No. " + addressJsonDecoded.values.house_number + ",";
            }

            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.floor_number != null && addressJsonDecoded.values.floor_number != "")
            {
                addressString += " Floor No. " + addressJsonDecoded.values.floor_number + ",";
            }
                        */
            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.building_name != null && addressJsonDecoded.values.building_name != "")
            {
                addressString += " " + addressJsonDecoded.values.building_name + ",";
            }
            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.address != null && addressJsonDecoded.values.address != "")
            {
                addressString += " " + addressJsonDecoded.values.address + ",";
            }
            if (addressJsonDecoded.values != null && addressJsonDecoded.values.landmark_area != null && addressJsonDecoded.values.landmark_area != "")
            {
                addressString += " " + addressJsonDecoded.values.landmark_area + ",";
            }
            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.city != null && addressJsonDecoded.values.city != "")
            {
                addressString += " " + addressJsonDecoded.values.city + ",";
            }
            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.state != null && addressJsonDecoded.values.state != "")
            {
                addressString += " " + addressJsonDecoded.values.state + "";
            }
            if (addressJsonDecoded.values != null &&  addressJsonDecoded.values.in_pin_code != null && addressJsonDecoded.values.in_pin_code != "")
            {
                addressString += " " + addressJsonDecoded.values.in_pin_code;
            }
            return addressString;
        }

        public string whatsappTemplates(string url, string TOKEN)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.GetMethod(url, TOKEN);

        }

        public string whatsappPerticularTemplates(string url, string TOKEN)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.GetMethod(url, TOKEN);

        }

        public string whatsappDeleteTemplate(string url, string TOKEN)
        {

            UtilFunction utilFunction = new UtilFunction();

            return utilFunction.DeleteMethod(url, TOKEN);

        }

        public string createTemplatePayLoads(string template_id , string[] vars)
        {
            string payload = "";
            if (template_id == "catelog_shoot")
            {
                var apiRequest = new WhatsappHiReplyAPIRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",

                    interactive = new WhatsappHiReplyAPIRequest.Interactive
                    {
                        type = "catalog_message",
                        body = new WhatsappHiReplyAPIRequest.Body
                        {
                            text = vars[1]
                        },
                        action = new WhatsappHiReplyAPIRequest.Action
                        {
                            name = "catalog_message"
                        },
                        footer = new WhatsappHiReplyAPIRequest.Footer
                        {
                            text = "Best grocery deals on WhatsApp!"
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };

                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "business_services_options")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("new_order"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "new-order",
                            title = "Place New Order"
                        }
                    });
                }
                if (orderTypes.Contains("last_order"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "last-order",
                            title = "Last Order Details"
                        }
                    });
                }
                if (orderTypes.Contains("table_reservation"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "table-reservation",
                            title = "Table Reservation"
                        }
                    });
                }
                if (orderTypes.Contains("feedback."))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "feedback",
                            title = "Feedback"
                        }
                    });
                }
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[2]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "business_services_options_2")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("new_appointment"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "new-appointment",
                            title = "New Appointment"
                        }
                    });
                }
                if (orderTypes.Contains("last_appointment"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "last-appointment",
                            title = "Last Appointment"
                        }
                    });
                }
                if (orderTypes.Contains("call_now"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "call-now",
                            title = "Call Now"
                        }
                    });
                }
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[2]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if(template_id == "order_type_options")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("home_delivery"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "home-delivery-selection",
                            title = "Home Delivery"
                        }
                    });
                }
                if (orderTypes.Contains("dinning"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "dining-selection",
                            title = "Dining"
                        }
                    });
                }
                if (orderTypes.Contains("takeway"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "takeway-selection",
                            title = "Takeway"
                        }
                    });
                }

                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        /*
                        header = new WhatsappHiReplyAPIRequest.Header
                        {
                            text = "Please Select Your Prefrence",
                            type = "text"
                        },
                    */
                        body = new RequestAddressMetaBody
                        {
                            text = "Please Select Your Prefrence"
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "order_type_options_v3")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("home_delivery"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "home-delivery-selection-v3",
                            title = "Home Delivery"
                        }
                    });
                }
               
                if (orderTypes.Contains("dinning"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "dining-selection-v3",
                            title = "Dining"
                        }
                    });
                }
                if (orderTypes.Contains("takeway"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "takeway-selection-v3",
                            title = "Takeway"
                        }
                    });
                }
                if (orderTypes.Contains("car_order"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "car-order-selection-v3",
                            title = "Order In Car"
                        }
                    });
                }
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        /*
                        header = new WhatsappHiReplyAPIRequest.Header
                        {
                            text = "Please Select Your Prefrence",
                            type = "text"
                        },
                    */
                        body = new RequestAddressMetaBody
                        {
                            text = vars[2]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "order_type_options_2")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("home_delivery"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "home-delivery-selection",
                            title = "Home Delivery"
                        }
                    });
                }
                if (orderTypes.Contains("dinning"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "dining-selection",
                            title = "Dining"
                        }
                    });
                }
                if (orderTypes.Contains("takeway"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "takeway-selection",
                            title = "Takeaway"
                        }
                    });
                }

                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        /*
                        header = new WhatsappHiReplyAPIRequest.Header
                        {
                            text = "Please Select Your Prefrence",
                            type = "text"
                        },
                    */
                        body = new RequestAddressMetaBody
                        {
                            text = vars[2]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "payment_mode_selection_options")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>();
                if (orderTypes.Contains("upi"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "upi-payment-mode-selection",
                            title = "UPI"
                        }
                    });
                }
                if (orderTypes.Contains("card"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "card-payment-mode-selection",
                            title = "CARD"
                        }
                    });
                }
                if (orderTypes.Contains("cash"))
                {
                    reqButtons.Add(new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "cash-payment-mode-selection",
                            title = "CASH"
                        }
                    });
                }
                string message = string.Format("Hello {0}, \nThank you for choosing our services! Please let us know your preferred payment mode to proceed with your order. \nKindly choose the prefered payment option.Let us know if you have any questions! \nThank you. 😊",vars[2]);
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        body = new RequestAddressMetaBody
                        {
                            text = message
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "message_shoot")
            {
                var apiRequest2 = new SendInstantMessageAPIRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    text = new SendInstantMessageAPIRequest.SendInstantMessageAPIText
                    {
                        body = vars[1],
                        preview_url = true,
                    },
                    to = vars[0],
                    type = "text"
                };

                payload = JsonConvert.SerializeObject(apiRequest2);
            }
            else if (template_id == "dinning_order_accepted")
            {
                var orderTypes = vars[1];
                var reqButtons = new List<RequestAddressButton>() {
                new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "order-again",
                            title = "Add Items"
                        }
                    },
                new RequestAddressButton
                    {
                        type = "reply",
                        reply = new RequestAddressButtonReply
                        {
                            id = "process-billing",
                            title = "Process Bill"
                        }
                    }
                };

                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = reqButtons
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "customize_your_test")
            {
                var spiceSection = new RequestAddressMetaSection
                {
                    title = "Spicy",
                    rows = new List<RequestAddressMetaSectionRow>()
                        {
                            new RequestAddressMetaSectionRow
                            {
                                id = "less_spicy",
                                title = "Less Spicy",
                                description = "Very little spice, gentle and easygoing."
                            },
                             new RequestAddressMetaSectionRow
                            {
                                id = "medium_spicy",
                                title = "Medium Spicy",
                                description = "A balanced spice with a slight kick."
                            },
                               new RequestAddressMetaSectionRow
                            {
                                id = "more_spicy",
                                title = "More Spicy",
                                description = "Bold heat that adds a noticeable punch."
                            },
                              new RequestAddressMetaSectionRow
                            {
                                id = "hot_spicy",
                                title = "Hot",
                                description = "Strong spicy that brings serious warmth."
                            }
                        }
                };
                var sweetsSection = new RequestAddressMetaSection
                {
                    title = "Sweet",
                    rows = new List<RequestAddressMetaSectionRow>()
                        {
                            new RequestAddressMetaSectionRow
                            {
                                id = "less_sweet",
                                title = "Barely Sweet",
                                description = "Just a hint of sweetness, subtle and light."
                            },
                             new RequestAddressMetaSectionRow
                            {
                                id = "medium_sweet",
                                title = "Mildly Sweet",
                                description = "Gentle sweetness, enough to be noticed."
                            },
                               new RequestAddressMetaSectionRow
                            {
                                id = "more_sweet",
                                title = "Very Sweet",
                                description = "Bold sweetness for those with a sweet tooth."
                            }
                        }
                };

                var sections = new List<RequestAddressMetaSection>() {
                    spiceSection,
                    sweetsSection

                };

                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "list",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            button = "Customize",
                            sections = sections
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };
                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "address_form")
            {
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "address_message",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            name = "address_message",
                            parameters = new RequestAddressMetaParameters
                            {
                                country = vars[2],
                                values = new RequestAddressMetaValues
                                {
                                    name = "",
                                    phone_number = vars[0]
                                }
                            }
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };

                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "order_tracking_options")
            {
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "button",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            buttons = new List<RequestAddressButton>
                                        {
                                                 new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-picked-button",
                                                    title = "Picked"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-delivered-button",
                                                    title = "Delivered"
                                                }
                                            },
                                            new RequestAddressButton
                                            {
                                                type = "reply",
                                                reply = new RequestAddressButtonReply{
                                                    id = "delivery-not-delivered-button",
                                                    title = "Not Delivered"
                                                }
                                            }
                                        }
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };

                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "order_flow_send")
            {
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "flow",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            name = "flow",
                            parameters = new RequestAddressMetaParameters
                                        {
                                                 flow_message_version = vars[12],
                                                 flow_token = vars[2],
                                                 flow_id = vars[3],
                                                 flow_cta = vars[4],
                                                 flow_action = vars[5],
                                                 flow_action_payload = new FlowActionPayload { 
                                                    screen = vars[6],
                                                    data = new FlowData
                                                    {
                                                        subtotal = vars[7],
                                                        delivery_fee = vars[8],
                                                        other_fee = vars[9],
                                                        taxes = vars[10],
                                                        total = vars[11]
                                                    }
                                                 }
                                        }
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };

                payload = JsonConvert.SerializeObject(apiRequest);
            }
            else if (template_id == "address_flow_send")
            {
                var apiRequest = new RequestAddressMetaRequest
                {
                    messaging_product = "whatsapp",
                    recipient_type = "individual",
                    interactive = new RequestAddressMetaInteractive
                    {
                        type = "flow",
                        body = new RequestAddressMetaBody
                        {
                            text = vars[1]
                        },
                        action = new RequestAddressMetaAction
                        {
                            name = "flow",
                            parameters = new RequestAddressMetaParameters
                            {
                                flow_message_version = vars[7],
                                flow_token = vars[2],
                                flow_id = vars[3],
                                flow_cta = vars[4],
                                flow_action = vars[5],
                                flow_action_payload = new FlowActionPayload
                                {
                                    screen = vars[6]
                                }
                            }
                        }
                    },
                    to = vars[0],
                    type = "interactive"
                };

                payload = JsonConvert.SerializeObject(apiRequest);
            }
            return payload;
        }

    }
}
