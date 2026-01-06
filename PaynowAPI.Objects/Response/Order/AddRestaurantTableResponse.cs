using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class AddRestaurantTableSPResponse
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class GetRestaurantTableSPResponse
    {
        // id  tableNo  qrUrl    status  retaurentName whatsappNumber  message
        [Key]
        public string id { get; set; }
        public string tableNo { get; set; }
        public string qrUrl { get; set; }
        public string status { get; set; }
        public string retaurentName { get; set; }
        public string whatsappNumber { get; set; }
        public string message { get; set; }
        public string reservationStatus { get; set; }
        public string custName { get; set; }
        public string custMobile { get; set; }
        public string orderId { get; set; }
    }

    public class GetPendingOrdersSPResponse
    {
        [Key]
        public string order_id { get; set; }
        public string userid { get; set; }
    }

    public class GetDeliveryChargesSPResponse
    {
        // id  from_amt       to_amt    charges       gst  charge_type
        [Key]
        public string id { get; set; }
        public string from_amt { get; set; }
        public string to_amt { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string charge_type { get; set; }
    }

    public class GetDeliveryChargesAndDiscountResponse
    {
        public List<GetOrderDiscountSPResponse> discount { get; set; }
        public List<GetDeliveryChargesSPResponse> charges { get; set; }
    }


    public class GetOrderDiscountSPResponse
    {
        //  id  from_amt      to_amt   discount  discount_type  category  order_type
        [Key]
        public string id { get; set; }
        public string from_amt { get; set; }
        public string to_amt { get; set; }
        public string max_discount { get; set; }
        public string discount { get; set; }
        public string discount_type { get; set; }
        public string category { get; set; }
        public string order_type { get; set; }
    }

    public class GetMerchantOffersSPResponse
    {
        //  offer_id  offer_code    discount  discount_type  min_amount  offer_title          offer_description 
        [Key]
        public string offer_id { get; set; }
        public string offer_code { get; set; }
        public string discount { get; set; }
        public string discount_type { get; set; }
        public string min_amount { get; set; }
        public string offer_title { get; set; }
        public string offer_description { get; set; }
    }

    public class GetCouponCodeSPResponse
    {
        //  id  coupon_code   discount  discount_type  min_amount  coupon_title                                          coupon_description                                    discount_type
        [Key]
        public string id { get; set; }
        public string coupon_code { get; set; }
        public string discount { get; set; }
        public string discount_type { get; set; }
        public string min_amount { get; set; }
        public string coupon_title { get; set; }
        public string coupon_description { get; set; }
    }

    public class GetMerchantLoyaltyPointsConfigSPResponse
    {
        //   id  points     value  created_on 
        [Key]
        public string id { get; set; }
        public string points { get; set; }
        public string value { get; set; }
        public string created_on { get; set; }
    }

    public class GetLoyaltyPointsSPResponse
    {
        //    id  customer_mobile  points 
        [Key]
        public string id { get; set; }
        public string points { get; set; }
        public string customer_mobile { get; set; }
    }

    public class GetRestaurantTimingSPResponse
    {
        //    id  customer_mobile  points 
        [Key]
        public string userid { get; set; }
        public string openingTime { get; set; }
        public string closingTime { get; set; }
    }

    public class GetCustomerListResponse
    {
        //    id    id  contact_name      contact_number 
        [Key]
        public string id { get; set; }
        public string contact_name { get; set; }
        public string contact_number { get; set; }
        public string defaultAddress { get; set; }
        public List<string> address { get; set; }
    }

    public class GetCustomerListSPResponse
    {
        //    id    id  contact_name      contact_number 
        [Key]
        public string id { get; set; }
        public string contact_name { get; set; }
        public string contact_number { get; set; }
        public string address { get; set; }

        public GetCustomerListResponse toAddressModel()
        {
            var defaultAddress = this.address.Split("|").Length > 0 ? this.address.Split("|")[0] : "";
            return new GetCustomerListResponse { 
                contact_name = this.contact_name,
                id = this.id,
                contact_number = this.contact_number,
                address = new List<string>(this.address.Split("|")),
                defaultAddress = defaultAddress
            };
        }
    }

    public class FetchCustomerDetailsSPResponse
    {
        //    id    id  contact_name      contact_number 
        [Key]
        public string id { get; set; }
        public string contact_name { get; set; }
        public string contact_number { get; set; }

        public GetCustomerListResponse toAddressModel(List<string> addresses , string defaultAddress)
        {
            return new GetCustomerListResponse
            {
                contact_name = restoreemoji(this.contact_name) ,
                id = this.id,
                contact_number = this.contact_number,
                address = addresses,
                defaultAddress = defaultAddress
            };
        }

        public string replaceemoji(string input)
        {
            if (input == null)
            {
                input = "";
            }
            var sb = new StringBuilder();
            var enumerator = StringInfo.GetTextElementEnumerator(input);
            while (enumerator.MoveNext())
            {
                string element = enumerator.GetTextElement();
                if (isemoji(element))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(element);
                    string base64 = Convert.ToBase64String(bytes);
                    sb.Append($"[Emoji:{base64}]");
                }
                else
                {
                    sb.Append(element);
                }
            }
            return sb.ToString();

        }

        public string restoreemoji(string text)
        {
            string input = text;
            var sb = new StringBuilder();
            if (input == null)
            {
                input = "";
            }
            int i = 0;
            while (i < input.Length)
            {
                if (input.Substring(i).StartsWith("[Emoji:"))
                {
                    int end = input.IndexOf("]", i);
                    if (end > i)
                    {
                        string base64 = input.Substring(i + 7, end - (i + 7));
                        byte[] emo = Convert.FromBase64String(base64);
                        string emoji = Encoding.UTF8.GetString(emo);
                        sb.Append(emoji);
                        i = end + 1;
                        continue;
                    }
                }
                sb.Append(input[i]);
                i++;
            }
            return sb.ToString();
        }

        public bool isemoji(string input)
        {
            foreach (var a in input.EnumerateRunes())
            {
                int unicode = a.Value;
                if ((unicode >= 0x1F600 && unicode <= 0x1F64F) ||
                  (unicode >= 0x1F300 && unicode <= 0x1F5FF) ||
                  (unicode >= 0x1F680 && unicode <= 0x1F6FF) ||
                  (unicode >= 0x1F900 && unicode <= 0x1F9FF) ||
                  (unicode >= 0x1FA00 && unicode <= 0x1FA6F) ||
                  (unicode >= 0x2700 && unicode <= 0x27BF) ||
                  (unicode >= 0x2600 && unicode <= 0x27BF) ||
                  (unicode >= 0x1FA70 && unicode <= 0x1FAFF) ||
                  (unicode >= 0x1F1E6 && unicode <= 0x1F1FF) ||
                  (unicode >= 0x1FE00 && unicode <= 0xFE0F) ||
                  (unicode == 0x200D) ||
                  (unicode >= 0x1F300 && unicode <= 0x1F5FF) ||
                  (unicode >= 0x1F700 && unicode <= 0x1F77F) ||
                  (unicode >= 0x1F780 && unicode <= 0x1F7FF) ||
                  (unicode >= 0x1F800 && unicode <= 0x1F9FF) ||
                  (unicode >= 0x1F3FB && unicode <= 0x1F3FF) ||
                  (unicode >= 0xE0061 && unicode <= 0xE007F) ||
                  (unicode == 0x2B1B) ||
                  (unicode == 0xFE0F) ||
                  (unicode >= 0x02B0 && unicode <= 0x02FF) ||
                  (unicode >= 0x1F9B0 && unicode <= 0x1F9B3) ||
                  (unicode >= 0x2300 && unicode <= 0x23FF) ||
                  (unicode >= 0x1F100 && unicode <= 0x1F1FF) ||
                  (unicode >= 0x2190 && unicode <= 0x21FF) ||
                  (unicode >= 0x25A0 && unicode <= 0x25FF) ||
                  (unicode >= 0x1F0A0 && unicode <= 0x1F0FF) ||
                  (unicode >= 0x1F650 && unicode <= 0x1F67F) ||
                  (unicode >= 0x1F000 && unicode <= 0x1F02F) ||
                  (unicode >= 0x2B00 && unicode <= 0x2BFF))
                {
                    return true;
                }
            }
            return false;
        }

        public GetCustomerListResponse toAddressModel()
        {
            return new GetCustomerListResponse
            {
                contact_name = restoreemoji(this.contact_name),
                id = this.id,
                contact_number = this.contact_number,
                address = new List<string>(),
                defaultAddress = ""
            };
        }

    }

    public class FetchCustomerAddressSPResponse
    {
        //    id    id  contact_name      contact_number 
        [Key]
        public string address { get; set; }
        public string address_json { get; set; }

    }

    public class GetPosDiscountListSPResponse
    {
        //   id   discount  discountType  discountAmount
        [Key]
        public string id { get; set; }
        public string discount { get; set; }
        public string discountType { get; set; }
        public string discountAmount { get; set; }
    }

    public class GetPosDiscountListV2SPResponse
    {
        //    id   discount  discountType  order_type  max_discount
        [Key]
        public string id { get; set; }
        public string discount { get; set; }
        public string discountType { get; set; }
        public string orderType { get; set; }
        public string maxDiscount { get; set; }
    }

    public class GetOrderTypeOptionsSPResponse
    {
        //     id  orderType      status
        [Key]
        public string id { get; set; }
        public string orderType { get; set; }
        public string status { get; set; }
    }

    public class GetBestSellingProductsSPResponse
    {
        // productId  productName           orderCount
        [Key]
        public string productId { get; set; }
        public string productName { get; set; }
        public string orderCount { get; set; }
        public string productImage { get; set; }
        public string totalPrice { get; set; }

    }

    public class GetRestaurantRoomsSPResponse
    {
        // id  roomNumber  qrUrl   status  retaurentName  whatsappNumber  message  reservationStatus  custName           custMobile    idProof
        [Key]
        public string id { get; set; }
        public string roomNumber { get; set; }
        public string qrUrl { get; set; }
        public string status { get; set; }
        public string restaurantName { get; set; }
        public string whatsappNumber { get; set; }
        public string message { get; set; }
        public string reservationStatus { get; set; }
        public string custName { get; set; }
        public string custMobile { get; set; }
        public string idProof { get; set; }

    }

    public class GetPosPaymentMethodsSPResponse
    {
        // id  method       status  url
        [Key]
        public string id { get; set; }
        public string method { get; set; }
        public string status { get; set; }
        public string url { get; set; }

    }

    public class GetPosOrderCustomizationsSPResponse
    {
        // id  method       status  url
        [Key]
        public string id { get; set; }
        public string customization { get; set; }
        public string customization_type { get; set; }

    }

    public class GetOrderPrintersSPResponse
    {

        //     id  printerGroupName  printerName  printerCode  printerAlias 
        [Key]
        public string id { get; set; }
        public string printerGroupName { get; set; }
        public string printerName { get; set; }
        public string printerCode { get; set; }
        public string printerAlias { get; set; }
    }
}
