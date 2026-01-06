using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces.SightSeen;
using PaynowAPI.BusinessService.Interfaces.BBPS;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.BBPS.Response;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.SightSeenReq;
using PaynowAPI.Objects.Response.SightSeenRes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace PaynowAPI.BusinessService.Services.SightSeen
{
    public  class SightSeenService:ISightSeen
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public SightSeenService(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<SightSearchResModel> SightSeenSearch(SightSeenSearchReq sightRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.CreateSight;
            SightSearchResModel sightSeenModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSeenModel));
                var json = JsonConvert.SerializeObject(sightRequest);
                response = await CommonFunction .Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sightSeenModel = JsonConvert.DeserializeObject<SightSearchResModel>(resultSight);
                    return sightSeenModel;
                }
                if (sightSeenModel.Response.ResponseStatus == 1)
                {
                    return sightSeenModel;
                }
                else
                {
                    sightSeenModel = new SightSearchResModel
                    {

                    };
                    return sightSeenModel;
                }
            }
            catch (Exception ex)
            {
                sightSeenModel = new SightSearchResModel
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSeenModel;
            }
        }
        public async Task<SightSeenGetResponse> SightSeenGet(SightSeenGetRequest sightGetRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            //   string url = "http://api.tektravels.com/" + Api.SightAPI.SightGet;
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.SightGet;
            SightSeenGetResponse sightSeenGetModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSeenGetModel));
                var json = JsonConvert.SerializeObject(sightGetRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sightSeenGetModel = JsonConvert.DeserializeObject<SightSeenGetResponse>(resultSight);
                    return sightSeenGetModel;
                }
                else
                {
                    sightSeenGetModel = new SightSeenGetResponse
                    {

                    };
                    return sightSeenGetModel;
                }
            }
            catch (Exception ex)
            {
                sightSeenGetModel = new SightSeenGetResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSeenGetModel;
            }
        }
        public async Task<SightSeenBlockResponse> SightSeenBlock(SightSeenBlockRequest sightBlockRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            // string url = "http://api.tektravels.com/" + Api.SightAPI.SightBlock;
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.SightBlock;
            SightSeenBlockResponse sightSeenBlockModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSeenBlockModel));
                var json = JsonConvert.SerializeObject(sightBlockRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sightSeenBlockModel = JsonConvert.DeserializeObject<SightSeenBlockResponse>(resultSight);
                    if (sightSeenBlockModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                      sightSeenBlockModel.Response.SightseeingBlockResult.ResultIndex,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.CityId,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.CityName,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.CountryCode,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.FromDate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.ToDate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.SightseeingName,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.SightseeingCode,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.TourIndex,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Confirmation,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.ConfirmationCode,

                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].AgeBandIndex,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].BandDescription,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].IsAgeRequired,
                                   // sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].BandQuantity,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].MaximumCount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.AgeBands[0].MinimumCount,

                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.CurrencyCode,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.BasePrice,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.Tax,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.OtherCharges,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.Discount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.PublishedPrice,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.PublishedPriceRoundedOff,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.OfferedPrice,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.OfferedPriceRoundedOff,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.AgentCommission,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.AgentMarkUp,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.ServiceTax,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.TDS,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.TotalGSTAmount,

                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.CGSTAmount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.CGSTRate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.CessAmount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.CessRate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.IGSTAmount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.IGSTRate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.SGSTAmount,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.SGSTRate,
                                      sightSeenBlockModel.Response.SightseeingBlockResult.TourPlan.Price.GST.TaxableAmount
                        };
                        string sqlQuery = "Call SP_SightSeenblock  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38});";
                        var obj = (await _context.SP_SightSeenblock.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return sightSeenBlockModel;
                }
                else
                {
                    sightSeenBlockModel = new SightSeenBlockResponse
                    {

                    };
                    return sightSeenBlockModel;
                }
            }
            catch (Exception ex)
            {
                sightSeenBlockModel = new SightSeenBlockResponse
                {
 
                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSeenBlockModel;
            }
        }
        public async Task<SightSeenBookResponse> SightSeenBook(SightSeenBookRequest sightBookRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.SightBook;
            SightSeenBookResponse sightSeenBookModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSeenBookModel));
                var json = JsonConvert.SerializeObject(sightBookRequest);
                response = await CommonFunction .Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sightSeenBookModel = JsonConvert.DeserializeObject<SightSeenBookResponse>(resultSight);
                    if (sightSeenBookModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                            sightSeenBookModel.Response.Itinerary.HotelCode,
                            sightSeenBookModel.Response.Itinerary.IsCorporate,
                            sightSeenBookModel.Response.Itinerary.BookingId,
                            sightSeenBookModel.Response.Itinerary.ConfirmationNo,
                            sightSeenBookModel.Response.Itinerary.BookingRefNo,
                            sightSeenBookModel.Response.Itinerary.IsDomestic,
                            sightSeenBookModel.Response.Itinerary.SpecialItem[0],
                            sightSeenBookModel.Response.Itinerary.SightseeingNorms,
                            sightSeenBookModel.Response.Itinerary.GuestNationality,
                            sightSeenBookModel.Response.Itinerary.PaxNames[0],
                            sightSeenBookModel.Response.Itinerary.LastCancellationDate,
                            sightSeenBookModel.Response.Itinerary.CancellationPolicy,
                            sightSeenBookModel.Response.Itinerary.GSTIN,               //13

                            sightSeenBookModel.Response.Itinerary.InvoiceNumber,
                            sightSeenBookModel.Response.Itinerary.InvoiceCreatedOn,
                            sightSeenBookModel.Response.Itinerary.InvoiceCreatedBy,
                          //sightSeenBookModel.Response.Itinerary.CreatedOn
                            sightSeenBookModel.Response.Itinerary.InvoiceCreatedByName,
                            sightSeenBookModel.Response.Itinerary.InvoiceLastModifiedBy,
                            sightSeenBookModel.Response.Itinerary.InvoiceLastModifiedByName,
                            sightSeenBookModel.Response.Itinerary.Remark[0],
                         // sightSeenBookModel.Response.Itinerary.BookingStatus,
                            sightSeenBookModel.Response.Itinerary.VoucherStatus,
                            sightSeenBookModel.Response.Itinerary.CityCode,
                            sightSeenBookModel.Response.Itinerary.CityName,

                          //sightSeenBookModel.Response.Itinerary.Sightseeings[0].CityCode,
                          //sightSeenBookModel.Response.Itinerary.Sightseeings[0].CityName,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].SightseeingCode,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].SightseeingName,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].SightseeingDate,

                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].Description,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].NumOfPax,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].AdultCount,
                            sightSeenBookModel.Response.Itinerary.Sightseeings[0].ChildCount,

                            sightSeenBookModel.Response.Itinerary.Price.CurrencyCode,
                            sightSeenBookModel.Response.Itinerary.Price.BasePrice,
                            sightSeenBookModel.Response.Itinerary.Price.Tax,
                            sightSeenBookModel.Response.Itinerary.Price.OtherCharges,
                            sightSeenBookModel.Response.Itinerary.Price.Discount,
                            sightSeenBookModel.Response.Itinerary.Price.PublishedPrice,
                            sightSeenBookModel.Response.Itinerary.Price.PublishedPriceRoundedOff,
                            sightSeenBookModel.Response.Itinerary.Price.OfferedPrice,
                            sightSeenBookModel.Response.Itinerary.Price.OfferedPriceRoundedOff,
                            sightSeenBookModel.Response.Itinerary.Price.AgentCommission,
                            sightSeenBookModel.Response.Itinerary.Price.AgentMarkUp,
                            sightSeenBookModel.Response.Itinerary.Price.ServiceTax,
                            sightSeenBookModel.Response.Itinerary.Price.TDS,
                            sightSeenBookModel.Response.Itinerary.Price.TotalGSTAmount,

                            sightSeenBookModel.Response.Itinerary.Price.GST.CGSTAmount,
                            sightSeenBookModel.Response.Itinerary.Price.GST.CGSTRate,
                            sightSeenBookModel.Response.Itinerary.Price.GST.CessAmount,
                            sightSeenBookModel.Response.Itinerary.Price.GST.CessRate,
                            sightSeenBookModel.Response.Itinerary.Price.GST.IGSTAmount,
                            sightSeenBookModel.Response.Itinerary.Price.GST.IGSTRate,
                            sightSeenBookModel.Response.Itinerary.Price.GST.SGSTAmount,
                            sightSeenBookModel.Response.Itinerary.Price.GST.SGSTRate,
                            sightSeenBookModel.Response.Itinerary.Price.GST.TaxableAmount,

                            sightSeenBookModel.Response.Itinerary.Passenger[0].Age,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].AgeBandDesc,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].ContactNo,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].DateOfBirth,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].Email,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].FirstName,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].LastName,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].LeadPassenger,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].PAN,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].PassportNo,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].PaxId,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].PaxType,
                            sightSeenBookModel.Response.Itinerary.Passenger[0].Title,

                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].CreatedBy,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].CreatedByName,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].CreatedOn,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].EventCategory,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].LastModifiedBy,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].LastModifiedByName,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].LastModifiedOn,
                            sightSeenBookModel.Response.Itinerary.BookingHistory[0].Remarks
                           //74                             
                               };
                        string sqlQuery = "Call SP_SightSeenbook  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73});";
                        var obj = (await _context.SP_SightSeenbook.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return sightSeenBookModel;
                }
                else
                {
                    sightSeenBookModel = new SightSeenBookResponse
                    {

                    };
                    return sightSeenBookModel;
                }
            }
            catch (Exception ex)
            {
                sightSeenBookModel = new SightSeenBookResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSeenBookModel;
            }
        }
        public async Task<SightSeenGetBokingResponse> SightSeenBokingDetails(SightSeenGetBookigDetails sightBokingDetailsRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            //   string url = "http://api.tektravels.com/" + Api.SightAPI.SightBokingDetails;
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.SightBokingDetails;
            SightSeenGetBokingResponse sightSeenBokingDetailsModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSeenBokingDetailsModel));
                var json = JsonConvert.SerializeObject(sightBokingDetailsRequest);
                response = await CommonFunction .Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sightSeenBokingDetailsModel = JsonConvert.DeserializeObject<SightSeenGetBokingResponse>(resultSight);
                    if (sightSeenBokingDetailsModel.Response.Error.ErrorCode == 0)
                    {
                        object[] parameters =
                        {
                             sightSeenBokingDetailsModel.Response.Itinerary.HotelCode,
                             sightSeenBokingDetailsModel.Response.Itinerary.IsCorporate,
                             sightSeenBokingDetailsModel.Response.Itinerary.BookingId,
                             sightSeenBokingDetailsModel.Response.Itinerary.ConfirmationNo,
                             sightSeenBokingDetailsModel.Response.Itinerary.BookingRefNo,
                             sightSeenBokingDetailsModel.Response.Itinerary.IsDomestic,
                             sightSeenBokingDetailsModel.Response.Itinerary.CityCode,
                             sightSeenBokingDetailsModel.Response.Itinerary.CityName,
                             sightSeenBokingDetailsModel.Response.Itinerary.GuestNationality,
                             sightSeenBokingDetailsModel.Response.Itinerary.PaxNames[0],
                             sightSeenBokingDetailsModel.Response.Itinerary.GSTIN,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceNumber,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceCreatedOn,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceCreatedBy,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceCreatedByName,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceLastModifiedBy,
                             sightSeenBokingDetailsModel.Response.Itinerary.InvoiceLastModifiedByName,
                             sightSeenBokingDetailsModel.Response.Itinerary.Remark[0],
                             sightSeenBokingDetailsModel.Response.Itinerary.BookingStatus,
                             sightSeenBokingDetailsModel.Response.Itinerary.VoucherStatus,
                             sightSeenBokingDetailsModel.Response.Itinerary.VoucherURL,
                           //sightSeenBokingDetailsModel.Response.Itinerary.SightseeingContactInfo,
                                        //22                       
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].SightseeingCode,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].SightseeingName,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].SightseeingDate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].TourLanguage,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].NumOfPax,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].AdultCount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].ChildCount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].LastCancellationDate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].SupplierPrice,
                             sightSeenBokingDetailsModel.Response.Itinerary.Sightseeings[0].CancellationPolicy,
                                          //10
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.CurrencyCode,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.BasePrice,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.Tax,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.OtherCharges,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.Discount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.PublishedPrice,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.PublishedPriceRoundedOff,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.OfferedPrice,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.OfferedPriceRoundedOff,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.AgentCommission,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.AgentMarkUp,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.ServiceTax,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.TDS,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.TotalGSTAmount,
                                                           //14
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.CGSTAmount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.CGSTRate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.CessAmount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.CessRate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.IGSTAmount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.IGSTRate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.SGSTAmount,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.SGSTRate,
                             sightSeenBokingDetailsModel.Response.Itinerary.Price.GST.TaxableAmount,
                                                                   //9
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].Age,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].AgeBandDesc,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].ContactNo,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].DateOfBirth,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].Email,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].FirstName,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].LastName,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].LeadPassenger,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].PAN,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].PassportNo,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].PaxId,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].PaxType,
                            sightSeenBokingDetailsModel.Response.Itinerary.Passenger[0].Title,
                                                         //13
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].CreatedBy,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].CreatedByName,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].CreatedOn,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].EventCategory,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].LastModifiedBy,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].LastModifiedByName,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].LastModifiedOn,
                            sightSeenBokingDetailsModel.Response.Itinerary.BookingHistory[0].Remarks                                                               //76
                        };
                        string sqlQuery = "Call SP_SightSeenGetDetails  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73},{74});";
                        var obj = (await _context.SP_SightSeenGetDetails.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return sightSeenBokingDetailsModel;
                }
                else
                {
                    sightSeenBokingDetailsModel = new SightSeenGetBokingResponse
                    {

                    };
                    return sightSeenBokingDetailsModel;
                }
            }
            catch (Exception ex)
            {
                sightSeenBokingDetailsModel = new SightSeenGetBokingResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSeenBokingDetailsModel;
            }
        }
        public async Task<SightSeenChangeRes> SightSeenSendChange(SightSeenSendChangeReq sightSendChangeRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            //   string url = "http://api.tektravels.com/" + Api.SightAPI.SightSendChange;
            string url = this._configKeys.Value.SightSeenSearchUrl + "/" + Api.SightAPI.SightSendChange;
            SightSeenChangeRes sightSendChangesModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request SightSeenSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sightSendChangesModel));
                var json = JsonConvert.SerializeObject(sightSendChangeRequest);
                response = await CommonFunction .Sightseenfunction(url, json, this._configKeys);
                var resultSight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)          //res
                {
                    sightSendChangesModel = JsonConvert.DeserializeObject<SightSeenChangeRes>(resultSight);
                    if (sightSendChangesModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                sightSendChangesModel.Response.Error.ErrorCode,
                                sightSendChangesModel.Response.Error.ErrorMessage,
                                sightSendChangesModel.Response.TraceId,
                                 sightSendChangesModel.Response.ChangeRequestId,
                                 sightSendChangesModel.Response.ChangeRequestStatus,
                             //  sightSendChangesModel.Response.Status,
                                 sightSendChangesModel.Response.RefundedAmount,
                                 sightSendChangesModel.Response.CancellationCharge
                        };
                        string sqlQuery = "Call SP_SightSeenChange  ({0},{1},{2},{3},{4},{5},{6});";
                        var obj = (await _context.SP_SightSeenChange.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return sightSendChangesModel;
                }
                else
                {
                    sightSendChangesModel = new SightSeenChangeRes
                    {

                    };
                    return sightSendChangesModel;
                }
            }
            catch (Exception ex)
            {
                sightSendChangesModel = new SightSeenChangeRes
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sightSendChangesModel;
            }
        }
    }
}





    

