using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Order
{
    public class GetCatalogItemSPResponse
    {
        [Key]
        public string id { get; set; }
        public string item_name { get; set; }
        public string item_id { get; set; }
        public string status { get; set; }
        public string item_description { get; set; }
        public string dish { get; set; }
        public string photo { get; set; }
        public string item_name_trans { get; set; }
        public string item_description_trans { get; set; }
        public string category { get; set; }
        public string ratings { get; set; }
        public string price { get; set; }
        public string discount { get; set; }
        public string discount_price { get; set; }
        public string size { get; set; }
        public string size_id { get; set; }
        public string size_trans { get; set; }
        public string icon_dish { get; set; }
        public string position { get; set; }
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public string sub_category { get; set; }
        public string category_description { get; set; }
        public string customizations { get; set; }
        public string inStock { get; set; }
        public string stock { get; set; }
        public string home_delivery { get; set; }
        public string takeaway { get; set; }
        public string dining { get; set; }
        public string item_category { get; set; }


        public List<GetCatalogResponse> toCatalogResponse(List<GetCatalogItemSPResponse> catalogItemList)
        {
            var catalog = catalogItemList
            .GroupBy(x => new
            {
                x.cat_id,
                x.category_name,
                x.sub_category,
                x.category_description
            })
            .Select(g => new GetCatalogResponse
            {
                cat_id = g.Key.cat_id,
                category_name = g.Key.category_name,
                sub_category = g.Key.sub_category,
                category_description = g.Key.category_description,
                menu_items = g.GroupBy(i => i.item_id)
                    .Select(itemGroup => new GetCatalogItem
                    {
                        item_id = itemGroup.Key,
                        item_name = itemGroup.First().item_name,
                        item_description = itemGroup.First().item_description,
                        discount = itemGroup.First().discount,
                        dish = itemGroup.First().dish,
                        photo = itemGroup.First().photo,
                        item_name_trans = itemGroup.First().item_name_trans,
                        item_description_trans = itemGroup.First().item_description_trans,
                        sub_category = itemGroup.First().sub_category,
                        category = itemGroup.First().category,
                        ratings = itemGroup.First().ratings,
                        position = itemGroup.First().position,
                        icon_dish = JsonConvert.DeserializeObject<List<string>>(itemGroup.First().icon_dish ?? "[]"),
                        inStock = itemGroup.First().inStock == "Y",
                        diningAvailability = itemGroup.First().dining == "Y",
                        homeDeliveryAvailability = itemGroup.First().home_delivery == "Y",
                        takeawayAvailability = itemGroup.First().takeaway == "Y",
                        itemCategory = itemGroup.First().item_category,
                        prices = itemGroup.Select(p => new GetCatalogItemPrice
                        {
                            price = p.price,
                            formatted_price = $"₹{p.price}",
                            discount = p.discount,
                            discount_price = int.TryParse(p.discount_price, out var dprice) ? dprice : 0,
                            formatted_discount_price = $"₹{p.discount_price}",
                            size = p.size,
                            size_id = p.size_id,
                            size_trans = p.size_trans,
                            customizations = JsonConvert.DeserializeObject<List<GetCatalogItemCustomization>>(p.customizations ?? "[]")
                        }).ToList()
                    }).ToList()
            }).ToList();

            return catalog;
        }

        public List<GetCatalogResponse> toCatalogResponse2(List<GetCatalogItemSPResponse> catalogItemList)
        {
            var catalog = catalogItemList
            .GroupBy(x => new
            {
                x.cat_id,
                x.category_name,
                x.sub_category,
                x.category_description
            })
            .Select(g => new GetCatalogResponse
            {
                cat_id = g.Key.cat_id,
                category_name = g.Key.category_name,
                sub_category = g.Key.sub_category,
                category_description = g.Key.category_description,
                menu_items = g.GroupBy(i => i.item_id)
                    .Select(itemGroup => new GetCatalogItem
                    {
                        item_id = itemGroup.Key,
                        item_name = itemGroup.First().item_name,
                        item_description = itemGroup.First().item_description,
                        discount = itemGroup.First().discount,
                        dish = itemGroup.First().dish,
                        photo = itemGroup.First().photo,
                        item_name_trans = itemGroup.First().item_name_trans,
                        item_description_trans = itemGroup.First().item_description_trans,
                        sub_category = itemGroup.First().sub_category,
                        category = itemGroup.First().category,
                        ratings = itemGroup.First().ratings,
                        position = itemGroup.First().position,
                        icon_dish = JsonConvert.DeserializeObject<List<string>>(itemGroup.First().icon_dish ?? "[]"),
                        inStock = itemGroup.First().inStock == "Y",
                        diningAvailability = itemGroup.First().dining == "Y",
                        homeDeliveryAvailability = itemGroup.First().home_delivery == "Y",
                        takeawayAvailability = itemGroup.First().takeaway == "Y",
                        itemCategory = itemGroup.First().item_category,
                        prices = itemGroup.Select(p => new GetCatalogItemPrice
                        {
                            price = p.price,
                            formatted_price = $"₹{p.price}",
                            discount = p.discount,
                            discount_price = int.TryParse(p.discount_price, out var dprice) ? dprice : 0,
                            formatted_discount_price = $"₹{p.discount_price}",
                            size = p.size,
                            size_id = p.size_id,
                            size_trans = p.size_trans,
                            customizations = JsonConvert.DeserializeObject<List<GetCatalogItemCustomization>>("[]")
                        }).ToList()
                    }).ToList()
            }).ToList();

            return catalog;
        }
    }


    // Catalog Response

    // V3

    public class GetCatalogResponse
    {
        public string cat_id { get; set; }
        public string category_name { get; set; }
        public object sub_category { get; set; }
        public string category_description { get; set; }
        public List<GetCatalogItem> menu_items { get; set; }
    }
    public class GetCatalogItem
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
        public List<GetCatalogItemPrice> prices { get; set; }
        public List<string> icon_dish { get; set; }
        public string position { get; set; }
        public bool inStock { get; set; }
        public bool homeDeliveryAvailability { get; set; }
        public bool takeawayAvailability { get; set; }
        public bool diningAvailability { get; set; }
        public string itemCategory { get; set; }
    }

    public class GetCatalogItemPrice
    {
        public string price { get; set; }
        public string formatted_price { get; set; }
        public string discount { get; set; }
        public int discount_price { get; set; }
        public string formatted_discount_price { get; set; }
        public string size { get; set; }
        public string size_id { get; set; }
        public string size_trans { get; set; }
        public List<GetCatalogItemCustomization> customizations { get; set; }
    }

    public class GetCatalogItemCustomization
    {
        public string customization_type { get; set; }
        public string customize_field { get; set; }
        public List<string> options { get; set; }
    }
}
