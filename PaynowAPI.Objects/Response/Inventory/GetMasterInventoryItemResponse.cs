using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Inventory
{
    public class GetMasterInventoryItemResponse
    {
        //     id  category                  subCategory          categoryImage  productImage        productName      weight       price  inStock  discount
        [Key]
        public string id { get; set; }
        public string category { get; set; }
        public string subCategory { get; set; }
        public string categoryImage { get; set; }
        public string productImage { get; set; }
        public string productName { get; set; }
        public string weight { get; set; }
        public string price { get; set; }
        public string inStock { get; set; }
        public string discount { get; set; }
    }
    public class GetMasterInventoryItemCategoryResponse
    {
        //     id  category                  subCategory          categoryImage  productImage        productName      weight       price  inStock  discount
        [Key]
        public string id { get; set; }
        public string categoryName { get; set; }
        public List<GetMasterInventoryItemSubCategoryResponse> subCategories { get; set; }
    }

    public class GetMasterInventoryItemSubCategoryResponse
    {
        //     id  category                  subCategory          categoryImage  productImage        productName      weight       price  inStock  discount
        [Key]
        public string id { get; set; }
        public string subCategoryName { get; set; }
        public List<GetMasterInventoryItemProductsResponse> products { get; set; }
    }

    public class GetMasterInventoryItemProductsResponse
    {
        //     id  category                  subCategory          categoryImage  productImage        productName      weight       price  inStock  discount
        [Key]
        public string id { get; set; }
        public string productImage { get; set; }
        public string productName { get; set; }
        public string weight { get; set; }
        public string price { get; set; }
        public string formattedPrice { get; set; }
        public bool inStock { get; set; }
        public string discount { get; set; }
        public string barcode { get; set; }
        
    }

    public class GetMasterInventoryItemSPResponse
    {
        //     id  category                  subCategory          categoryImage  productImage        productName      weight       price  inStock  discount
        [Key]
        public string id { get; set; }
        public string category { get; set; }
        public string subCategory { get; set; }
        public string categoryImage { get; set; }
        public string productImage { get; set; }
        public string productName { get; set; }
        public string weight { get; set; }
        public string price { get; set; }
        public string inStock { get; set; }
        public string discount { get; set; }
        public string barcode { get; set; }

        public List<GetMasterInventoryItemCategoryResponse> toInventoryItem(List<GetMasterInventoryItemSPResponse> inventoryItemList)
        {
            var catalog = inventoryItemList
             .GroupBy(x => new
             {
                 x.category
             })
             .Select(g => new GetMasterInventoryItemCategoryResponse
             {
                 id = g.First().id,
                 categoryName = g.First().category,
                 subCategories = g.GroupBy(i => i.subCategory)
                     .Select(itemGroup => new GetMasterInventoryItemSubCategoryResponse
                     {
                         id = itemGroup.Key,
                         subCategoryName = itemGroup.First().subCategory,
                         products = itemGroup.Select(p => new GetMasterInventoryItemProductsResponse
                         {
                             price = p.price,
                             formattedPrice = $"₹{p.price}",
                             discount = p.discount,
                             id = p.id,
                             inStock = p.inStock=="Y",
                             productImage = p.productImage,
                             productName = p.productName,
                             weight = p.weight,
                             barcode = p.barcode
                         }).ToList()
                     }).ToList()
             }).ToList();

            return catalog;
        }

    }
}
