using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class AllClientsCatalogueOrdersSPResponse
    {
        //  id  fk_user_id  organization_name      us_code  fk_catalog_id  product_id           quantity  item_price  total_price  currency  order_date           update
        //  customer_mobile  customer_name  vendor_response  latitude  longitude  orderid  status     time    remark  address_line  address_json     totalOrderPrice  payment_status  pay_amount  charges  gst
        //  delivery_person_name  delivery_person_number  kitchen_note  table_no  delivery_fee  other_fee  discount_percentage  discount_amount  delivery_partner  subtotal  payment_mode  delivery_partner_status  tax_sgst  tax_cgst
        [Key]
        public string id { get; set; }
        public string fk_user_id { get; set; }
        
        public string organization_name { get; set; }
        public string us_code { get; set; }
        public string fk_catalog_id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string orderid { get; set; }
        public string orderType { get; set; }
        public string daily_order_number { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string remark { get; set; }
        public string address_line { get; set; }
        public string address_json { get; set; }
        public string totalOrderPrice { get; set; }
        public string payment_status { get; set; }
        public string pay_amount { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string delivery_person_name { get; set; }
        public string delivery_person_number { get; set; }
        public string kitchen_note { get; set; }
        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string delivery_partner { get; set; }
        public string subtotal { get; set; }
        public string payment_mode { get; set; }
        public string delivery_partner_status { get; set; }
        public string tax_sgst { get; set; }
        public string tax_cgst { get; set; }

        // order_charges  order_tax_gst  message_count  message_charges  message_charges_tax_gst  per_message_cost  customization           coupon_code  coupon_applied  coupon_code_discount  gst_claim  loyalty_points 

        public string order_charges { get; set; }
        public string order_tax_gst { get; set; }
        public string message_count { get; set; }
        public string message_charges { get; set; }
        public string message_charges_tax_gst { get; set; }
        public string per_message_cost { get; set; }
        public string customization { get; set; }
        public string coupon_code { get; set; }
        public string coupon_applied { get; set; }
        public string coupon_code_discount { get; set; }
        public string gst_claim { get; set; }
        public string loyalty_points { get; set; }
        public string loyalty_points_discount { get; set; }

        // restaurant_support_number  anlook_support_number
        public string restaurant_support_number { get; set; }
        public string anlook_support_number { get; set; }


        public List<AllClientsCatalogueOrdersSPResponse2> toOrderList(List<AllClientsCatalogueOrdersSPResponse> spResObj1)
        {
            var groupedList = spResObj1.GroupBy(m => m.orderid)
                      .Select(g => new AllClientsCatalogueOrdersSPResponse2
                      {
                          id = g.First().id,
                          us_code = g.First().us_code,
                          organization_name = g.First().organization_name,
                          customer_mobile = g.First().customer_mobile,
                          fk_catalog_id = g.First().fk_catalog_id,
                          customer_name = restoreemoji(g.First().customer_name),
                          fk_user_id = g.First().fk_user_id,
                          latitude = g.First().latitude,
                          longitude = g.First().longitude,
                          order_date = g.First().order_date,
                          update = g.First().update,
                          vendor_response = g.First().vendor_response,
                          currency = g.First().currency,
                          orderid = g.First().orderid,
                          status = g.First().status,
                          time = g.First().time,
                          remark = g.First().remark,
                          address_json = g.First().address_json,
                          address_line = g.First().address_line,
                          totalOrderPrice = Convert.ToString(Convert.ToDecimal(g.First().totalOrderPrice) + Convert.ToDecimal(g.First().delivery_fee) - Convert.ToDecimal(g.First().discount_amount) - Convert.ToDecimal(g.First().coupon_code_discount) - Convert.ToDecimal(g.First().loyalty_points_discount)),
                          charges = g.First().charges,
                          gst = g.First().gst,
                          payment_status = g.First().payment_status,
                          pay_amount = g.First().pay_amount,
                          delivery_fee = g.First().delivery_fee,
                          delivery_partner = g.First().delivery_partner,
                          delivery_partner_status = g.First().delivery_partner_status,
                          delivery_person_name = g.First().delivery_person_name,
                          delivery_person_number = g.First().delivery_person_number,
                          discount_percentage = g.First().discount_percentage,
                          discount_amount = g.First().discount_amount,
                          kitchen_note = g.First().kitchen_note,
                          orderType = g.First().orderType,
                          other_fee = g.First().other_fee,
                          payment_mode = g.First().payment_mode,
                          subtotal = g.First().subtotal,
                          table_no = g.First().table_no,
                          tax_cgst = g.First().tax_cgst,
                          tax_sgst = g.First().tax_sgst,
                          coupon_applied = g.First().coupon_applied,
                          coupon_code = g.First().coupon_code,
                          coupon_code_discount = g.First().coupon_code_discount,
                          customization = g.First().customization,
                          gst_claim = g.First().gst_claim,
                          loyalty_points = g.First().loyalty_points,
                          message_charges = g.First().message_charges,
                          message_charges_tax_gst = g.First().message_charges_tax_gst,
                          message_count = g.First().message_count,
                          order_charges = g.First().order_charges,
                          order_tax_gst = g.First().order_tax_gst,
                          per_message_cost = g.First().per_message_cost,
                          anlook_support_number = g.First().anlook_support_number,
                          restaurant_support_number = g.First().restaurant_support_number,
                          daily_order_number = g.First().daily_order_number,
                          items = g.Select(m => new AllClientsCatalogueOrdersSPResponseItem
                          {
                              id = m.id,
                              item_price = m.item_price,
                              product_id = m.product_id,
                              quantity = m.quantity,
                              total_price = m.total_price
                          }).ToList()
                      }).ToList();

            return groupedList;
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
    }

    public class AllClientsCatalogueOrdersSPResponse2
    {
        [Key]
        public string id { get; set; }
        public string us_code { get; set; }
        public string organization_name { get; set; }
        public string fk_user_id { get; set; }
        public string fk_catalog_id { get; set; }
        public string orderid { get; set; }
        public string orderType { get; set; }
        public string currency { get; set; }
        public string order_date { get; set; }
        public string update { get; set; }
        public string customer_mobile { get; set; }
        public string customer_name { get; set; }
        public string vendor_response { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string status { get; set; }
        public string time { get; set; }
        public string remark { get; set; }
        public string totalOrderPrice { get; set; }
        public string address_line { get; set; }
        public string address_json { get; set; }
        public string payment_status { get; set; }
        public string pay_amount { get; set; }
        public string charges { get; set; }
        public string gst { get; set; }
        public string daily_order_number { get; set; }
        
        public string delivery_person_name { get; set; }
        public string delivery_person_number { get; set; }
        public string kitchen_note { get; set; }
        public string table_no { get; set; }
        public string delivery_fee { get; set; }
        public string other_fee { get; set; }
        public string discount_percentage { get; set; }
        public string discount_amount { get; set; }
        public string delivery_partner { get; set; }
        public string subtotal { get; set; }
        public string payment_mode { get; set; }
        public string delivery_partner_status { get; set; }
        public string tax_sgst { get; set; }
        public string tax_cgst { get; set; }

        //
        public string order_charges { get; set; }
        public string order_tax_gst { get; set; }
        public string message_count { get; set; }
        public string message_charges { get; set; }
        public string message_charges_tax_gst { get; set; }
        public string per_message_cost { get; set; }
        public string customization { get; set; }
        public string coupon_code { get; set; }
        public string coupon_applied { get; set; }
        public string coupon_code_discount { get; set; }
        public string gst_claim { get; set; }
        public string loyalty_points { get; set; }


        // restaurant_support_number  anlook_support_number
        public string restaurant_support_number { get; set; }
        public string anlook_support_number { get; set; }

        public List<AllClientsCatalogueOrdersSPResponseItem> items { get; set; }

    }

    public class AllClientsCatalogueOrdersSPResponseItem
    {
        [Key]
        public string id { get; set; }
        public string product_id { get; set; }
        public string quantity { get; set; }
        public string item_price { get; set; }
        public string total_price { get; set; }
        public string currency { get; set; }

    }
}
