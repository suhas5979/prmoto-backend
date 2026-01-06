using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.PmsReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using PaynowAPI.Objects.Response.Email;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response.Whatsapp;
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Request.Delivery;
using PaynowAPI.Objects.Response.Delivery;
using PaynowAPI.BusinessService.Interfaces.Inventory;
using PaynowAPI.Objects.Request.Inventory;
using PaynowAPI.Objects.Request.Order;
using PaynowAPI.Objects.Response.Order;
using PaynowAPI.Objects.Response.Inventory;

namespace PaynowAPI.Controllers.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        public readonly IInventory _InventoryServices;
        public readonly IWhatsapp _WhatsappServices;
        private readonly WebSocketManager _webSocketManager;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public InventoryController(IInventory UserServices, IWhatsapp WhatsappServices, WebSocketManager webSocketManager, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._InventoryServices = UserServices;
            this._WhatsappServices = WhatsappServices;
            this._webSocketManager = webSocketManager;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }


        [HttpPost]
        [Route("v1.0/addVendor")]
        public async Task<IActionResult> addInventoryVendorV1(AddInventoryVendorRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12
                var insertSpRes = await _InventoryServices.addInventoryVendorV1(req.userid,req.vendorName,req.vendorType,req.vendorAddress,req.vendorCategory,req.gst,req.mobile,req.state,req.city);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.First();

                    if (insertSpRes1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = insertSpRes1.Message;
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/editVendor")]
        public async Task<IActionResult> editInventoryVendorV1(EditInventoryVendorRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12
                var insertSpRes = await _InventoryServices.editInventoryVendorV1(req.userid,req.vendorId, req.vendorName, req.vendorType, req.vendorAddress, req.vendorCategory);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.First();

                    if (insertSpRes1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = insertSpRes1.Message;
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/deleteVendor")]
        public async Task<IActionResult> deleteInventoryVendorV1(DeleteInventoryVendorRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12
                var insertSpRes = await _InventoryServices.deleteInventoryVendorV1(req.userid, req.vendorId);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.First();

                    if (insertSpRes1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = insertSpRes1.Message;
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getVendors")]
        public async Task<IActionResult> getInventoryVendorsV1(GetInventoryVendorsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12
                var insertSpRes = await _InventoryServices.getInventoryVendorsV1(req.userid);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = insertSpRes1;
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addInventoryVendorV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/createPurchaseOrder")]
        public async Task<IActionResult> createPurchaseOrderInventoryV1(CreatePurchaseOrderInventoryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var items = req.items;
                int count = 0;
                foreach (var item in items)
                {
                    var insertSpRes = await _InventoryServices.createPurchaseOrderInventoryV1(req.userid, item.itemId, item.quantity, item.purchasePrice, req.vendorId);
                    
                    if (insertSpRes.Count() > 0)
                    {
                        var insertSpRes1 = insertSpRes.First();

                        if (insertSpRes1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                            count += 1;
                        }
                        
                    }
                }

                response.ResponseMessage = count + " Purchase added successfully";


                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getInventoryItems")]
        public async Task<IActionResult> getInventoryItemsV1(GetMerchantMenuItemsV1Request req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;





                var spCatalogResponse = await _InventoryServices.getCatalogItemsV1(req.userid, req.orderType);

                if (spCatalogResponse.Count() > 0)
                {
                    var spCatalogResponse1 = spCatalogResponse.ToList();
                    var catalogItem = new GetCatalogItemSPResponse();

                    var apiResponseDecoded = catalogItem.toCatalogResponse(spCatalogResponse1);


                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spCatalogResponse1;

                } 


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getInventoryItemDetails")]
        public async Task<IActionResult> getInventoryItemDetailsV1(GetInventoryItemDetailsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spCatalogResponse = await _InventoryServices.getInventoryItemDetailsV1(req.userid, req.itemId);

                if (spCatalogResponse.Count() > 0)
                {
                    var spCatalogResponse1 = spCatalogResponse.First();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = spCatalogResponse1;

                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/importInventoryItems")]
        public async Task<IActionResult> importInventoryItemsV1(ImportInventoryItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Update Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                // CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;
                UtilFunction utilFunction = new UtilFunction();
                var categories = req.items;
                foreach(var category in categories)
                {
                    var subCategories = category.subcategories;

                    foreach(var subcategory in subCategories)
                    {
                        var products = subcategory.products;


                        foreach (var product in products)
                        {
                            try
                            {
                                var apiRequest = new ImportInventoryItemsImageUploadRequest
                                {
                                    image_data = product.image,
                                    item_name = product.name,
                                    type = "IMG",
                                    userid = "A1001"
                                };

                                var payload = JsonConvert.SerializeObject(apiRequest);

                                var apiResponse = utilFunction.PostMethod("https://bumppy.in/anlook/api/v1/uploadInventoryImage.php", "", payload);

                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " IMPORT INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + apiResponse);


                                var apiResponseDecoded = JsonConvert.DeserializeObject<ImportInventoryItemsImageUploadResponse>(apiResponse);

                                var uploadImageName = apiResponseDecoded.image_name;

                                string price = product.originalPrice.Replace("₹", "");

                                var spCatalogResponse = await _InventoryServices.insertInventoryItemMasterV1("A1001", category.category, subcategory.subcategory, "", uploadImageName, product.name, product.weight, price, "0");

                            }
                            catch (Exception ex)
                            {
                                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                                response.ResponseMessage = ex.Message;

                            }
                         
                        }
                    }
                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMasterInventoryItems")]
        public async Task<IActionResult> getMasterInventoryItemsV1(GetInventoryMasterItemsRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;

                var spCatalogResponse = await _InventoryServices.getMasterInventoryItemsV1(req.userid,req.categoryId,"");

                if (spCatalogResponse.Count() > 0)
                {
                    var spCatalogResponse1 = spCatalogResponse.ToList();
                    GetMasterInventoryItemSPResponse util = new GetMasterInventoryItemSPResponse();
                    var inventory = util.toInventoryItem(spCatalogResponse1);
                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = inventory;

                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY ITEMS " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getMasterInventoryCategories")]
        public async Task<IActionResult> getMasterInventoryCategoriesV1(GetInventoryMasterCategoriesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "No Data Found", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();

            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " GET INVENTORY CATEGORIES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                var userName = User.Identity?.Name;





                var spCatalogResponse = await _InventoryServices.getMasterInventoryCategoriesV1(req.userid, req.pageIndex, req.recordPerPage);

                if (spCatalogResponse.Count() > 0)
                {
                    var spCatalogResponse1 = spCatalogResponse.ToList();

                    GetMasterInventoryCategoriesSPResponse util = new GetMasterInventoryCategoriesSPResponse();

                    var categories = util.toCategoryItem(spCatalogResponse1);

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = categories;

                }


                return Ok(response);
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION GET INVENTORY CATEGORIES " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response.ResponseMessage = ex.Message;

            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addProductToMainInventory")]
        public async Task<IActionResult> addProductToMainInventoryV1(AddProductToMainInventoryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                // 3350 / 12

                var items = req.items;

                foreach(var item in items)
                {
                    var insertSpRes = await _InventoryServices.addProductToMainInventoryV1(req.userid, item);

                    if (insertSpRes.Count() > 0)
                    {
                        var insertSpRes1 = insertSpRes.First();

                        if (insertSpRes1.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }
                        response.ResponseMessage = insertSpRes1.Message;
                    }
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION createPurchaseOrderInventoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addBarcodeToItem")]
        public async Task<IActionResult> addBarcodeToItemV1(AddBarcodeToItemRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));

                var insertSpRes = await _InventoryServices.addBarcodeToItemV1(req.userid, req.inventoryId , req.barCode);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.First();

                    if (insertSpRes1.Id == "Y")
                    {
                        response.ResponseCode = "00";
                    }
                    response.ResponseMessage = insertSpRes1.Message;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addRecipeIngredient")]
        public async Task<IActionResult> addRecipeIngredientV1(AddRecipeIngredientRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];


                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " RESPONSE addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));


                var ingredients = req.ingredients;
                int count = 0;
                foreach (var ingredient in ingredients)
                {
                    var insertSpRes = await _InventoryServices.addRecipeIngredientV1(req.userid, req.itemId, ingredient.ingredientName, ingredient.quantity, ingredient.unit);

                    if (insertSpRes.Count() > 0)
                    {
                        var insertSpRes1 = insertSpRes.First();

                        if (insertSpRes1.Id == "Y")
                        {
                            response.ResponseCode = "00";

                            count += 1;
                        }
                    }
                }

                response.ResponseMessage = count +" ingredients added successfully";

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION addBarcodeToItem " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getRecipeIngredient")]
        public async Task<IActionResult> getRecipeIngredientV1(GetRecipeIngredientRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "01", ResponseMessage = "Failed", Response = null };
            long? userId = 0;
            IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
            try
            {

                string authHeader = Request.Headers["Authorization"];
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                var authObj = await _InventoryServices.authorization(authHeader, IpAddress);
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var userName = User.Identity?.Name;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " REQUEST getRecipeIngredient " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authObj));


                if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                {
                    response.ResponseCode = "401";
                    response.ResponseMessage = authObj.First().Id.Split("|")[1];
                    return Ok(response);
                }

                var clientId = authObj.First().Id.Split("|")[2];

                var insertSpRes = await _InventoryServices.getRecipeIngredientV1(req.userid, req.itemId);

                if (insertSpRes.Count() > 0)
                {
                    var insertSpRes1 = insertSpRes.ToList();

                    response.ResponseCode = "00";
                    response.ResponseMessage = "SUCCESS";
                    response.Response = insertSpRes1;
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;

                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, " EXCEPTION getRecipeIngredient " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getInventoryCategories")]
        public async Task<IActionResult> getInventoryCategoriesV1(GetInventoryCategoriesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var data = await _InventoryServices.getInventoryCategoryV1(req.userid);
                    if (data.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getCategoryv1 " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }



        [HttpPost]
        [Route("v1.0/getInventorySubCategories")]
        public async Task<IActionResult> getInventorySubCategoriesV1(GetInventorySubCategoriesRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var data = await _InventoryServices.getInventorySubCategoryV1(req.userid,req.category);
                    if (data.Count() > 0)
                    {
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getSubCategoryV1 " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0 /addInventorySubCategory")]
        public async Task<IActionResult> addInventorySubCategoryV1(InsertInventorySubCategoryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST addInventorySubCategory " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var data = await _InventoryServices.insertInventorySubCategoryV1(req.userid, req.subCategory, req.category, req.subCategoryImage);
                    if (data.Count() > 0)
                    {
                        var item = data.First();
                        if (item.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addInventorySubCategory " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/addInventoryCategory")]
        public async Task<IActionResult> addInventoryCategoryV1(InsertInventoryCategoryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("401"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST addInventoryCategory " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var data = await _InventoryServices.insertInventoryCategoryV1(req.userid, req.category, req.subCategoryImage);
                    if (data.Count() > 0)
                    {
                        var item = data.First();
                        if (item.Id == "Y")
                        {
                            response.ResponseCode = "00";
                        }
                        
                        response.ResponseMessage = item.Message;
                        response.Response = data;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION addInventoryCategory " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }

        [HttpPost]
        [Route("v1.0/getSearchInventoryItem")]
        public async Task<IActionResult> getSearchInventoryItemV1(GetSearchInventoryCategoryRequest req)
        {
            SendEmailResponse response = new SendEmailResponse { ResponseCode = "02", ResponseMessage = "Failed", Response = null };
            try
            {
                if (ModelState.IsValid)
                {
                    string authHeader = Request.Headers["Authorization"];
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    var authObj = await _InventoryServices.authorization(authHeader, IpAddress);

                    if (authObj.Count() == 0 || authObj.First().Id.Contains("501"))
                    {
                        response.ResponseCode = "401";
                        response.ResponseMessage = authObj.First().Id.Split("|")[1];
                        return Ok(response);
                    }

                    var clientId = authObj.First().Id.Split("|")[2];


                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "REQUEST getSearchInventoryCategoryV1 " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(req));
                    var data = await _InventoryServices.getSearchInventoryCategoryV1(req.userid, req.searchWord);
                    if (data.Count() > 0)
                    {
                        var items = data.ToList();
                        response.ResponseCode = "00";
                        response.ResponseMessage = "SUCCESS";
                        response.Response = items;
                    }
                    else
                    {
                        response.ResponseCode = "01";
                        response.ResponseMessage = "Failed";
                        response.Response = null;
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response.ResponseMessage = ex.Message;
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "EXCEPTION getSearchInventoryCategoryV1 " + " User ID: " + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
            }
            return Ok(response);
        }


    }
}






