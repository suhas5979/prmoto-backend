using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class LoadItemsChaafoResponse
    {

    }


    public class LoadItemsChaafoAPIResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
        public List<LoadItemsChaafoAPIDetail> details { get; set; }
        public LoadItemsChaafoAPIGet get { get; set; }
        public List<object> post { get; set; }
    }

    public class LoadItemsChaafoAPIDetail
    {
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public object sub_category { get; set; }
        public string category_description { get; set; }
        public List<LoadItemsChaafoAPIMenuItem> menu_items { get; set; }
    }

    public class LoadItemsChaafoAPIGet
    {
        public string merchant_keys { get; set; }
    }

    public class LoadItemsChaafoAPIMenuItem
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
        public LoadItemsChaafoAPIPrices prices { get; set; }
        public List<string> icon_dish { get; set; }
        public string position { get; set; }
    }

    public class LoadItemsChaafoAPIPrices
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

    // Item Details

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ItemDetailsChaafoAPIData
    {
        public string merchant_id { get; set; }
        public string item_id { get; set; }
        public string item_name { get; set; }
        public string item_description { get; set; }
        public string item_name_trans { get; set; }
        public string item_description_trans { get; set; }
        public string discount { get; set; }
        public string photo { get; set; }
        public List<ItemDetailsChaafoAPIPrice> prices { get; set; }
        public bool cooking_ref { get; set; }
        public string cooking_ref_trans { get; set; }
        public bool addon_item { get; set; }
        public bool ingredients { get; set; }
        public string spicydish { get; set; }
        public string dish { get; set; }
        public string ratings { get; set; }
        public string two_flavors { get; set; }
        public string gallery_photo { get; set; }
        public string not_available { get; set; }
        public List<object> gallery { get; set; }
        public List<string> dish_list { get; set; }
        public bool multiple_price { get; set; }
    }

    public class ItemDetailsChaafoAPIDetails
    {
        public string cat_id { get; set; }
        public ItemDetailsChaafoAPIData data { get; set; }
        public string cart_data { get; set; }
        public bool ordering_disabled { get; set; }
        public string ordering_msg { get; set; }
    }

    public class ItemDetailsChaafoAPIGet
    {
        public string merchant_keys { get; set; }
    }

    public class ItemDetailsChaafoAPIPost
    {
        public string item_id { get; set; }
    }

    public class ItemDetailsChaafoAPIPrice
    {
        public string price { get; set; }
        public string size { get; set; }
        public string size_id { get; set; }
        public string size_trans { get; set; }
        public string formatted_price { get; set; }
        public string discount_price { get; set; }
        public string formatted_discount_price { get; set; }
    }

    public class ItemDetailsChaafoAPIResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
        public ItemDetailsChaafoAPIDetails details { get; set; }
        public ItemDetailsChaafoAPIGet get { get; set; }
        public ItemDetailsChaafoAPIPost post { get; set; }
    }


    public class LoadItemsChaafoAPIResponse2
    {
        public string userId { get; set; }
        public string merchantKey { get; set; }
        public List<LoadItemsChaafoAPIDetail> details { get; set; }
    }




    /// new sync

}
