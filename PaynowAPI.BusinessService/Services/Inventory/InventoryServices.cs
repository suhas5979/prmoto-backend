using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.BBPS.Response;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

using PaynowAPI.Objects.Response.NotificationRes;
using PaynowAPI.Objects.Request.NotificationReq;
using static PaynowAPI.BusinessService.Common.NotificationUtil;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.Objects.Response.User;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.Transactions;
using PaynowAPI.Objects.Response.Doordash;
using PaynowAPI.BusinessService.Interfaces.Inventory;
using PaynowAPI.Objects.Response.Inventory;

namespace PaynowAPI.BusinessService.Services.Inventory
{
    public class InventoryServices : IInventory
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public InventoryServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip)
        {
            try
            {
                // Decode the Basic Authentication header
                string base64Credentials = authHeader.Substring("Basic ".Length).Trim();
                byte[] base64Bytes = Convert.FromBase64String(base64Credentials);
                string decodedCredentials = Encoding.UTF8.GetString(base64Bytes);

                string[] credentials = decodedCredentials.Split(':');
                string username = credentials[0];
                string password = credentials[1];

                object[] parameters = { username, password, ip };
                string sqlQuery = "Call sp_api_client_authenticate({0},{1},{2});";
                return (await _context.sp_api_client_authenticate.FromSqlRaw(sqlQuery, parameters).ToListAsync());
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, "USER_SERVICES", " AUTHORIZATION " + System.DateTime.Now.ToString() + " IP: " + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));

                return new List<AuthenticateResponse>
                {
                    new AuthenticateResponse { Id = "401|UnAuthorized|" }
                };
            }

        }


        public async Task<IEnumerable<AddInventoryVendorSPResponse>> addInventoryVendorV1(string userid,string vendorName , string vendorType , string vendorAddress , string vendorCategory,string gst , string mobile , string state , string city)
        {
            //_userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
            object[] parameters = { userid , vendorName,  vendorType,  vendorAddress,  vendorCategory , gst, mobile, state, city };
            string sqlQuery = "Call sp_anlook_inventory_add_vendor_v1({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_anlook_inventory_add_vendor_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> editInventoryVendorV1(string userid,string vendorId ,  string vendorName, string vendorType, string vendorAddress, string vendorCategory)
        {
            //_userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
            object[] parameters = { userid, vendorId , vendorName, vendorType, vendorAddress, vendorCategory };
            string sqlQuery = "Call sp_anlook_inventory_edit_vendor_v1({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_anlook_inventory_edit_vendor_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> deleteInventoryVendorV1(string userid, string vendorId)
        {
            //_userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
            object[] parameters = { userid, vendorId};
            string sqlQuery = "Call sp_anlook_inventory_delete_vendor_v1({0},{1});";
            return (await _context.sp_anlook_inventory_delete_vendor_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


        public async Task<IEnumerable<GetInventoryVendorsSPResponse>> getInventoryVendorsV1(string userid)
        {
            //_userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
            object[] parameters = { userid };
            string sqlQuery = "Call sp_anlook_inventory_get_vendor_v1({0});";
            return (await _context.sp_anlook_inventory_get_vendor_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> createPurchaseOrderInventoryV1(string userid, string itemId, string quantity, string purchasePrice, string vendorId)
        {
            // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)
            object[] parameters = { userid, itemId, quantity, purchasePrice, vendorId };
            string sqlQuery = "Call sp_anlook_inventory_create_purchase_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_inventory_create_purchase_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetCatalogItemSPResponse>> getCatalogItemsV1(string userid, string orderType)
        {
            object[] parameters = { userid, orderType };

            string sqlQuery = "CALL sp_anlook_order_get_catalog_item_v1({0},{1});";

            return await _context.sp_anlook_order_get_catalog_item_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetCatalogItemDetailsSPResponse>> getInventoryItemDetailsV1(string userid, string itemId)
        {
            object[] parameters = { userid, itemId };

            string sqlQuery = "CALL sp_anlook_order_get_catalog_item_details_v1({0},{1});";

            return await _context.sp_anlook_order_get_catalog_item_details_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }
        public async Task<IEnumerable<GetMasterInventoryItemSPResponse>> getMasterInventoryItemsV1(string userid,string pageIndex,string recordPerPage)
        {
            object[] parameters = { userid , pageIndex, recordPerPage };

            string sqlQuery = "CALL sp_anlook_inventory_master_get_item_v1({0},{1},{2});";

            return await _context.sp_anlook_inventory_master_get_item_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventoryItemMasterV1(string userid, string category, string subCategory, string categoryImage, string productImage,string productName , string weight , string price , string discount)
        {
            // _userid VARCHAR(20) ,  _category VARCHAR(20) , _subCategory VARCHAR(200) ,  _categoryImage VARCHAR(500) , _productImage VARCHAR(500),
            // _productName VARCHAR(20) ,  _weight VARCHAR(20) , _price VARCHAR(200) ,  _discount VARCHAR(500)
            object[] parameters = { userid, category,  subCategory, categoryImage, productImage, productName, weight, price, discount };
            string sqlQuery = "Call sp_anlook_inventory_master_insert_item_v1({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_anlook_inventory_master_insert_item_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetMasterInventoryCategoriesSPResponse>> getMasterInventoryCategoriesV1(string userid, string pageIndex, string recordPerPage)
        {
            object[] parameters = { userid, pageIndex, recordPerPage };

            string sqlQuery = "CALL sp_anlook_inventory_master_get_categories_v1({0},{1},{2});";

            return await _context.sp_anlook_inventory_master_get_categories_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> addProductToMainInventoryV1(string userid, string itemId)
        {
            // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)
            object[] parameters = { userid, itemId };
            string sqlQuery = "Call sp_anlook_inventory_add_item_to_catalog_v1({0},{1});";
            return (await _context.sp_anlook_inventory_add_item_to_catalog_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> addBarcodeToItemV1(string userid, string inventoryId , string barCode)
        {
            // _userid VARCHAR(20), _itemId VARCHAR(20) , _quantity VARCHAR(200) , _purchasePrice VARCHAR(200) , _vendorId VARCHAR(20)
            object[] parameters = { userid, inventoryId, barCode };
            string sqlQuery = "Call sp_anlook_inventory_add_item_barcode_v1({0},{1},{2});";
            return (await _context.sp_anlook_inventory_add_item_barcode_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> addRecipeIngredientV1(string userid, string itemId, string ingredientName , string quantity , string unit)
        {
            // _userid VARCHAR(200) , _itemId VARCHAR(200) , _ingredientName VARCHAR(200),_quantity VARCHAR(200) ,_unit VARCHAR(200)
            object[] parameters = { userid, itemId, ingredientName, quantity, unit };
            string sqlQuery = "Call sp_anlook_recipe_add_ingredients_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_anlook_recipe_add_ingredients_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetRecipeIngredientSPResponse>> getRecipeIngredientV1(string userid, string itemId)
        {
            object[] parameters = { userid, itemId };
            string sqlQuery = "CALL sp_anlook_recipe_get_ingredients_v1({0},{1});";
            return await _context.sp_anlook_recipe_get_ingredients_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }

        public async Task<IEnumerable<GetInventoryCategorySPResponse>> getInventoryCategoryV1(string userid)
        {
            object[] parameters = { };
            string query = "Call sp_anlook_inventory_get_category_v1()";
            return (await _context.sp_anlook_inventory_get_category_v1.FromSqlRaw(query, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GetInventorySubCategorySPResponse>> getInventorySubCategoryV1(string userid,string category)
        {
            object[] parameters = { userid, category };
            string query = "Call sp_anlook_inventory_get_sub_category_v1({0},{1})";
            return (await _context.sp_anlook_inventory_get_sub_category_v1.FromSqlRaw(query, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventorySubCategoryV1(string userid, string subCategory, string category, string subCategoryImage)
        {
            object[] parameters = { userid, subCategory, category, subCategoryImage };
            string query = "Call sp_anlook_inventory_insert_sub_category_v1({0},{1},{2},{3})";
            return (await _context.sp_anlook_inventory_insert_sub_category_v1.FromSqlRaw(query, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AddInventoryVendorSPResponse>> insertInventoryCategoryV1(string userId, string category, string subCategoryImage)
        {
            object[] parameters = { userId, category, subCategoryImage };
            string query = "Call sp_anlook_inventory_insert_category_v1({0},{1},{2})";
            return (await _context.sp_anlook_inventory_insert_category_v1.FromSqlRaw(query, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetMasterInventoryItemSPResponse>> getSearchInventoryCategoryV1(string userId, string searchWord)
        {
            object[] parameters = { userId, searchWord };
            string query = "Call sp_anlook_inventory_master_search_item_v1({0},{1})";
            return (await _context.sp_anlook_inventory_master_search_item_v1.FromSqlRaw(query, parameters).ToListAsync());
        }
    }
}








