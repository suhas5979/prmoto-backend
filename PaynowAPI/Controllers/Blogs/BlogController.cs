using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;

using PaynowAPI.Objects.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.Objects.Response.FlightAdmin;
using PaynowAPI.Objects.Request.FlightAdmin;
using PaynowAPI.BusinessService.Interfaces.Blogs;
using static PaynowAPI.Objects.Response.FlightAdmin.GetAuthorsBlogResponse;

namespace PaynowAPI.Controllers.Blogs
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        public readonly IBlog _AdminServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;

        public UtilFunction utilFunction = new UtilFunction();
        public BlogController(IBlog UserServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._AdminServices = UserServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }

        [HttpPost]
        [Route("GetBlogCategories")]
        public async Task<IActionResult> GetBlogCategories(GetBlogCategoriesRequest Request)
        {
            GetBlogCategoriesResponse response = new GetBlogCategoriesResponse { status = "1", msg = "Failed", data = new List<BlogCategories>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetBlogCategories(Request);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetBlogCategoriesResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetBlogCategoriesResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetBlogCategoriesResponse { status = "1", msg = ex.Message, data = new List<BlogCategories>() };
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("GetBlogSubCategories")]
        public async Task<IActionResult> GetBlogSubCategories(GetBlogSubCategoriesRequest Request)
        {
            GetBlogSubCategoriesResponse response = new GetBlogSubCategoriesResponse { status = "1", msg = "Failed", data = new List<BlogSubCategories>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetBlogSubCategories(Request);



                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetBlogSubCategoriesResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetBlogSubCategoriesResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetBlogSubCategoriesResponse { status = "1", msg = ex.Message, data = new List<BlogSubCategories>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("GetAuthorsBlog")]
        public async Task<IActionResult> GetAuthorsBlog(GetAuthorsBlogRequest Request)
        {
            GetAuthorsBlogResponse response = new GetAuthorsBlogResponse { status = "1", msg = "Failed", data = new List<AuthorsBlog>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetAuthorsBlog(Request);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetAuthorsBlogResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetAuthorsBlogResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetAuthorsBlogResponse { status = "1", msg = ex.Message, data = new List<AuthorsBlog>() };
                return Ok(response);
            }
        }

        [HttpPost]
        [Route("GetBlogKeywords")]
        public async Task<IActionResult> GetBlogKeywords(GetBlogKeywordsRequest Request)
        {
            GetBlogKeywordsResponse response = new GetBlogKeywordsResponse { status = "1", msg = "Failed", data = new List<BlogKeywords>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetBlogKeywords(Request);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetBlogKeywordsResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetBlogKeywordsResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetBlogKeywordsResponse { status = "1", msg = ex.Message, data = new List<BlogKeywords>() };
                return Ok(response);
            }
        }


        [HttpPost]
        [Route("InsertKeywordsBlog")]
        public async Task<IActionResult> InsertKeywordsBlog(InsertKeywordsBlogRequest requestList)
        {
            InsertKeywordsBlogResponse response = new InsertKeywordsBlogResponse { status = "1", msg = "Failed" };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var objGetPropertyMembers = await _AdminServices.InsertKeywordsBlog(requestList);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        if (objGetPropertyMembers.ToList()[0].Result == "Y")
                        {
                            response = new InsertKeywordsBlogResponse { status = "0", msg = "Success", result = objGetPropertyMembers.ToList() };
                        }
                        else
                        {
                            response = new InsertKeywordsBlogResponse { status = "1", msg = "Failed", result = objGetPropertyMembers.ToList() };
                        }
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "addEmployee" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response = new InsertKeywordsBlogResponse { status = "1", msg = ex.Message };
                return Ok(response);
            }
        }


        [HttpPost]
        [Route("SaveEditedBlog")]
        public async Task<IActionResult> SaveEditedBlog(SaveEditedBlogRequest requestList)
        {
            SaveEditedBlogResponse response = new SaveEditedBlogResponse { status = "1", msg = "Failed" };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var objGetPropertyMembers = await _AdminServices.SaveEditedBlog(requestList);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        if (objGetPropertyMembers.ToList()[0].Result == "Y")
                        {
                            response = new SaveEditedBlogResponse { status = "0", msg = "Success", result = objGetPropertyMembers.ToList() };
                        }
                        else
                        {
                            response = new SaveEditedBlogResponse { status = "1", msg = "Failed", result = objGetPropertyMembers.ToList() };
                        }
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "addEmployee" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response = new SaveEditedBlogResponse { status = "1", msg = ex.Message };
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("publishBlog")]
        public async Task<IActionResult> publishBlog(publishBlogRequest requestList)
        {
            publishBlogResponse response = new publishBlogResponse { status = "1", msg = "Failed" };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var objGetPropertyMembers = await _AdminServices.publishBlog(requestList);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        if (objGetPropertyMembers.ToList()[0].Result == "Y")
                        {
                            response = new publishBlogResponse { status = "0", msg = "Success", result = objGetPropertyMembers.ToList() };
                        }
                        else
                        {
                            response = new publishBlogResponse { status = "1", msg = "Failed", result = objGetPropertyMembers.ToList() };
                        }
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "addEmployee" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response = new publishBlogResponse { status = "1", msg = ex.Message };
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("GetPublishedBlogPost")]
        public async Task<IActionResult> GetPublishedBlogPost(GetPublishedBlogPostRequest request)
        {
            var response = new GetPublishedBlogPostResponse
            {
                status = "1",
                msg = "Failed",
                data = new List<PublishedBlogPost>()
            };

            try
            {
                if (ModelState.IsValid)
                {
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2; // Temporary hardcoded user ID for testing

                    var objGetPropertyMembers = await _AdminServices.GetPublishedBlogPost(request);

                    if (objGetPropertyMembers.Count() > 0)
                    {
                        // Ensure schema_json is returned as valid JSON
                        foreach (var blogPost in objGetPropertyMembers)
                        {
                            // Deserialize schema_json to ensure it is in correct format
                            if (!string.IsNullOrEmpty(blogPost.schema_json))
                            {
                                // Optionally deserialize to check if it's valid JSON
                                try
                                {
                                    var jsonObject = JsonConvert.DeserializeObject(blogPost.schema_json);
                                    blogPost.schema_json = JsonConvert.SerializeObject(jsonObject, Newtonsoft.Json.Formatting.None);

                                }
                                catch (JsonException)
                                {
                                    // Handle invalid JSON if necessary
                                }
                            }
                        }

                        response = new GetPublishedBlogPostResponse
                        {
                            status = "0",
                            msg = "Success",
                            data = objGetPropertyMembers.ToList()
                        };
                    }
                    else
                    {
                        response = new GetPublishedBlogPostResponse
                        {
                            status = "1",
                            msg = "Failed",
                            data = new List<PublishedBlogPost>()
                        };
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                response = new GetPublishedBlogPostResponse
                {
                    status = "1",
                    msg = ex.Message,
                    data = new List<PublishedBlogPost>()
                };
                return Ok(response);
            }
        }


        [HttpPost]
        [Route("GetProductBlogs")]
        public async Task<IActionResult> GetProductBlogs(GetProductBlogsRequest Request)
        {
            GetProductBlogsResponse response = new GetProductBlogsResponse { status = "1", msg = "Failed", data = new List<ProductBlogs>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetProductBlogs(Request);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetProductBlogsResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetProductBlogsResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetProductBlogsResponse { status = "1", msg = ex.Message, data = new List<ProductBlogs>() };
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("GetProductBlogsEditing")]
        public async Task<IActionResult> GetProductBlogsEditing(GetProductBlogsEditingRequest Request)
        {
            GetProductBlogsEditingResponse response = new GetProductBlogsEditingResponse { status = "1", msg = "Failed", data = new List<ProductBlogsEditing>() };
            try
            {
                if (ModelState.IsValid)
                {
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;
                    var objGetPropertyMembers = await _AdminServices.GetProductBlogsEditing(Request);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        response = new GetProductBlogsEditingResponse { status = "0", msg = "Success", data = objGetPropertyMembers.ToList() };
                    }
                    else
                    {
                        response = new GetProductBlogsEditingResponse { status = "1", msg = "Failed", data = objGetPropertyMembers.ToList() };


                    }
                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {

                response = new GetProductBlogsEditingResponse { status = "1", msg = ex.Message, data = new List<ProductBlogsEditing>() };
                return Ok(response);
            }
        }
        [HttpPost]
        [Route("CreateAuthors")]
        public async Task<IActionResult> CreateAuthors(CreateAuthorsRequest requestList)
        {
            CreateAuthorsResponse response = new CreateAuthorsResponse { status = "1", msg = "Failed" };
            try
            {
                if (ModelState.IsValid)
                {
                    IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                    controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                    long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    userId = 2;

                    var objGetPropertyMembers = await _AdminServices.CreateAuthors(requestList);


                    if (objGetPropertyMembers.Count() > 0)
                    {
                        if (objGetPropertyMembers.ToList()[0].Result == "Y")
                        {
                            response = new CreateAuthorsResponse { status = "0", msg = "Success", result = objGetPropertyMembers.ToList() };
                        }
                        else
                        {
                            response = new CreateAuthorsResponse { status = "1", msg = "Failed", result = objGetPropertyMembers.ToList() };
                        }
                    }

                    return Ok(response);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "addEmployee" + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.ToString()));
                response = new CreateAuthorsResponse { status = "1", msg = ex.Message };
                return Ok(response);
            }
        }

    }
}






