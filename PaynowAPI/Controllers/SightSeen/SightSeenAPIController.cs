using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces.SightSeen;
using PaynowAPI.BusinessService.Interfaces.BBPS;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.SightSeenReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PaynowAPI.Controllers.SightSeen
{
    [Route("api/[controller]")]
    [ApiController]
    public class SightSeenAPIController : ControllerBase
    {
        public readonly ISightSeen _SightServices;
        string controllerName = string.Empty;
        string IpAddress = string.Empty;
        private IHttpContextAccessor _accessor;
        private readonly IOptions<ConfigKeys> _configKeys;
        public SightSeenAPIController(ISightSeen SightServices, IHttpContextAccessor accessor, IOptions<ConfigKeys> configKeys)
        {
            this._SightServices = SightServices;
            this._accessor = accessor;
            this._configKeys = configKeys;
        }
        [HttpPost]
        [Route("SightSeenSearch")]
        public async Task<IActionResult> SightSeenSearch(SightSeenSearchReq sightRequest)
        {
            if (ModelState.IsValid)
            {
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenSearch(sightRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("SightSeenGet")]

        public async Task<IActionResult> SightSeenGet(SightSeenGetRequest sightGetRequest)
        {

            if (ModelState.IsValid)
            {

                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenGet(sightGetRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("SightSeenBlock")]
        public async Task<IActionResult> SightSeenBlock(SightSeenBlockRequest sightBlockRequest)
        {
            if (ModelState.IsValid)
            {
                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenBlock(sightBlockRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("SightSeenBook")]
        public async Task<IActionResult> SightSeenBook(SightSeenBookRequest sightBookRequest)
        {
            if (ModelState.IsValid)
            {

                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenBook(sightBookRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("SightSeenBokingDetails")]
        public async Task<IActionResult> SightSeenBookingDetails(SightSeenGetBookigDetails sightBokingDetailsRequest)
        {
            if (ModelState.IsValid)
            {

                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenBokingDetails(sightBokingDetailsRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("SightSeenSendChange")]
        public async Task<IActionResult> SightSeenSendChange(SightSeenSendChangeReq sightSendChangeRequest)
        {
            if (ModelState.IsValid)
            {

                IpAddress = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
                controllerName = this.ControllerContext.RouteData.Values["controller"].ToString();
                long? userId = User.FindFirstValue(ClaimTypes.NameIdentifier) == null ? 0 : Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var objSightInfo = await _SightServices.SightSeenSendChange(sightSendChangeRequest, controllerName, userId, IpAddress);
                return Ok(objSightInfo);
            }
            return BadRequest();
        }
    }
}

        
    


    

