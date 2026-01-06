using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetMerchantMenuItemsResponse
    {
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public object sub_category { get; set; }
        public string category_description { get; set; }
        public List<GetMerchantMenuItemsMenuItem> menu_items { get; set; }
    }
    public class GetMerchantMenuItemsMenuItem
    {
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_description { get; set; }
        public string discount { get; set; }
        public string dish { get; set; }
        public string photo { get; set; }
        public object item_name_trans { get; set; }
        public object item_description_trans { get; set; }
        public object sub_category { get; set; }
        public string category { get; set; }
        public string ratings { get; set; }
        public GetMerchantMenuItemsPrices prices { get; set; }
        public List<string> icon_dish { get; set; }
        public string position { get; set; }
    }

    public class GetMerchantMenuItemsPrices
    {
        public string price { get; set; }
        public string formatted_price { get; set; }
        public string discount { get; set; }
        public int discount_price { get; set; }
        public string formatted_discount_price { get; set; }
        public string size { get; set; }
        public int size_id { get; set; }
        public string size_trans { get; set; }
    }


    // V2

    public class GetMerchantMenuItemsResponse2
    {
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public object sub_category { get; set; }
        public string category_description { get; set; }
        public List<GetMerchantMenuItemsMenuItem2> menu_items { get; set; }
    }
    public class GetMerchantMenuItemsMenuItem2
    {
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_description { get; set; }
        public string discount { get; set; }
        public string dish { get; set; }
        public string photo { get; set; }
        public object item_name_trans { get; set; }
        public object item_description_trans { get; set; }
        public object sub_category { get; set; }
        public string category { get; set; }
        public string ratings { get; set; }
        public List<GetMerchantMenuItemsPrices2> prices { get; set; }
        public List<string> icon_dish { get; set; }
        public string position { get; set; }
    }

    public class GetMerchantMenuItemsPrices2
    {
        public string price { get; set; }
        public string formatted_price { get; set; }
        public string discount { get; set; }
        public int discount_price { get; set; }
        public string formatted_discount_price { get; set; }
        public string size { get; set; }
        public int size_id { get; set; }
        public string size_trans { get; set; }
    }


    // V3

    public class GetMerchantMenuItemsResponse3
    {
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public object sub_category { get; set; }
        public string category_description { get; set; }
        public List<GetMerchantMenuItemsMenuItem3> menu_items { get; set; }
    }
    public class GetMerchantMenuItemsMenuItem3
    {
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_description { get; set; }
        public string discount { get; set; }
        public string dish { get; set; }
        public string photo { get; set; }
        public object item_name_trans { get; set; }
        public object item_description_trans { get; set; }
        public object sub_category { get; set; }
        public string category { get; set; }
        public string ratings { get; set; }
        public List<GetMerchantMenuItemsPrices3> prices { get; set; }
        public List<string> icon_dish { get; set; }
        public string position { get; set; }
        public bool inStock { get; set; }
    }

    public class GetMerchantMenuItemsPrices3
    {
        public string price { get; set; }
        public string formatted_price { get; set; }
        public string discount { get; set; }
        public int discount_price { get; set; }
        public string formatted_discount_price { get; set; }
        public string size { get; set; }
        public string size_id { get; set; }
        public string size_trans { get; set; }
        public List<GetMerchantMenuItemsCustomization3> customizations { get; set; }
    }

    public class GetMerchantMenuItemsCustomization3
    {
        public string customization_type { get; set; }
        public string customize_field { get; set; }
        public List<string> options { get; set; }
    }


}
