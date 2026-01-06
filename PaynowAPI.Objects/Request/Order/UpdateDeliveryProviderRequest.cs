using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.Objects.Request.Order
{
    public class UpdateDeliveryProviderRequest
    {
        public string userid { get; set; }
        public string deliveryPartner { get; set; }
        public string secret { get; set; }
    }

    public class GetDeliveryProviderRequest
    {
        public string userid { get; set; }
        public string secret { get; set; }
    }

    public class GetMerchantMenuItemsV1Request
    {
        public string userid { get; set; }
        public string orderType { get; set; }
        public string platform { get; set; }
    }

    public class AddMerchantMenuItemsV1Request
    {
        public string userid { get; set; }
        public string itemName { get; set; }
        // public string itemId { get; set; }
        // public string status { get; set; }
        public string itemDescription { get; set; }
        public string dish { get; set; }
        public string photo { get; set; }
        public string itemnNameTrans { get; set; }
        public string itemDescriptionTrans { get; set; }
        public string category { get; set; }
        public int ratings { get; set; }
        public int price { get; set; }
        public int discount { get; set; }
        public int discountPrice { get; set; }
        public string size { get; set; }
        // public string sizeId { get; set; }
        public string sizeTrans { get; set; }
        public string iconDish { get; set; }
        public string position { get; set; }
        public string categoryName { get; set; }
        public string subCategory { get; set; }
        public string categoryDescription { get; set; }
    }

    public class UpdateMerchantMenuItemsV1Request
    {
        // _userid VARCHAR(20), _itemId VARCHAR(200), _sizeId VARCHAR(500), _itemName VARCHAR(200), _category VARCHAR(200),
        // _size VARCHAR(20) , _sellingPrice VARCHAR(200)
        public string userid { get; set; }
        public string itemId { get; set; }
        public string itemName { get; set; }
        public string sizeId { get; set; }
        public string category { get; set; }
        public string size { get; set; }
        public string sellingPrice { get; set; }
        public string homeDeliveryPrice { get; set; }
        public string takewayPrice { get; set; }
        public string diningPrice { get; set; }
        public string taxPercentage { get; set; }
    }

    public class CalculateDeliveryChargesAndDiscountRequest
    {
        public string orderId { get; set; }
        public string orderType { get; set; }
    }


}
