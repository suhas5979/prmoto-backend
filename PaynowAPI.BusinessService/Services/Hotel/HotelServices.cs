using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PaynowAPI.BusinessService.Common;
using PaynowAPI.BusinessService.Interfaces.Hotel;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.BBPS.Request;
using PaynowAPI.Objects.BBPS.Response;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.HotelReq;
using PaynowAPI.Objects.Response.HotelRes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace PaynowAPI.BusinessService.Services.Hotel
{
    public class HotelServices : IHotel
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        private string xml;


        public HotelServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {

            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<Authentication1> ClientLogin(AuthRequest authRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.ClientLogin;
            Authentication1 authentication1 = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(authentication1)); var json1 = JsonConvert.SerializeObject(authRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;

                var resultHotel4 = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {

                    authentication1 = JsonConvert.DeserializeObject<Authentication1>(result);
                    return authentication1;
                }
                else
                {
                    authentication1 = new Authentication1
                    {

                    };
                    return authentication1;

                }



            }
            catch (Exception ex)
            {
                authentication1 = new Authentication1
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return authentication1;
            }
        }



        public async Task<LogoutResponse> Logout(LogoutRequest logrequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.Logout;
            LogoutResponse logoutResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(logoutResponse));
                var json1 = JsonConvert.SerializeObject(logrequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    logoutResponse = JsonConvert.DeserializeObject<LogoutResponse>(result);
                    return logoutResponse;
                }
                else
                {
                    logoutResponse = new LogoutResponse
                    {

                    };
                    return logoutResponse;
                }
            }

            catch (Exception ex)
            {
                logoutResponse = new LogoutResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return logoutResponse;
            }

        }


        public async Task<TopDestinationsResponse> TopDestination(TopDestinationsRequest topdestination, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.TopDestination;
            Cities test = null;
            TopDestinationsResponse topDestinationsResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(topDestinationsResponse));
                var json1 = JsonConvert.SerializeObject(topdestination);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    topDestinationsResponse = JsonConvert.DeserializeObject<TopDestinationsResponse>(result);
                    XmlSerializer serializer = new XmlSerializer(typeof(Cities));
                    using (StringReader reader = new StringReader(topDestinationsResponse.TopDestination))
                    {
                        test = (Cities)serializer.Deserialize(reader);
                    }
                    if (topDestinationsResponse.Status == 1)
                    {
                        for (int i = 0; i < test.City.Count; i++)
                        {
                            object[] parameters =
                                {
                                                test.City[i].cityId,
                                       test.City[i].cityName,
                                       test.City[i].countryCode,
                                       test.City[i].countryName,
                                       test.City[i].cityCode,
                                       test.City[i].NewCityId,
                                       userId,
                                       DateTime.Now
                                                    };
                            string sqlQuery = "Call sp_topdestination ({0},{1},{2},{3},{4},{5});";
                            var obj = (await _context.sp_topdestination.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                        }
                        return topDestinationsResponse;
                    }
                    return topDestinationsResponse;
                }
                return topDestinationsResponse;
            }

            catch (Exception ex)
            {
                topDestinationsResponse = new TopDestinationsResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return topDestinationsResponse;
            }
        }



        public async Task<CountryListResponse> Country(CountryListRequest countryrequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.Country;
            Countries test = null;
            CountryListResponse countryListResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(countryListResponse));
                var json1 = JsonConvert.SerializeObject(countryrequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    countryListResponse = JsonConvert.DeserializeObject<CountryListResponse>(result);
                    XmlSerializer serializer = new XmlSerializer(typeof(Countries));
                    using (StringReader reader = new StringReader(countryListResponse.CountryList))
                    {
                        test = (Countries)serializer.Deserialize(reader);
                    }
                    if (countryListResponse.Status == 1)
                    {
                        for (int i = 0; i < test.Country.Count; i++)
                        {
                            object[] parameters =
                                {
                                                test.Country[i].Code,
                                       test.Country[i].Name,
                                       userId,
                                       DateTime.Now
                                                    };
                            string sqlQuery = "Call sp_country ({0},{1},{2},{3});";
                            var obj = (await _context.sp_country.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                        }
                        return countryListResponse;
                    }
                    return countryListResponse;
                }
                return countryListResponse;
            }

            catch (Exception ex)
            {
                countryListResponse = new CountryListResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return countryListResponse;
            }
        }





        public async Task<GetDestinationSearchStaticDataModel> SearchCity(GetDestinationSearchStaticDataRequest searchStaticDataRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.SearchCity;
            GetDestinationSearchStaticDataModel test = null;
            GetDestinationSearchStaticDataModel getDestinationSearchStaticDataModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(test));
                var json1 = JsonConvert.SerializeObject(searchStaticDataRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {

                    test = JsonConvert.DeserializeObject<GetDestinationSearchStaticDataModel>(result);
                }
                if (test.Status == 1)
                {
                    for (int i = 0; i < test.Destinations.Count; i++)
                    {
                        object[] parameters =
                            {
                                       test.Destinations[i].CityName,
                                       test.Destinations[i].CountryCode,
                                       test.Destinations[i].CountryName,
                                       test.Destinations[i].DestinationId,
                                       test.Destinations[i].StateProvince,
                                       test.Destinations[i].Type,
                                       userId,
                                       DateTime.Now
                                                    };
                        string sqlQuery = "Call sp_searchcity ({0},{1},{2},{3},{4},{5},{6},{7});";
                        var obj = (await _context.sp_searchcity.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return test;
                }
                return test;
            }

            catch (Exception ex)
            {
                test = new GetDestinationSearchStaticDataModel
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return test;
            }
        }



        public async Task<GetDestinationSearchStaticDataHotelResponse> SearchHotel(GetDestinationSearchStaticDataRequest hotelrequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.SearchHotel;
            GetDestinationSearchStaticDataHotelResponse test = null;
            GetDestinationSearchStaticDataHotelResponse getDestinationSearchStaticDataHotelResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(test));
                var json1 = JsonConvert.SerializeObject(hotelrequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    test = JsonConvert.DeserializeObject<GetDestinationSearchStaticDataHotelResponse>(result);
                }
                if (test.Status == 1)
                {
                    for (int i = 0; i < test.Destinations.Count; i++)
                    {
                        object[] parameters =
                            {
                                       test.Destinations[i].CityName,
                                       test.Destinations[i].CountryCode,
                                       test.Destinations[i].CountryName,
                                       test.Destinations[i].DestinationId,
                                       test.Destinations[i].HotelName,
                                       test.Destinations[i].StateProvince,
                                       test.Destinations[i].Type,
                                       userId,
                                       DateTime.Now
                                                    };
                        string sqlQuery = "Call sp_searchhotel ({0},{1},{2},{3},{4},{5},{6},{7},{8});";
                        var obj = (await _context.sp_searchhotel.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return test;
                }
                return test;
            }
            catch (Exception ex)
            {
                test = new GetDestinationSearchStaticDataHotelResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return test;
            }
        }





        public async Task<GetTransferStaticDataResponse> TransferStaticData(GetTransferStaticDataRequest TransferStaticData, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAAPI_BaseUrl + "/" + this._configKeys.Value.HotelAAPI_PortalService + "/" + Api.HotelAAPI.TransferStaticData;
            ArrayOfBasicPortPropertyInfo test = null;
            GetTransferStaticDataResponse getTransferStaticDataResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(getTransferStaticDataResponse));
                var json1 = JsonConvert.SerializeObject(TransferStaticData);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {
                    getTransferStaticDataResponse = JsonConvert.DeserializeObject<GetTransferStaticDataResponse>(result);
                    XmlSerializer serializer = new XmlSerializer(typeof(ArrayOfBasicPortPropertyInfo));
                    using (StringReader reader = new StringReader(getTransferStaticDataResponse.TransferStaticData))
                    {
                        test = (ArrayOfBasicPortPropertyInfo)serializer.Deserialize(reader);
                    }
                    if (getTransferStaticDataResponse.Status == 1)
                    {
                        for (int i = 0; i < test.BasicPortPropertyInfo.Count; i++)
                        {
                            object[] parameters =
                                {
                                       test.BasicPortPropertyInfo[i].PortId,
                                       test.BasicPortPropertyInfo[i].CountryCode,
                                       test.BasicPortPropertyInfo[i].Destination,
                                       test.BasicPortPropertyInfo[i].PortName,
                                       test.BasicPortPropertyInfo[i].TBOCityID,

                                       userId,
                                       DateTime.Now
                                                    };
                            string sqlQuery = "Call sp_staticdata ({0},{1},{2},{3},{4},{5},{6});";
                            var obj = (await _context.sp_staticdata.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                        }
                        return getTransferStaticDataResponse;
                    }
                    return getTransferStaticDataResponse;
                }
                return getTransferStaticDataResponse;
            }

            catch (Exception ex)
            {
                getTransferStaticDataResponse = new GetTransferStaticDataResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return getTransferStaticDataResponse;
            }
        }




        public async Task<GetHotelResultResponse> GetHotelResult(GetHotelResultRequest hotelResultRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.GetHotelResult;
            GetHotelResultResponse test = null;
            GetHotelResultResponse getHotelResultResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(getHotelResultResponse));
                var json1 = JsonConvert.SerializeObject(hotelResultRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;

                if (response.IsSuccessStatusCode)
                {

                    getHotelResultResponse = JsonConvert.DeserializeObject<GetHotelResultResponse>(result);

                    if (getHotelResultResponse.HotelSearchResult.ResponseStatus == 1)
                    {
                        foreach (var item in getHotelResultResponse.HotelSearchResult.HotelResults)
                        {
                            object[] parameters =
                {

                                        //item.IsHotDeal,
                                    item.ResultIndex,
                                    item.HotelCode,
                                    item.HotelName,
                                    item.HotelCategory,
                                    item.StarRating,
                                    item.HotelPromotion,
                                    item.HotelPolicy,
                                    item.HotelPicture[0],
                                    item.HotelAddress,
                                    item.HotelContactNo,
                                    item.HotelMap,
                                    item.Latitude,
                                    item.Longitude,
                                    item.HotelLocation,
                                    item.SupplierPrice,
                                    //15
                                    item.Price.CurrencyCode,
                                    item.Price.RoomPrice,
                                    item.Price.Tax,
                                    item.Price.ExtraGuestCharge,
                                    item.Price.ChildCharge,
                                    item.Price.OtherCharges,
                                    item.Price.Discount,
                                    item.Price.PublishedPrice,
                                    item.Price.PublishedPriceRoundedOff,
                                    item.Price.OfferedPrice,
                                    item.Price.OfferedPriceRoundedOff,
                                    item.Price.AgentCommission,
                                    item.Price.AgentMarkUp,
                                    item.Price.ServiceTax,
                                    item.Price.TCS,
                                    item.Price.TDS,
                                    item.Price.ServiceCharge,
                                    item.Price.TotalGSTAmount,
                                    item.Price.GST.CGSTAmount,
                                    item.Price.GST.CGSTRate,
                                    item.Price.GST.CessAmount,
                                    item.Price.GST.CessRate,
                                    item.Price.GST.IGSTAmount,
                                    item.Price.GST.IGSTRate,
                                    item.Price.GST.SGSTAmount,
                                    item.Price.GST.SGSTRate,
                                    item.Price.GST.TaxableAmount,


                                       userId,
                                       DateTime.Now
                                                    };
                            string sqlQuery = "Call sp_hotelsearches ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41});";

                            var obj = (await _context.sp_hotelsearches.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                        }
                        return getHotelResultResponse;
                    }
                    return getHotelResultResponse;
                }




                else
                {
                    getHotelResultResponse = new GetHotelResultResponse
                    {

                    };
                    return getHotelResultResponse;
                }

            }

            catch (Exception ex)
            {
                getHotelResultResponse = new GetHotelResultResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return getHotelResultResponse;
            }
        }




        public async Task<HotelInfoResponse> HotelInfo(HotelInfoRequest hotelinfo, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.HotelInfo;
            HotelInfoResponse hotelInfoResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(hotelInfoResponse));
                var json1 = JsonConvert.SerializeObject(hotelinfo);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    hotelInfoResponse = JsonConvert.DeserializeObject<HotelInfoResponse>(result);
                    return hotelInfoResponse;
                }
                else
                {
                    hotelInfoResponse = new HotelInfoResponse
                    {

                    };
                    return hotelInfoResponse;
                }
            }

            catch (Exception ex)
            {
                hotelInfoResponse = new HotelInfoResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return hotelInfoResponse;
            }
        }


        public async Task<GetHotelRoomResponse> HotelRoom(GetHotelRoomRequest hotelroom, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.HotelRoom;
            GetHotelRoomResponse getHotelRoomResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(getHotelRoomResponse));
                var json1 = JsonConvert.SerializeObject(hotelroom);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    getHotelRoomResponse = JsonConvert.DeserializeObject<GetHotelRoomResponse>(result);

                    if (getHotelRoomResponse.GetHotelRoomResult.ResponseStatus == 1)
                    {

                        foreach (var item in getHotelRoomResponse.GetHotelRoomResult.HotelRoomsDetails)
                        {
                            object[] parameters =
                            {
                                        item.AvailabilityType,
                                        item.ChildCount,
                                         item.RequireAllPaxDetails,
                                          item.RoomId,
                                           item.RoomStatus,
                                            item.RoomIndex,
                                             item.RoomTypeCode,
                                              item.RoomDescription,
                                               item.RoomTypeName,
                                                item.RatePlanCode,
                                                 item.RatePlan,
                                                  item.RatePlanName,
                                                   item.InfoSource,
                                                   item.SequenceNo,
                                                   item.IsPerStay,
                                                   item.SupplierPrice,
                                                   item.RoomPromotion,
                                                   item.Amenities[0],
                                                   item.Amenity[0],
                                                   item.SmokingPreference,
                                                   item.LastCancellationDate,
                                                   item.LastVoucherDate,
                                                   item.CancellationPolicy,
                                                   item.Inclusion[0],
                                                   item.IsPassportMandatory,
                                                   item.IsPANMandatory,
                                                   item.DayRates[0].Amount,
                                                   item.DayRates[0].Date,



                                    item.Price.CurrencyCode,
                                     item.Price.RoomPrice,
                                      item.Price.Tax,
                                       item.Price.ExtraGuestCharge,
                                        item.Price.ChildCharge,
                                         item.Price.OtherCharges,
                                         item.Price.Discount,
                                     item.Price.PublishedPrice,
                                     item.Price.PublishedPriceRoundedOff,
                                     item.Price.OfferedPrice,
                                     item.Price.OfferedPriceRoundedOff,
                                     item.Price.AgentCommission,
                                     item.Price.AgentMarkUp,
                                     item.Price.ServiceTax,
                                     item.Price.TCS,
                                     item.Price.TDS,
                                     item.Price.ServiceCharge,
                                     item.Price.TotalGSTAmount,


                                     item.CancellationPolicies[0].Charge,
                                     item.CancellationPolicies[0].ChargeType,
                                     item.CancellationPolicies[0].Currency,
                                     item.CancellationPolicies[0].FromDate,
                                     item.CancellationPolicies[0].ToDate,


                                    item.Price.GST.CGSTAmount,
                                    item.Price.GST.CGSTRate,
                                    item.Price.GST.CessAmount,
                                    item.Price.GST.CessRate,
                                    item.Price.GST.IGSTAmount,
                                    item.Price.GST.IGSTRate,
                                    item.Price.GST.SGSTAmount,
                                    item.Price.GST.SGSTRate,
                                    item.Price.GST.TaxableAmount

                                                                                  };
                            string sqlQuery = "Call sp_hotelroom ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59});";
                            var obj = (await _context.sp_hotelroom.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                        }
                        return getHotelRoomResponse;
                    }
                    return getHotelRoomResponse;
                }



                else
                {
                    getHotelRoomResponse = new GetHotelRoomResponse
                    {

                    };
                    return getHotelRoomResponse;
                }
            }

            catch (Exception ex)
            {
                getHotelRoomResponse = new GetHotelRoomResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return getHotelRoomResponse;
            }
        }




        public async Task<BlockRoomResponse> BlockRoom(BlockRoomRequest blockroom, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.BlockRoom;
            BlockRoomResponse blockRoomResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(blockRoomResponse));
                var json1 = JsonConvert.SerializeObject(blockroom);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    blockRoomResponse = JsonConvert.DeserializeObject<BlockRoomResponse>(result);

                    if (blockRoomResponse.BlockRoomResult.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {


                                    blockRoomResponse.BlockRoomResult.HotelName,
                                    blockRoomResponse.BlockRoomResult.AddressLine1,
                                    blockRoomResponse.BlockRoomResult.AddressLine2,
                                    blockRoomResponse.BlockRoomResult.StarRating,

                                    blockRoomResponse.BlockRoomResult.Latitude,
                                    blockRoomResponse.BlockRoomResult.Longitude,
                                    blockRoomResponse.BlockRoomResult.BookingAllowedForRoamer,
                                    //blockRoomResponse.BlockRoomResult.AncillaryServices[0],
                                    //blockRoomResponse.BlockRoomResult.ValidationsAtConfirm[0],

                                    //9
                                    blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].AvailabilityType,
                                     blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].ChildCount,
                                      blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RequireAllPaxDetails,
                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomId,
                                        blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomStatus,
                                         blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomIndex,
                                          blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomTypeCode,
                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomDescription,
                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomTypeName,
                                        blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RatePlanCode,
                                         blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RatePlan,
                                          blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RatePlanName,
                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].InfoSource,
                                            blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].SequenceNo,
                                             blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].IsPerStay,
                                              blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].SupplierPrice,
                                               blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].RoomPromotion,
                                                blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Amenities[0],
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Amenity[0],
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].SmokingPreference,
                                                 //blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].BedTypes[0],
                                                // blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].HotelSupplements[0],
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].LastCancellationDate,
                                               //  blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].SupplierSpecificData,
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].LastVoucherDate,
                                               //  blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicy,
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Inclusion[0],
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].IsPassportMandatory,
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].IsPANMandatory,
                                                 //38

                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].DayRates[0].Amount,
                                                // blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].DayRates[0].Date,
                                                 //40
                                                 blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.CurrencyCode,
                                                  blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.RoomPrice,
                                                   blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.Tax,
                                                    blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.ExtraGuestCharge,
                                                     blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.ChildCharge,
                                                      blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.OtherCharges,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.Discount,
                                                        blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.PublishedPrice,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.PublishedPriceRoundedOff,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.OfferedPrice,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.OfferedPriceRoundedOff,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.AgentCommission,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.AgentMarkUp,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.ServiceTax,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.TCS,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.TDS,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.ServiceCharge,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.TotalGSTAmount,
                                                       //58


                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicies[0].Charge,
                                                       blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicies[0].ChargeType,
                                                        blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicies[0].Currency,
                                                         blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicies[0].FromDate,
                                                          blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].CancellationPolicies[0].ToDate,
                                                          //63


                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.CGSTAmount,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.CGSTRate,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.CessAmount,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.CessRate,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.IGSTAmount,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.IGSTRate,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.SGSTAmount,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.SGSTRate,
                                                           blockRoomResponse.BlockRoomResult.HotelRoomsDetails[0].Price.GST.TaxableAmount
                                                                                  };
                        //72  //65
                        string sqlQuery = "Call sp_blockroom ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64});";
                        var obj = (await _context.sp_blockroom.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return blockRoomResponse;

                }

                else
                {
                    blockRoomResponse = new BlockRoomResponse
                    {

                    };
                    return blockRoomResponse;

                }
            }
            catch (Exception ex)
            {
                blockRoomResponse = new BlockRoomResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return blockRoomResponse;
            }
        }






        public async Task<HotelBookResponse> BookHotel(HotelBookRequest bookRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.BookHotel;
            HotelBookResponse hotelBookResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(hotelBookResponse));
                var json1 = JsonConvert.SerializeObject(bookRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    hotelBookResponse = JsonConvert.DeserializeObject<HotelBookResponse>(result);
                    if (hotelBookResponse.BookResult.ResponseStatus == 1)
                    {
                        object[] parameters =
                             {
                                    hotelBookResponse.BookResult.VoucherStatus,
                                    hotelBookResponse.BookResult.Status,
                                    hotelBookResponse.BookResult.HotelBookingStatus,
                                    hotelBookResponse.BookResult.InvoiceNumber,
                                    hotelBookResponse.BookResult.ConfirmationNo,
                                    hotelBookResponse.BookResult.BookingRefNo,
                                    hotelBookResponse.BookResult.BookingId,
                                    hotelBookResponse.BookResult.IsPriceChanged,
                                    hotelBookResponse.BookResult.IsCancellationPolicyChanged

                                };
                        string sqlQuery = "Call sp_bookhotel ({0},{1},{2},{3},{4},{5},{6},{7},{8});";
                        var obj = (await _context.sp_bookhotel.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return hotelBookResponse;
                }

                else
                {
                    hotelBookResponse = new HotelBookResponse
                    {

                    };
                    return hotelBookResponse;

                }
            }
            catch (Exception ex)
            {
                hotelBookResponse = new HotelBookResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return hotelBookResponse;
            }
        }




        public async Task<GetBookingDetailResponse> GetBookingDetail(GetBookingDetailRequest bookingdetailRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.GetBookingDetail;
            GetBookingDetailResponse getBookingDetailResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(getBookingDetailResponse));
                var json1 = JsonConvert.SerializeObject(bookingdetailRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    getBookingDetailResponse = JsonConvert.DeserializeObject<GetBookingDetailResponse>(result);
                    if (getBookingDetailResponse.GetBookingDetailResult.ResponseStatus == 1)
                    {
                        object[] parameters =
                             {
                                    getBookingDetailResponse.GetBookingDetailResult.VoucherStatus,
                                    getBookingDetailResponse.GetBookingDetailResult.Status,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelBookingStatus,
                                    getBookingDetailResponse.GetBookingDetailResult.ConfirmationNo,
                                    getBookingDetailResponse.GetBookingDetailResult.BookingRefNo,
                                    getBookingDetailResponse.GetBookingDetailResult.BookingId,
                                    getBookingDetailResponse.GetBookingDetailResult.IsPriceChanged,
                                    getBookingDetailResponse.GetBookingDetailResult.IsCancellationPolicyChanged,
                                    getBookingDetailResponse.GetBookingDetailResult.AgentRemarks,
                                    getBookingDetailResponse.GetBookingDetailResult.BookingSource,
                                    getBookingDetailResponse.GetBookingDetailResult.CreditNoteGSTIN,
                                    getBookingDetailResponse.GetBookingDetailResult.GSTIN,
                                    getBookingDetailResponse.GetBookingDetailResult.GuestNationality,
                                  //  getBookingDetailResponse.GetBookingDetailResult.HotelPolicyDetail,
                                    getBookingDetailResponse.GetBookingDetailResult.IntHotelPassportDetails,
                                    getBookingDetailResponse.GetBookingDetailResult.InvoiceAmount,
                                    getBookingDetailResponse.GetBookingDetailResult.InvoiceCreatedOn,
                                    getBookingDetailResponse.GetBookingDetailResult.InvoiceNo,
                                    getBookingDetailResponse.GetBookingDetailResult.IsCorporate,
                                    getBookingDetailResponse.GetBookingDetailResult.IsTcsApplicableOnVoucher,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelConfirmationNo,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelCode,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelId,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelName,
                                    getBookingDetailResponse.GetBookingDetailResult.TBOHotelCode,
                                    getBookingDetailResponse.GetBookingDetailResult.StarRating,
                                    getBookingDetailResponse.GetBookingDetailResult.AddressLine1,
                                    getBookingDetailResponse.GetBookingDetailResult.AddressLine2,
                                    getBookingDetailResponse.GetBookingDetailResult.CountryCode,
                                    getBookingDetailResponse.GetBookingDetailResult.Latitude,
                                    getBookingDetailResponse.GetBookingDetailResult.Longitude,
                                    getBookingDetailResponse.GetBookingDetailResult.City,
                                    getBookingDetailResponse.GetBookingDetailResult.CityId,
                                    getBookingDetailResponse.GetBookingDetailResult.CheckInDate,
                                    getBookingDetailResponse.GetBookingDetailResult.InitialCheckInDate,
                                    getBookingDetailResponse.GetBookingDetailResult.CheckOutDate,
                                    getBookingDetailResponse.GetBookingDetailResult.InitialCheckOutDate,
                                   // getBookingDetailResponse.GetBookingDetailResult.LastCancellationDate,
                                    //getBookingDetailResponse.GetBookingDetailResult.LastVoucherDate,
                                    getBookingDetailResponse.GetBookingDetailResult.NoOfRooms,
                                    getBookingDetailResponse.GetBookingDetailResult.BookingDate,
                                    getBookingDetailResponse.GetBookingDetailResult.SpecialRequest,
                                    getBookingDetailResponse.GetBookingDetailResult.IsDomestic,
                                    getBookingDetailResponse.GetBookingDetailResult.BookingAllowedForRoamer,
                                   //44

                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].AdultCount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].AvailabilityType,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].ChildCount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RequireAllPaxDetails,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomId,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomStatus,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomIndex,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomTypeCode,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomDescription,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomTypeName,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RatePlanCode,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RatePlan,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].IsPerStay,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].SupplierPrice,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].RoomPromotion,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Amenities[0],
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Amenity[0],
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].SmokingPreference,
                                  //getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].BedTypes[0],
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelSupplements,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].LastCancellationDate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].LastVoucherDate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicy,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Inclusion[0],
                                 // 24
                                 //44+24=68

                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].Age,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].Email,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].FirstName,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].GSTCompanyAddress,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].GSTCompanyContactNumber,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].GSTCompanyEmail,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].GSTCompanyName,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].GSTNumber,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].LastName,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].LeadPassenger,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].MiddleName,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PAN,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PassportExpDate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PassportIssueDate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PassportNo,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PaxId,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].PaxType,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].Phoneno,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].HotelPassenger[0].Title,
                                    //19
                                    //68+19=87

                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.CurrencyCode,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.RoomPrice,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.Tax,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.ExtraGuestCharge,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.ChildCharge,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.OtherCharges,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.Discount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.PublishedPrice,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.PublishedPriceRoundedOff,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.OfferedPrice,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.OfferedPriceRoundedOff,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.AgentCommission,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.AgentMarkUp,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.ServiceTax,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.TCS,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.TDS,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.ServiceCharge,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.TotalGSTAmount,

                                    //18
                                    //87+18=105

                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicies[0].Charge,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicies[0].ChargeType,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicies[0].Currency,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicies[0].FromDate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].CancellationPolicies[0].ToDate,
                                    //5
                                    //105+5=110
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.CGSTAmount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.CGSTRate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.CessAmount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.CessRate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.IGSTAmount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.IGSTRate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.SGSTAmount,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.SGSTRate,
                                    getBookingDetailResponse.GetBookingDetailResult.HotelRoomsDetails[0].Price.GST.TaxableAmount
                                    //9
                                    //110+9=119
                                    //db 116-1=115

                                };
                        string sqlQuery = "Call sp_getbookingdetail ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73},{74},{75},{76},{77},{78},{79},{80},{81},{82},{83},{84},{85},{86},{87},{88},{89},{90},{91},{92},{93},{94},{95},{96},{97},{98},{99},{100},{101},{102},{103},{104},{105},{106},{107},{108},{109},{110},{111},{112},{113},{114});";
                        var obj = (await _context.sp_getbookingdetail.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return getBookingDetailResponse;
                }

                else
                {
                    getBookingDetailResponse = new GetBookingDetailResponse
                    {

                    };
                    return getBookingDetailResponse;

                }
            }
            catch (Exception ex)
            {
                getBookingDetailResponse = new GetBookingDetailResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return getBookingDetailResponse;
            }
        }


        public async Task<SendChangeResponse> SendChange(SendChangeRequest changeRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.SendChange;
            SendChangeResponse sendChangeResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(sendChangeResponse));
                var json1 = JsonConvert.SerializeObject(changeRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    sendChangeResponse = JsonConvert.DeserializeObject<SendChangeResponse>(result);
                    if (sendChangeResponse.HotelChangeRequestResult.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                    sendChangeResponse.HotelChangeRequestResult.B2B2BStatus,
                                    sendChangeResponse.HotelChangeRequestResult.CancellationChargeBreakUp,
                                    sendChangeResponse.HotelChangeRequestResult.TotalServiceCharge,
                                    sendChangeResponse.HotelChangeRequestResult.ChangeRequestId,
                                    sendChangeResponse.HotelChangeRequestResult.ChangeRequestStatus
                                };
                        string sqlQuery = "Call sp_SendChange ({0},{1},{2},{3},{4});";
                        var obj = (await _context.sp_SendChange.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return sendChangeResponse;
                }
                else
                {
                    sendChangeResponse = new SendChangeResponse
                    {

                    };
                    return sendChangeResponse;
                }
            }

            catch (Exception ex)
            {
                sendChangeResponse = new SendChangeResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return sendChangeResponse;
            }
        }



        public async Task<GetChangeRequestStatusResponse> GetChangeStatus(GetChangeRequestStatus getchangestatusRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.HotelAPI_BaseUrl + "/" + this._configKeys.Value.HotelAPI_PortalService + "/" + Api.HotelAPI.GetChangeStatus;
            GetChangeRequestStatusResponse getChangeRequestStatusResponse = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request CreateCustomer " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(getChangeRequestStatusResponse));
                var json1 = JsonConvert.SerializeObject(getchangestatusRequest);
                response = CommonFunction.Hotelfunction(url, json1, this._configKeys);
                var result = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    getChangeRequestStatusResponse = JsonConvert.DeserializeObject<GetChangeRequestStatusResponse>(result);
                    return getChangeRequestStatusResponse;
                }
                else
                {
                    getChangeRequestStatusResponse = new GetChangeRequestStatusResponse
                    {

                    };
                    return getChangeRequestStatusResponse;
                }
            }

            catch (Exception ex)
            {
                getChangeRequestStatusResponse = new GetChangeRequestStatusResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return getChangeRequestStatusResponse;
            }
        }
    }
}
