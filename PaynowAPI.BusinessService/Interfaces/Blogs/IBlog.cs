using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightAdmin;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.NotificationReq;
using PaynowAPI.Objects.Request.PaymentReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalesReq;
using PaynowAPI.Objects.Request.User;
using PaynowAPI.Objects.Request.Whatsapp;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightAdmin;
using PaynowAPI.Objects.Response.FlightsRes;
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
using static PaynowAPI.Objects.Response.FlightAdmin.GetAuthorsBlogResponse;
using static PaynowAPI.Objects.Response.SalesRes.InsertSalesTrackResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesLeaveSubmitResponse;
using static PaynowAPI.Objects.Response.SalesRes.SalesProfileUpdateResponse;

namespace PaynowAPI.BusinessService.Interfaces.Blogs
{
    public interface IBlog
    {

        Task<IEnumerable<AuthenticateResponse>> authorization(string authHeader, string ip);

        Task<IEnumerable<NewAuthors>> CreateAuthors(CreateAuthorsRequest req);

        Task<IEnumerable<AuthorsBlog>> GetAuthorsBlog(GetAuthorsBlogRequest req);

        Task<IEnumerable<CreateKeywordBlog>> InsertKeywordsBlog(InsertKeywordsBlogRequest req);

        Task<IEnumerable<BlogKeywords>> GetBlogKeywords(GetBlogKeywordsRequest req);

        Task<IEnumerable<BlogCategories>> GetBlogCategories(GetBlogCategoriesRequest req);

        Task<IEnumerable<BlogSubCategories>> GetBlogSubCategories(GetBlogSubCategoriesRequest req);

        Task<IEnumerable<BlogPost>> publishBlog(publishBlogRequest req);

        Task<IEnumerable<PublishedBlogPost>> GetPublishedBlogPost(GetPublishedBlogPostRequest req);

        Task<IEnumerable<EditingBlogPost>> GetEditingBlogPost(GetEditingBlogPostRequest req);

        Task<IEnumerable<ProductBlogs>> GetProductBlogs(GetProductBlogsRequest req);

        Task<IEnumerable<ProductBlogsEditing>> GetProductBlogsEditing(GetProductBlogsEditingRequest req);

        Task<IEnumerable<GetEditBlog>> GetBlogForEditing(GetBlogForEditingRequest req);

        Task<IEnumerable<EditedBlog>> SaveEditedBlog(SaveEditedBlogRequest req);

    }
}




