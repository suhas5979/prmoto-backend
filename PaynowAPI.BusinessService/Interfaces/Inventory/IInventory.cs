
using PaynowAPI.Objects.Response.Inventory;
using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.PaymentRes;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Response.Whatsapp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces.Inventory
{
    public interface IInventory
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<AddInventoryVendorSPResponse>> addInventoryVendorV1(string userid, string vendorName, string vendorType, string vendorAddress, string vendorCategory, string gst, string mobile, string state, string city);

        Task<IEnumerable<AddInventoryVendorSPResponse>> editInventoryVendorV1(string userid, string vendorId, string vendorName, string vendorType, string vendorAddress, string vendorCategory);

        Task<IEnumerable<AddInventoryVendorSPResponse>> deleteInventoryVendorV1(string userid, string vendorId);

        Task<IEnumerable<GetInventoryVendorsSPResponse>> getInventoryVendorsV1(string userid);

        Task<IEnumerable<AddInventoryVendorSPResponse>> createPurchaseOrderInventoryV1(string userid, string itemId, string quantity, string purchasePrice, string vendorId);

        Task<IEnumerable<GetCatalogItemSPResponse>> getCatalogItemsV1(string userid, string orderType);

        Task<IEnumerable<GetCatalogItemDetailsSPResponse>> getInventoryItemDetailsV1(string userid, string itemId);

        Task<IEnumerable<GetMasterInventoryItemSPResponse>> getMasterInventoryItemsV1(string userid, string pageIndex, string recordPerPage);

        Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventoryItemMasterV1(string userid, string category, string subCategory, string categoryImage, string productImage, string productName, string weight, string price, string discount);

        Task<IEnumerable<GetMasterInventoryCategoriesSPResponse>> getMasterInventoryCategoriesV1(string userid, string pageIndex, string recordPerPage);

        Task<IEnumerable<AddInventoryVendorSPResponse>> addProductToMainInventoryV1(string userid, string itemId);

        Task<IEnumerable<AddInventoryVendorSPResponse>> addBarcodeToItemV1(string userid, string inventoryId, string barCode);

        Task<IEnumerable<AddInventoryVendorSPResponse>> addRecipeIngredientV1(string userid, string itemId, string ingredientName, string quantity, string unit);

        Task<IEnumerable<GetRecipeIngredientSPResponse>> getRecipeIngredientV1(string userid, string itemId);

        Task<IEnumerable<GetInventoryCategorySPResponse>> getInventoryCategoryV1(string userid);
        Task<IEnumerable<GetInventorySubCategorySPResponse>> getInventorySubCategoryV1(string userid, string category);

        Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventorySubCategoryV1(string userid, string subCategory, string category, string subCategoryImage);
        Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventoryCategoryV1(string userid, string category, string subCategoryImage);

        Task<IEnumerable<GetMasterInventoryItemSPResponse>> getSearchInventoryCategoryV1(string userId, string searchWord);
    }
}




