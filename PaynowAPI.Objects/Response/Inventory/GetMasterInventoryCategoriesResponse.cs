using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace PaynowAPI.Objects.Response.Inventory
{
    public class GetMasterInventoryCategoriesResponse
    {
        [Key]
        public string id { get; set; }
        public List<GetMasterInventorySubCategoriesResponse> subCategories { get; set; }
        public string category { get; set; }
    }

    public class GetMasterInventoryCategoriesSPResponse
    {
        //  id  subCategory                   category 
        [Key]
        public string id { get; set; }
        public string subCategory { get; set; }
        public string category { get; set; }
        public string subCategoryImage { get; set; }

        public List<GetMasterInventoryCategoriesResponse> toCategoryItem(List<GetMasterInventoryCategoriesSPResponse> inventoryItemList)
        {
            var categories = inventoryItemList.GroupBy(m => m.category)
                   .Select(g => new GetMasterInventoryCategoriesResponse
                   {
                       id = g.First().id,
                       category = g.First().category,
                       subCategories = g.Select(m => new GetMasterInventorySubCategoriesResponse
                       {
                           id = m.id,
                           subCategory = m.subCategory,
                           subCategoryImage = m.subCategoryImage
                       }).ToList()
                   }).ToList();
            return categories;
        }
    }

    public class GetMasterInventorySubCategoriesResponse
    {
        //  id  subCategory                   category 
        [Key]
        public string id { get; set; }
        public string subCategory { get; set; }
        public string subCategoryImage { get; set; }

    }

    public class GetRecipeIngredientSPResponse
    {
        //  id  fk_item_id  ingredient_name  quantity  unit 
        [Key]
        public string id { get; set; }
        public string fk_item_id { get; set; }
        public string ingredient_name { get; set; }
        public string quantity { get; set; }
        public string unit { get; set; }

    }
}
