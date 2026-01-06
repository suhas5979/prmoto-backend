using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PaynowAPI.Objects.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.Auth
{
    public class BasicAuthFilter : IAuthorizationFilter
    {
        private readonly IOptions<ConfigKeys> _configKeys;
        public BasicAuthFilter(IOptions<ConfigKeys> configKeys)
        {
            this._configKeys = configKeys;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            try
            {
                string authHeader = context.HttpContext.Request.Headers["Authorization"];
                if (authHeader != null)
                {
                    var authHeaderValue = AuthenticationHeaderValue.Parse(authHeader);
                    if (authHeaderValue.Scheme.Equals(AuthenticationSchemes.Basic.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        var credentials = Encoding.UTF8
                                            .GetString(Convert.FromBase64String(authHeaderValue.Parameter ?? string.Empty))
                                            .Split(':', 2);
                        if (credentials.Length == 2)
                        {
                            //if (IsAuthorized(context, credentials[0], credentials[1]))
                            //{
                            //    return;
                            //}
                        }
                    }
                }

                //ReturnUnauthorizedResult(context);
            }
            catch (FormatException)
            {
                //ReturnUnauthorizedResult(context);
            }
        }

        //public bool IsAuthorized(AuthorizationFilterContext context, string username, string password)
        //{
        //    bool isValidUser = false;
        //    if(this._configKeys.Value.VirtualAccount_UserName.Trim() == username.Trim() && this._configKeys.Value.VirtualAccount_Password.Trim() == password.Trim())
        //    {
        //        isValidUser = true;
        //    }
        //    else
        //    {
        //        isValidUser = false;
        //    }
        //    return isValidUser;
        //    //var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
        //    //return userService.IsValidUser(username, password);

        //}

        //private void ReturnUnauthorizedResult(AuthorizationFilterContext context)
        //{
        //    // Return 401 and a basic authentication challenge (causes browser to show login dialog)
        //    //context.HttpContext.Response.Headers["WWW-Authenticate"] = $"Basic realm=\"{_realm}\"";
        //    NotifyResult notifyResult = new NotifyResult { result = "Unauthorized"};
        //    //context.Result = new ContentResult() { Content = "My error message", StatusCode = (int)HttpStatusCode.Unauthorized };
        //    //context.Result = new UnauthorizedResult();
        //    context.Result = new UnauthorizedObjectResult(notifyResult);
        //}
    }
}
