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
using System.Xml.Serialization;
using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.BusinessService.Interfaces.Pms;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.BusinessService.Interfaces.Sales;
using PaynowAPI.Objects.Request.SalesReq;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Response.PaymentRes;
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
using PaynowAPI.BusinessService.Interfaces.Blogs;
using PaynowAPI.Objects.Response.FlightAdmin;
using PaynowAPI.Objects.Request.FlightAdmin;
using static PaynowAPI.Objects.Response.FlightAdmin.GetAuthorsBlogResponse;

namespace PaynowAPI.BusinessService.Services.Blogs
{
    public class BlogServices : IBlog
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public BlogServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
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

        public async Task<IEnumerable<BlogCategories>> GetBlogCategories(GetBlogCategoriesRequest req)

        {



            object[] parameters = { };

            string sqlQuery = "Call sp_r_seo_get_blog_categories();";

            return (await _context.sp_r_seo_get_blog_categories.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<BlogSubCategories>> GetBlogSubCategories(GetBlogSubCategoriesRequest req)

        {



            object[] parameters = { req.categoryid };

            string sqlQuery = "Call sp_r_seo_get_blog_sub_categories({0});";

            return (await _context.sp_r_seo_get_blog_sub_categories.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }



        public async Task<IEnumerable<AuthorsBlog>> GetAuthorsBlog(GetAuthorsBlogRequest req)

        {



            object[] parameters = { req.slug };

            string sqlQuery = "Call sp_r_seo_get_authors({0});";

            return (await _context.sp_r_seo_get_authors.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }



        public async Task<IEnumerable<BlogKeywords>> GetBlogKeywords(GetBlogKeywordsRequest req)

        {



            object[] parameters = { };

            string sqlQuery = "Call sp_r_seo_get_blog_keywords();";

            return (await _context.sp_r_seo_get_blog_keywords.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }



        public async Task<IEnumerable<NewAuthors>> CreateAuthors(CreateAuthorsRequest req)

        {



            object[] parameters = { req.p_name, req.p_username, req.p_email, req.p_bio, req.p_profile_image, req.p_website_url, req.p_social_links, req.slug };

            string sqlQuery = "Call sp_r_seo_creare_authors({0},{1},{2},{3},{4},{5},{6},{7});";

            return (await _context.sp_r_seo_creare_authors.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<CreateKeywordBlog>> InsertKeywordsBlog(InsertKeywordsBlogRequest req)

        {



            object[] parameters = { req.tempid, req.keyword };

            string sqlQuery = "Call sp_r_seo_insert_keywords({0},{1});";

            return (await _context.sp_r_seo_insert_keywords.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<BlogsByAuthors>> GetBlogsByAuthors(GetBlogsByAuthorsRequest req)

        {



            object[] parameters = { req.author_slug };

            string sqlQuery = "Call sp_r_seo_get_blog_post_by_authors({0});";

            return (await _context.sp_r_seo_get_blog_post_by_authors.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }





        public async Task<IEnumerable<ProductBlogs>> GetProductBlogs(GetProductBlogsRequest req)

        {



            object[] parameters = { req.product_name, req.type };

            string sqlQuery = "Call sp_r_seo_get_all_blog_post({0},{1});";

            return (await _context.sp_r_seo_get_all_blog_post.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<ProductBlogsEditing>> GetProductBlogsEditing(GetProductBlogsEditingRequest req)

        {



            object[] parameters = { req.product_name, req.type };

            string sqlQuery = "Call sp_r_seo_get_all_blog_post_editing({0},{1});";

            return (await _context.sp_r_seo_get_all_blog_post_editing.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<GetEditBlog>> GetBlogForEditing(GetBlogForEditingRequest req)

        {



            object[] parameters = { req.tempid, req.postid };

            string sqlQuery = "Call sp_r_seo_get_blog_for_editing({0},{1});";

            return (await _context.sp_r_seo_get_blog_for_editing.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<EditedBlog>> SaveEditedBlog(SaveEditedBlogRequest req)

        {



            object[] parameters = { req.p_temp_post_id, req.p_post_title, req.p_post_content, req.p_post_excerpt, req.p_post_author, req.p_post_featured_image, req.p_status, req.p_product_name, req.p_post_keywords, req.p_post_featured_image_title, req.p_post_featured_image_desc, req.p_post_featured_image_alt, req.p_post_category, req.p_post_subcategory, req.p_slug };

            string sqlQuery = "Call sp_r_seo_save_blog_editing({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14});";

            return (await _context.sp_r_seo_save_blog_editing.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<PublishedBlogPost>> GetPublishedBlogPost(GetPublishedBlogPostRequest req)

        {



            object[] parameters = { req.p_slug };

            string sqlQuery = "Call sp_r_seo_get_published_blog_post({0});";

            return (await _context.sp_r_seo_get_published_blog_post.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<EditingBlogPost>> GetEditingBlogPost(GetEditingBlogPostRequest req)

        {



            object[] parameters = { req.p_slug };

            string sqlQuery = "Call sp_r_seo_get_published_blog_post_editing({0});";

            return (await _context.sp_r_seo_get_published_blog_post_editing.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }

        public async Task<IEnumerable<BlogPost>> publishBlog(publishBlogRequest req)

        {



            object[] parameters = { req.p_temp_post_id, req.p_post_title, req.p_post_content, req.p_post_excerpt, req.p_post_author, req.p_post_featured_image, req.p_status, req.p_product_name, req.p_post_keywords, req.p_post_featured_image_title, req.p_post_featured_image_desc, req.p_post_featured_image_alt, req.p_post_category, req.p_post_subcategory, req.p_slug };

            string sqlQuery = "Call sp_r_seo_publish_blog_post_v1({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14});";

            return (await _context.sp_r_seo_publish_blog_post_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());

        }




    }
}








