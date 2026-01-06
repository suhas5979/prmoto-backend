using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.Inventory
{
    public class CreatePurchaseOrderInventoryRequest
    {
        // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)
        [Required]
        public string userid { get; set; }
        [Required]
        public string vendorId { get; set; }
        [Required]
        public List<CreatePurchaseInventoryItem> items { get; set; }

    }

    public class CreatePurchaseInventoryItem
    {
        // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)

        [Required]
        public string itemId { get; set; }
        [Required]
        public string quantity { get; set; }
        [Required]
        public string purchasePrice { get; set; }

    }

    public class AddProductToMainInventoryRequest
    {
        // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)
        [Required]
        public string userid { get; set; }
        [Required]
        public List<string> items { get; set; }

    }

    public class AddBarcodeToItemRequest
    {
        [Required]
        public string userid { get; set; }
        [Required]
        public string inventoryId { get; set; }
        [Required]
        public string barCode { get; set; }

    }

    public class AddRecipeIngredientRequest
    {
        // _userid VARCHAR(200) , _itemId VARCHAR(200) , _ingredientName VARCHAR(200),_quantity VARCHAR(200) ,_unit VARCHAR(200)
        [Required]
        public string userid { get; set; }
        [Required]
        public string itemId { get; set; }
        [Required]
        public List<AddRecipeIngredientItemRequest> ingredients { get; set; }

    }

    public class AddRecipeIngredientItemRequest
    {
        [Required]
        public string ingredientName { get; set; }
        [Required]
        public string quantity { get; set; }
        [Required]
        public string unit { get; set; }

    }

    public class GetRecipeIngredientRequest
    {
        // _userid VARCHAR(200) , _itemId VARCHAR(200) , _ingredientName VARCHAR(200),_quantity VARCHAR(200) ,_unit VARCHAR(200)
        [Required]
        public string userid { get; set; }
        [Required]
        public string itemId { get; set; }

    }


}
