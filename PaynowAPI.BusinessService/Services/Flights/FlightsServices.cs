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

namespace PaynowAPI.BusinessService.Services.Flights
{
    public class FlightsServices : IFlights
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public FlightsServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }
        public async Task<FlightSearchResponse> FlightSearch(FlightSearchRequest flightsearch, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightSearchs;
            FlightSearchResponse flightsearchModel = null;
            var json = JsonConvert.SerializeObject(flightsearch);
            response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
            var resultFlight = response.Content.ReadAsStringAsync().Result;
            if (response.IsSuccessStatusCode)
            {
                flightsearchModel = JsonConvert.DeserializeObject<FlightSearchResponse>(resultFlight);
                return flightsearchModel;
            }
            else
            {
                flightsearchModel = new FlightSearchResponse
                {

                };
                return flightsearchModel;
            }
        }
        public async Task<FlightGetAgencyBalResponse> FlightGetAgency(FlightGetAgencyBalRequest flightAgencyrequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightAgency;
            FlightGetAgencyBalResponse flightagencyModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightGetAgency " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightagencyModel));
                var json = JsonConvert.SerializeObject(flightAgencyrequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightagencyModel = JsonConvert.DeserializeObject<FlightGetAgencyBalResponse>(resultFlight);
                    if (flightagencyModel.Status == 1)
                    {
                        object[] parameters =
                        {
                                   flightagencyModel.AgencyType,
                                   flightagencyModel.CashBalance,
                                   flightagencyModel.CashBalanceInPrefCurrency,
                                   flightagencyModel.CreditBalance,
                                   flightagencyModel.CreditBalanceInPrefCurrency,
                                   flightagencyModel.DomHotelConfirmBookingLimitRequired,
                                   flightagencyModel.DomHotelHoldBalanceLeft,
                                   flightagencyModel.DomHotelHoldBalanceLeftInPrefCurrency,
                                   flightagencyModel.IntlHotelConfirmBookingLimitRequired,
                                   flightagencyModel.IntlHotelHoldBalanceLeft,
                                   flightagencyModel.IntlHotelHoldBalanceLeftInPrefCurrency,
                                   flightagencyModel.IsNonAirOverrideCreditLimit,
                                   flightagencyModel.IsOverrideCreditLimit,
                                   flightagencyModel.PreferredCurrency,
                                   flightagencyModel.Status
                        };
                        string sqlQuery = "Call SP_FlightGetAgency  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14});";
                        var obj = (await _context.SP_FlightGetAgency.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightagencyModel;
                }
                else
                {
                    flightagencyModel = new FlightGetAgencyBalResponse
                    {

                    };
                    return flightagencyModel;
                }
            }
            catch (Exception ex)
            {
                flightagencyModel = new FlightGetAgencyBalResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightagencyModel;
            }
        }
        public async Task<GetCalenderFareResponse> FlightGetCalender(GetCalenderFareRequest flightGetRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightGets;
            GetCalenderFareResponse flightGetModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightGet " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightGetModel));
                var json = JsonConvert.SerializeObject(flightGetRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightGetModel = JsonConvert.DeserializeObject<GetCalenderFareResponse>(resultFlight);

                    if (flightGetModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                  flightGetModel.Response.Origin,
                                  flightGetModel.Response.Destination,
                                  flightGetModel.Response.SearchResults[0].AirlineCode,
                                  flightGetModel.Response.SearchResults[0].AirlineName,
                                  flightGetModel.Response.SearchResults[0].DepartureDate,
                                  flightGetModel.Response.SearchResults[0].IsLowestFareOfMonth,
                                  flightGetModel.Response.SearchResults[0].Fare,
                                  flightGetModel.Response.SearchResults[0].BaseFare,
                                  flightGetModel.Response.SearchResults[0].Tax,
                                  flightGetModel.Response.SearchResults[0].OtherCharges,
                                  flightGetModel.Response.SearchResults[0].FuelSurcharge,
                        };
                        string sqlQuery = "Call SP_FlightGetCalender  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";
                        var obj = (await _context.SP_FlightGetCalender.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightGetModel;
                }
                else
                {
                    flightGetModel = new GetCalenderFareResponse
                    {

                    };
                    return flightGetModel;
                }
            }
            catch (Exception ex)
            {
                flightGetModel = new GetCalenderFareResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightGetModel;
            }
        }
        public async Task<FlightUpdateResponse> FlightUpdateDay(FlightUpdateRequest flightupdateRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightUpdate;
            FlightUpdateResponse flightupdateModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightUpdateDay " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightupdateModel));
                var json = JsonConvert.SerializeObject(flightupdateRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightupdateModel = JsonConvert.DeserializeObject<FlightUpdateResponse>(resultFlight);
                    if (flightupdateModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                  flightupdateModel.Response.Origin,
                                  flightupdateModel.Response.Destination,
                                  flightupdateModel.Response.SearchResults[0].AirlineCode,
                                  flightupdateModel.Response.SearchResults[0].AirlineName,
                                  flightupdateModel.Response.SearchResults[0].DepartureDate,
                                  flightupdateModel.Response.SearchResults[0].Fare,
                                  flightupdateModel.Response.SearchResults[0].BaseFare,
                                  flightupdateModel.Response.SearchResults[0].Tax,
                                  flightupdateModel.Response.SearchResults[0].OtherCharges,
                                  flightupdateModel.Response.SearchResults[0].FuelSurcharge
                        };
                        string sqlQuery = "Call SP_FlightUpdateCalender  ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
                        var obj = (await _context.SP_FlightUpdateCalender.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightupdateModel;
                }
                else
                {
                    flightupdateModel = new FlightUpdateResponse
                    {

                    };
                    return flightupdateModel;
                }
            }
            catch (Exception ex)
            {
                flightupdateModel = new FlightUpdateResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightupdateModel;
            }
        }
        public async Task<FlightPriceRBDResponse> FlightPriceRBD(FlightPriceRBDRequest flightRBDRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightRBD;
            FlightPriceRBDResponse flightRBDModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightGet " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightRBDModel));
                var json = JsonConvert.SerializeObject(flightRBDRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightRBDModel = JsonConvert.DeserializeObject<FlightPriceRBDResponse>(resultFlight);
                    if (flightRBDModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                  flightRBDModel.Response.Origin,
                                  flightRBDModel.Response.Destination,
                                  flightRBDModel.Response.IsPriceChange,
                                  flightRBDModel.Response.IsPriced,
                                  flightRBDModel.Response.Results[0][0].IsHoldAllowedWithSSR,
                                  flightRBDModel.Response.Results[0][0].ResultIndex,
                                  flightRBDModel.Response.Results[0][0].Source,
                                  flightRBDModel.Response.Results[0][0].IsLCC,
                                  flightRBDModel.Response.Results[0][0].IsRefundable,
                                  flightRBDModel.Response.Results[0][0].IsPanRequiredAtBook,
                                  flightRBDModel.Response.Results[0][0].IsPanRequiredAtTicket,
                                  flightRBDModel.Response.Results[0][0].IsPassportRequiredAtBook,
                                  flightRBDModel.Response.Results[0][0].IsPassportRequiredAtTicket,
                                  flightRBDModel.Response.Results[0][0].GSTAllowed,
                                  flightRBDModel.Response.Results[0][0].IsCouponAppilcable,
                                  flightRBDModel.Response.Results[0][0].IsGSTMandatory,
                                  flightRBDModel.Response.Results[0][0].AirlineRemark,
                                  flightRBDModel.Response.Results[0][0].ResultFareType,
                                  flightRBDModel.Response.Results[0][0].LastTicketDate,
                                  flightRBDModel.Response.Results[0][0].TicketAdvisory,
                                  flightRBDModel.Response.Results[0][0].AirlineCode,
                                  flightRBDModel.Response.Results[0][0].ValidatingAirline,
                                  //22
                                  flightRBDModel.Response.Results[0][0].Fare.Currency,
                                  flightRBDModel.Response.Results[0][0].Fare.BaseFare,
                                  flightRBDModel.Response.Results[0][0].Fare.Tax,
                                  flightRBDModel.Response.Results[0][0].Fare.YQTax,
                                  flightRBDModel.Response.Results[0][0].Fare.AdditionalTxnFeeOfrd,
                                  flightRBDModel.Response.Results[0][0].Fare.AdditionalTxnFeePub,
                                  flightRBDModel.Response.Results[0][0].Fare.PGCharge,
                                  flightRBDModel.Response.Results[0][0].FareBreakdown[0].SupplierReissueCharges,
                                  flightRBDModel.Response.Results[0][0].Fare.OtherCharges,
                                  flightRBDModel.Response.Results[0][0].Fare.Discount,
                                  flightRBDModel.Response.Results[0][0].Fare.PublishedFare,
                                  flightRBDModel.Response.Results[0][0].Fare.CommissionEarned,
                                  flightRBDModel.Response.Results[0][0].Fare.PLBEarned,
                                  flightRBDModel.Response.Results[0][0].Fare.IncentiveEarned,
                                  flightRBDModel.Response.Results[0][0].Fare.OfferedFare,
                                  flightRBDModel.Response.Results[0][0].Fare.TdsOnCommission,
                                  flightRBDModel.Response.Results[0][0].Fare.TdsOnPLB,
                                  flightRBDModel.Response.Results[0][0].Fare.TdsOnIncentive,
                                  flightRBDModel.Response.Results[0][0].Fare.ServiceFee,
                                  flightRBDModel.Response.Results[0][0].Fare.TotalBaggageCharges,
                                  flightRBDModel.Response.Results[0][0].Fare.TotalMealCharges,
                                  flightRBDModel.Response.Results[0][0].Fare.TotalSeatCharges,
                                  flightRBDModel.Response.Results[0][0].Fare.TotalSpecialServiceCharges,
                                 //  flightRBDModel.Response.Results[0][0].Fare.TaxBreakup[0].key,
                                 //  flightRBDModel.Response.Results[0][0].Fare.TaxBreakup[0].value,
                                  //23                                 
                                   flightRBDModel.Response.Results[0][0].FareBreakdown[0].PassengerType,
                                   flightRBDModel.Response.Results[0][0].FareBreakdown[0].PassengerCount,

                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Baggage,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].CabinBaggage,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].CabinClass,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].TripIndicator,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].SegmentIndicator,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Duration,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].GroundTime,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Mile,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].StopOver,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].FlightInfoIndex,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].StopPoint,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].StopPointArrivalTime,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].StopPointDepartureTime,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Craft,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Remark,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].IsETicketEligible,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].FlightStatus,
                                   //19
                                   flightRBDModel.Response.Results[0][0].FareRules[0].Airline,
                                   flightRBDModel.Response.Results[0][0].FareRules[0].FareBasisCode,
                                   flightRBDModel.Response.Results[0][0].FareRules[0].FareRuleDetail,
                                   flightRBDModel.Response.Results[0][0].FareRules[0].FareRestriction,
                                   flightRBDModel.Response.Results[0][0].FareClassification.Color,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Airline.AirlineCode,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Airline.AirlineName,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Airline.FlightNumber,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Airline.FareClass,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Airline.OperatingCarrier,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.AirportName,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.Terminal,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.CityCode,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.CityName,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.CountryCode,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.Airport.CountryName,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Destination.ArrTime,
                                   flightRBDModel.Response.Results[0][0].Segments[0][0].Origin.DepTime,                                                                 
                                   //82
                        };
                        string sqlQuery = "Call SP_FlightPriceRBD   ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73},{74},{75},{76},{77},{78},{79},{80},{81});";
                        var obj = (await _context.SP_FlightPriceRBD.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightRBDModel;
                }
                else
                {
                    flightRBDModel = new FlightPriceRBDResponse
                    {

                    };
                    return flightRBDModel;
                }
            }
            catch (Exception ex)
            {
                flightRBDModel = new FlightPriceRBDResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightRBDModel;
            }
        }
        public async Task<FlightFareRuleResponse> FlightFareRule(FlightFareRuleRequest flightfireruleRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightFareRule;
            FlightFareRuleResponse flightFareModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightFareRule " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightFareModel));
                var json = JsonConvert.SerializeObject(flightfireruleRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightFareModel = JsonConvert.DeserializeObject<FlightFareRuleResponse>(resultFlight);
                    if (flightFareModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                  flightFareModel.Response.FareRules[0].Airline,
                                  flightFareModel.Response.FareRules[0].DepartureTime,
                                  flightFareModel.Response.FareRules[0].Destination,
                                  flightFareModel.Response.FareRules[0].FareBasisCode,
                                  flightFareModel.Response.FareRules[0].FareRestriction,
                                  flightFareModel.Response.FareRules[0].FareRuleDetail,
                                  flightFareModel.Response.FareRules[0].FlightId,
                                  flightFareModel.Response.FareRules[0].Origin,
                                  flightFareModel.Response.FareRules[0].ReturnDate,
                        };
                        string sqlQuery = "Call SP_FlightFareRule  ({0},{1},{2},{3},{4},{5},{6},{7},{8});";
                        var obj = (await _context.SP_FlightFareRule.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightFareModel;
                }
                else
                {
                    flightFareModel = new FlightFareRuleResponse
                    {

                    };
                    return flightFareModel;
                }
            }
            catch (Exception ex)
            {
                flightFareModel = new FlightFareRuleResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightFareModel;
            }
        }
        public async Task<FlightQuoteResponse> FlightFareQuote(FlightFareQuoteRequest flightquoteRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightQuote;
            FlightQuoteResponse flightQuoteModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightFareQuote " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightQuoteModel));
                var json = JsonConvert.SerializeObject(flightquoteRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightQuoteModel = JsonConvert.DeserializeObject<FlightQuoteResponse>(resultFlight);
                    //if (flightQuoteModel.Response.ResponseStatus == 1)
                    //{
                    //    object[] parameters =
                    //    {
                    //              flightQuoteModel.Response.FlightDetailChangeInfo,
                    //              flightQuoteModel.Response.IsPriceChanged,
                    //              flightQuoteModel.Response.Results.IsHoldAllowedWithSSR,
                    //              flightQuoteModel.Response.Results.ResultIndex,
                    //              flightQuoteModel.Response.Results.Source,
                    //              flightQuoteModel.Response.Results.IsLCC,
                    //              flightQuoteModel.Response.Results.IsRefundable,
                    //              flightQuoteModel.Response.Results.IsPanRequiredAtBook,
                    //              flightQuoteModel.Response.Results.IsPanRequiredAtTicket,
                    //              flightQuoteModel.Response.Results.IsPassportRequiredAtBook,
                    //              flightQuoteModel.Response.Results.IsPassportRequiredAtTicket,
                    //              flightQuoteModel.Response.Results.GSTAllowed,
                    //              flightQuoteModel.Response.Results.IsCouponAppilcable,
                    //              flightQuoteModel.Response.Results.IsGSTMandatory,
                    //              flightQuoteModel.Response.Results.AirlineRemark,
                    //              flightQuoteModel.Response.Results.ResultFareType,
                    //              flightQuoteModel.Response.Results.LastTicketDate,
                    //              flightQuoteModel.Response.Results.TicketAdvisory,
                    //              flightQuoteModel.Response.Results.AirlineCode,
                    //              flightQuoteModel.Response.Results.ValidatingAirline,
                    //             //21
                    //              flightQuoteModel.Response.Results.Fare.Currency,
                    //              flightQuoteModel.Response.Results.Fare.BaseFare,
                    //              flightQuoteModel.Response.Results.Fare.Tax,
                    //              flightQuoteModel.Response.Results.Fare.YQTax,
                    //              flightQuoteModel.Response.Results.Fare.AdditionalTxnFeeOfrd,
                    //              flightQuoteModel.Response.Results.Fare.AdditionalTxnFeePub,
                    //              flightQuoteModel.Response.Results.Fare.PGCharge,
                    //              flightQuoteModel.Response.Results.Fare.OtherCharges,
                    //              flightQuoteModel.Response.Results.Fare.Discount,
                    //              flightQuoteModel.Response.Results.Fare.PublishedFare,
                    //              flightQuoteModel.Response.Results.Fare.CommissionEarned,
                    //              flightQuoteModel.Response.Results.Fare.PLBEarned,
                    //              flightQuoteModel.Response.Results.Fare.IncentiveEarned,
                    //              flightQuoteModel.Response.Results.Fare.OfferedFare,
                    //              flightQuoteModel.Response.Results.Fare.TdsOnCommission,
                    //              flightQuoteModel.Response.Results.Fare.TdsOnPLB,
                    //              flightQuoteModel.Response.Results.Fare.TdsOnIncentive,
                    //              flightQuoteModel.Response.Results.Fare.ServiceFee,
                    //              flightQuoteModel.Response.Results.Fare.TotalBaggageCharges,
                    //              flightQuoteModel.Response.Results.Fare.TotalMealCharges,
                    //              flightQuoteModel.Response.Results.Fare.TotalSeatCharges,
                    //              flightQuoteModel.Response.Results.Fare.TotalSpecialServiceCharges,

                    //              flightQuoteModel.Response.Results.Fare.TaxBreakup[0].value,
                    //              flightQuoteModel.Response.Results.Fare.TaxBreakup[0].key,                                   
                    //              //24                               
                    //              flightQuoteModel.Response.Results.FareBreakdown[0].PassengerType,
                    //              flightQuoteModel.Response.Results.FareBreakdown[0].PassengerCount,
                    //              flightQuoteModel.Response.Results.FareBreakdown[0].SupplierReissueCharges,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Baggage,
                    //              flightQuoteModel.Response.Results.Segments[0][0].CabinBaggage,
                    //              flightQuoteModel.Response.Results.Segments[0][0].CabinClass,
                    //              flightQuoteModel.Response.Results.Segments[0][0].TripIndicator,
                    //              flightQuoteModel.Response.Results.Segments[0][0].SegmentIndicator,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Duration,
                    //              flightQuoteModel.Response.Results.Segments[0][0].GroundTime,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Mile,
                    //              flightQuoteModel.Response.Results.Segments[0][0].StopOver,
                    //              flightQuoteModel.Response.Results.Segments[0][0].FlightInfoIndex,
                    //              flightQuoteModel.Response.Results.Segments[0][0].StopPoint,
                    //              flightQuoteModel.Response.Results.Segments[0][0].StopPointArrivalTime,
                    //              flightQuoteModel.Response.Results.Segments[0][0].StopPointDepartureTime,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Craft,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Remark,
                    //              flightQuoteModel.Response.Results.Segments[0][0].IsETicketEligible,
                    //              flightQuoteModel.Response.Results.Segments[0][0].FlightStatus,
                    //               //20
                    //              flightQuoteModel.Response.Results.FareRules[0].Origin,
                    //              flightQuoteModel.Response.Results.FareRules[0].Destination,
                    //              flightQuoteModel.Response.Results.FareRules[0].Airline,
                    //              flightQuoteModel.Response.Results.FareRules[0].FareBasisCode,
                    //              flightQuoteModel.Response.Results.FareRules[0].FareRuleDetail,
                    //              flightQuoteModel.Response.Results.FareRules[0].FareRestriction,                                  
                    //             //flightQuoteModel.Response.Results.Segments[0][0].Airline.AirlineCode,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Airline.AirlineName,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Airline.FlightNumber,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Airline.FareClass,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Airline.OperatingCarrier,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.DepTime,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Destination.ArrTime,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.AirportCode,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.AirportName,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.Terminal,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.CityCode,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.CityName,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.CountryCode,
                    //              flightQuoteModel.Response.Results.Segments[0][0].Origin.Airport.CountryName,                                                        
                    //               //83
                    //    };
                    //    string sqlQuery = "Call SP_FlightFareQuote   ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73},{74},{75},{76},{77},{78},{79},{80},{81},{82});";
                    //    var obj = (await _context.SP_FlightFareQuote.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    //}
                    return flightQuoteModel;
                }
                else
                {
                    flightQuoteModel = new FlightQuoteResponse
                    {

                    };
                    return flightQuoteModel;
                }
            }
            catch (Exception ex)
            {
                flightQuoteModel = new FlightQuoteResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightQuoteModel;
            }
        }
        public async Task<FlightSSRResponse> FlightSSR(FlightSSRequest flighssrRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.Flightssr;
            FlightSSRResponse flightssrModel = new FlightSSRResponse();
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightGet " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightssrModel));
                var json = JsonConvert.SerializeObject(flighssrRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightssrModel = JsonConvert.DeserializeObject<FlightSSRResponse>(resultFlight);
                    //if (flightssrModel.Response.ResponseStatus == 1)
                    //{
                    //    object[] parameters =
                    //    {
                    //           flightssrModel.Response.Baggage[0][0].AirlineCode,
                    //           flightssrModel.Response.Baggage[0][0].FlightNumber,
                    //           flightssrModel.Response.Baggage[0][0].WayType,
                    //           flightssrModel.Response.Baggage[0][0].Description,
                    //           flightssrModel.Response.Baggage[0][0].Code,
                    //           flightssrModel.Response.Baggage[0][0].Weight,
                    //           flightssrModel.Response.Baggage[0][0].Currency,
                    //           flightssrModel.Response.Baggage[0][0].Price,
                    //           flightssrModel.Response.Baggage[0][0].Origin,
                    //           flightssrModel.Response.Baggage[0][0].Destination,

                    //           flightssrModel.Response.MealDynamic[0][0].AirlineDescription,
                    //           flightssrModel.Response.MealDynamic[0][0].Quantity,

                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].CraftType,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].AvailablityType,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].RowNo,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].SeatNo,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].SeatType,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].SeatWayType,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].Compartment,
                    //           flightssrModel.Response.SeatDynamic[0].SegmentSeat[0].RowSeats[0].Seats[0].Deck,

                    //           //flightssrModel.Response.SpecialServices[0].SegmentSpecialService[0].SSRService[0].DepartureTime,
                    //           //flightssrModel.Response.SpecialServices[0].SegmentSpecialService[0].SSRService[0].ServiceType,
                    //          // flightssrModel.Response.SpecialServices[0].SegmentSpecialService[0].SSRService[0].Text
                    //     };
                    //    string sqlQuery = "Call SP_FlightSSR   ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19});";
                    //    var obj = (await _context.SP_FlightSSR.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    //}
                    return flightssrModel;
                }
                else
                {
                    flightssrModel = new FlightSSRResponse
                    {

                    };
                    return flightssrModel;
                }
            }
            catch (Exception ex)
            {
                flightssrModel = new FlightSSRResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightssrModel;
            }
        }
        public async Task<FlightTicketResponse> BookFlightTicket(FlightTicketRequest flightgeticketRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.Flightticket;
            FlightTicketResponse Flightticketmodel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightTickets " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(Flightticketmodel));
                var json = JsonConvert.SerializeObject(flightgeticketRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    Flightticketmodel = JsonConvert.DeserializeObject<FlightTicketResponse>(resultFlight);
                    if (Flightticketmodel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                             {
                                Flightticketmodel.Response.Response.PNR,
                                Flightticketmodel.Response.Response.BookingId,
                                Flightticketmodel.Response.Response.SSRDenied,
                                Flightticketmodel.Response.Response.SSRMessage,
                                Flightticketmodel.Response.Response.Status,
                                Flightticketmodel.Response.Response.IsPriceChanged,
                                Flightticketmodel.Response.Response.IsTimeChanged,
                                Flightticketmodel.Response.Response.TicketStatus,

                                Flightticketmodel.Response.Response.FlightItinerary.CommentDetails,
                                Flightticketmodel.Response.Response.FlightItinerary.IsAutoReissuanceAllowed,
                                Flightticketmodel.Response.Response.FlightItinerary.IssuancePcc,
                                Flightticketmodel.Response.Response.FlightItinerary.JourneyType,
                                Flightticketmodel.Response.Response.FlightItinerary.TripIndicator,
                                Flightticketmodel.Response.Response.FlightItinerary.BookingAllowedForRoamer,
                                Flightticketmodel.Response.Response.FlightItinerary.IsCouponAppilcable,
                                Flightticketmodel.Response.Response.FlightItinerary.IsManual,
                                Flightticketmodel.Response.Response.FlightItinerary.AgentReferenceNo,
                                Flightticketmodel.Response.Response.FlightItinerary.IsDomestic,
                                Flightticketmodel.Response.Response.FlightItinerary.ResultFareType,
                                Flightticketmodel.Response.Response.FlightItinerary.Source,
                                Flightticketmodel.Response.Response.FlightItinerary.LastTicketDate,
                                Flightticketmodel.Response.Response.FlightItinerary.ValidatingAirlineCode,
                                Flightticketmodel.Response.Response.FlightItinerary.AirlineRemark,
                                Flightticketmodel.Response.Response.FlightItinerary.AirlineTollFreeNo,
                                Flightticketmodel.Response.Response.FlightItinerary.IsLCC,
                                Flightticketmodel.Response.Response.FlightItinerary.NonRefundable,
                                Flightticketmodel.Response.Response.FlightItinerary.FareType,
                                Flightticketmodel.Response.Response.FlightItinerary.CreditNoteNo,
                                Flightticketmodel.Response.Response.FlightItinerary.CreditNoteCreatedOn,
                                Flightticketmodel.Response.Response.FlightItinerary.CancellationCharges,
                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].InvoiceAmount,
                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].InvoiceNo,
                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].InvoiceStatus,
                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].InvoiceCreatedOn,

                                Flightticketmodel.Response.Response.FlightItinerary.IsWebCheckInAllowed,
                                    //35
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.Currency,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.BaseFare,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.Tax,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.YQTax,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.AdditionalTxnFeeOfrd,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.AdditionalTxnFeePub,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.PGCharge,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.OtherCharges,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.Discount,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.PublishedFare,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.CommissionEarned,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.PLBEarned,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.IncentiveEarned,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.OfferedFare,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TdsOnCommission,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TdsOnPLB,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TdsOnIncentive,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.ServiceFee,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TotalBaggageCharges,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TotalMealCharges,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TotalSeatCharges,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TotalSpecialServiceCharges,

                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TaxBreakup[0].key,
                                Flightticketmodel.Response.Response.FlightItinerary.Fare.TaxBreakup[0].value,
                                                 //59
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].DocumentDetails,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].PaxId,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Title,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].FirstName,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].LastName,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].PaxType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].DateOfBirth,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Gender,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].IsPANRequired,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].IsPassportRequired,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].PAN,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].PassportNo,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].PassportExpiry,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].AddressLine1,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].City,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].CountryCode,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].CountryName,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Nationality,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].ContactNo,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Email,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].IsLeadPax,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].FFAirlineCode,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].FFNumber,
                             // Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ssr[0],
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].GSTCompanyAddress,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].GSTCompanyContactNumber,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].GSTCompanyEmail,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].GSTCompanyName,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].GSTNumber,
                                                  //87
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Baggage,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].CabinBaggage,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].CabinClass,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].SegmentIndicator,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].AirlinePNR,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Duration,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].GroundTime,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Mile,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].StopOver,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].FlightInfoIndex,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].StopPoint,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].StopPointArrivalTime,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].StopPointDepartureTime,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Craft,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].IsETicketEligible,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].FlightStatus,
                                                      //103
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].Origin,
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].Destination,
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].Airline,
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].FareBasisCode,
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].FareRuleDetail,
                                Flightticketmodel.Response.Response.FlightItinerary.FareRules[0].FareRestriction,

                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].CreditNoteGSTIN,
                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].GSTIN,

                                Flightticketmodel.Response.Response.FlightItinerary.Invoice[0].InvoiceId,                                                                     
                                  //112
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Airline.AirlineName,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].AirlineCode,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].FlightNumber,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].WayType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].Code,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].Description,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].Weight,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Baggage[0].Price,

                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].MealDynamic[0].AirlineDescription,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].MealDynamic[0].Quantity,
                                                   //122
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.TicketId,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.TicketNumber,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.IssueDate,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.ValidatingAirline,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.ServiceFeeDisplayType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.ConjunctionNumber,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].Ticket.TicketType,
                                                            //129
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].FareBasis,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].NVA,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].NVB,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].Meal,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].Seat,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SegmentAdditionalInfo[0].SpecialService,
                                              //135                                     
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].CraftType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].AvailablityType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].RowNo,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].SeatNo,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].SeatType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].SeatWayType,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].Compartment,
                                Flightticketmodel.Response.Response.FlightItinerary.Passenger[0].SeatDynamic[0].Deck,

                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.Airport.AirportCode,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.Airport.AirportName,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.Airport.Terminal,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.Airport.CityCode,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.Airport.CityName,

                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Origin.DepTime,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Destination.ArrTime,

                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Airline.FareClass,
                                Flightticketmodel.Response.Response.FlightItinerary.Segments[0].Airline.OperatingCarrier,
                                      Flightticketmodel.Response.Response.FlightItinerary.Remarks,
                                                                              //152
                        };
                        string sqlQuery = "Call SP_FlightTickets ({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66},{67},{68},{69},{70},{71},{72},{73},{74},{75},{76},{77},{78},{79},{80},{81},{82},{83},{84},{85},{86},{87},{88},{89},{90},{91},{92},{93},{94},{95},{96},{97},{98},{99},{100},{101},{102},{103},{104},{105},{106},{107},{108},{109},{110},{111},{112},{113},{114},{115},{116},{117},{118},{119},{120},{121},{122},{123},{124},{125},{126},{127},{128},{129},{130},{131},{132},{133},{134},{135},{136},{137},{138},{139},{140},{141},{142},{143},{144},{145},{146},{147},{148},{149},{150},{151},{152});";
                        var obj = (await _context.SP_FlightTickets.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return Flightticketmodel;
                }
                else
                {
                    Flightticketmodel = new FlightTicketResponse
                    {

                    };
                    return Flightticketmodel;
                }
            }
            catch (Exception ex)
            {
                Flightticketmodel = new FlightTicketResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Exception GetAgentInfo " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return Flightticketmodel;
            }
        }

        public string ConvertFlightTicketRequestToXML(FlightTicketRequest flighgeticketRequest)
        {
            string xml = string.Empty;
            XmlSerializer serializer = new XmlSerializer(typeof(List<Passenger>));
            using (var sww = new StringWriter())
            {
                using (XmlWriter writer = XmlWriter.Create(sww))
                {
                    serializer.Serialize(writer, flighgeticketRequest.Passengers);
                    xml = sww.ToString();
                }
            }
            return xml;
        }
        public async Task<sp_insertTicketInfo> InsertFlightRequest(FlightTicketRequest flightticketRequest, string xml)
        {
            object[] parameters = {
                flightticketRequest.PreferredCurrency,
                flightticketRequest.ResultIndex,
                flightticketRequest.AgentReferenceNo,
                flightticketRequest.EndUserIp,
                flightticketRequest.TokenId,
                flightticketRequest.TraceId,
                xml
            };
            string sqlQuery = "Call sp_insertTicketInfo({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_insertTicketInfo.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        }

        public async Task<sp_updateticketBooking> UpdateFlightInfo(string PNR, int BookingId, int ResponseStatus, int ErrorCode, string ErrorMessage, long OrderId)
        {
            object[] parameters = {

                   PNR,
                   BookingId,
                   ResponseStatus,
                   ErrorCode,
                   ErrorMessage ,
                   OrderId

            };
            string sqlQuery = "Call sp_updateticketBooking({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_updateticketBooking.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        }


        public async Task<FlightSendChangeResponse> FlightSendChange(FlightSendChangeRequest flighsendchangeRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.Flightsendchange;
            FlightSendChangeResponse flightsendchangeModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightGet " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightsendchangeModel));
                var json = JsonConvert.SerializeObject(flighsendchangeRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightsendchangeModel = JsonConvert.DeserializeObject<FlightSendChangeResponse>(resultFlight);
                    if (flightsendchangeModel.Response.ResponseStatus == 1)
                    {
                        object[] parameters =
                        {
                                 flightsendchangeModel.Response.TicketCRInfo[0].ChangeRequestId,
                                 flightsendchangeModel.Response.TicketCRInfo[0].TicketId,
                                 flightsendchangeModel.Response.TicketCRInfo[0].Status,
                                 flightsendchangeModel.Response.TicketCRInfo[0].Remarks,
                                 flightsendchangeModel.Response.TicketCRInfo[0].ChangeRequestStatus,
                       };
                        string sqlQuery = "Call SP_FlightSendChange   ({0},{1},{2},{3},{4});";
                        var obj = (await _context.SP_FlightSendChange.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
                    }
                    return flightsendchangeModel;
                }
                else
                {
                    flightsendchangeModel = new FlightSendChangeResponse
                    {

                    };
                    return flightsendchangeModel;
                }
            }
            catch (Exception ex)
            {
                flightsendchangeModel = new FlightSendChangeResponse
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightsendchangeModel;
            }
        }
        public async Task<FlightGetChangeStatusRes> FlightChangeReqStatus(FlightGetChangeStatusReq flighchangestatusRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightChangeRequest;
            FlightGetChangeStatusRes flightgetchangestatusModel = null;
            try
            {
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightChangeReqStatus " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightgetchangestatusModel));
                var json = JsonConvert.SerializeObject(flighchangestatusRequest);
                response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
                var resultFlight = response.Content.ReadAsStringAsync().Result;
                if (response.IsSuccessStatusCode)
                {
                    flightgetchangestatusModel = JsonConvert.DeserializeObject<FlightGetChangeStatusRes>(resultFlight);
                    return flightgetchangestatusModel;
                }
                else
                {
                    flightgetchangestatusModel = new FlightGetChangeStatusRes
                    {

                    };
                    return flightgetchangestatusModel;
                }
            }
            catch (Exception ex)
            {
                flightgetchangestatusModel = new FlightGetChangeStatusRes
                {

                };
                CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
                return flightgetchangestatusModel;
            }
        }
      

    

        public async Task<SP_GetFlightToken> GetFlightToken(long? userId)
        {
            object[] parameters = { userId };
            string sqlQuery = "Call SP_GetFlightToken({0});";
            return (await _context.SP_GetFlightToken.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        }

        public async Task<IEnumerable<FlightLoginItem>> signIn(FlightLoginRequest req)
        {
            object[] parameters = { req.username,req.password };
            string sqlQuery = "Call sp_r_flight_login({0},{1});";
            return (await _context.sp_r_flight_login.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<FlightAuthenticationResponse> FlightAuthentication(string controllerName, long? userId, string IpAddress, string json)
        {
            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightAuthentication " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(json));
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightAuthenticationRequest;
            FlightAuthenticationResponse flightAuthenticationResponse = null;
            response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
            var resultAuthentication = response.Content.ReadAsStringAsync().Result;
            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightAuthentication " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(resultAuthentication));
            if (response.IsSuccessStatusCode)
            {
                flightAuthenticationResponse = JsonConvert.DeserializeObject<FlightAuthenticationResponse>(resultAuthentication);
                return flightAuthenticationResponse;
            }
            else
            {
                flightAuthenticationResponse = new FlightAuthenticationResponse
                {
                    Status = 0,
                    TokenId = "",
                    Error = new Error { ErrorCode = 0, ErrorMessage = "" }
                };
                return flightAuthenticationResponse;
            }
        }

       
        public async Task<SP_InsertFlightToken> InsertFlightToken(string TokenId, long? userId)
        {
            object[] parameters = { userId, TokenId, DateTime.Now };
            string sqlQuery = "Call SP_InsertFlightToken({0},{1},{2});";
            return (await _context.SP_InsertFlightToken.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        }

        public async Task<SP_GetFlightBookingDetails> FlightBookingDetails(FlightBookingDetailsRequest detailsRequest, long? userId)
        {
            object[] parameters = { detailsRequest.PageIndex, detailsRequest.PageSize, userId };
            string sqlQuery = "Call sp_GetFlightBookingDetails({0},{1},{2});";
            return (await _context.SP_GetFlightBookingDetails.FromSqlRaw(sqlQuery, parameters).ToListAsync()).FirstOrDefault();
        }

        public async Task<FlightGetBookingDetailsRes> FlightBookingDetailsByPNR(FlightGetBookingDetailsReq flighgetbookingRequest, string controllerName, long? userId, string IpAddress)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightBookingDetails;
            FlightGetBookingDetailsRes FlightbookingDetailmodel = null;
            CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightBookingDetailsByPNR " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(FlightbookingDetailmodel));
            var json = JsonConvert.SerializeObject(flighgetbookingRequest);
            response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
            var resultFlight = response.Content.ReadAsStringAsync().Result;
            if (response.IsSuccessStatusCode)
            {
                FlightbookingDetailmodel = JsonConvert.DeserializeObject<FlightGetBookingDetailsRes>(resultFlight);
                return FlightbookingDetailmodel;
            }
            else
            {
                FlightbookingDetailmodel = new FlightGetBookingDetailsRes
                {
                };
                return FlightbookingDetailmodel;
            }
        }
        public async Task<IEnumerable<SP_FindAirports>> FlightSearchCities(FlightSearchModel flightSearchModel)
        {  
            object[] parameters = { flightSearchModel.search };
            string sqlQuery = "Call SP_FindAirports({0});";
            return await _context.SP_FindAirports.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        }


        #region commentedCode
        //public async Task<FlightSearchResponse> FlightOneWaySearch(FlightSearchRequest flightsearchrequest, string controllerName, long? userId, string IpAddress)
        //{
        //    HttpResponseMessage response = new HttpResponseMessage();

        //    string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightSearchs;
        //    FlightSearchResponse flightsearchModel = null;
        //    try
        //    {
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightsearchModel));
        //        var json = JsonConvert.SerializeObject(flightsearchrequest);
        //        response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
        //        var resultFlight = response.Content.ReadAsStringAsync().Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            flightsearchModel = JsonConvert.DeserializeObject<FlightSearchResponse>(resultFlight);
        //            return flightsearchModel;
        //        }
        //        else
        //        {
        //            flightsearchModel = new FlightSearchResponse
        //            {

        //            };
        //            return flightsearchModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        flightsearchModel = new FlightSearchResponse
        //        {

        //        };
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
        //        return flightsearchModel;
        //    }
        //}
        //public async Task<FlightReturnSearchResponse> FlightReturnSearch(FlightReturnSearchRequest flightreturnrequest, string controllerName, long? userId, string IpAddress)
        //{
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightReturn;
        //    FlightReturnSearchResponse flightreturnModel = null;
        //    try
        //    {
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightreturnModel));
        //        var json = JsonConvert.SerializeObject(flightreturnrequest);
        //        response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
        //        var resultFlight = response.Content.ReadAsStringAsync().Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            flightreturnModel = JsonConvert.DeserializeObject<FlightReturnSearchResponse>(resultFlight);
        //            return flightreturnModel;
        //        }
        //        else
        //        {
        //            flightreturnModel = new FlightReturnSearchResponse
        //            {

        //            };

        //            return flightreturnModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        flightreturnModel = new FlightReturnSearchResponse
        //        {

        //        };
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
        //        return flightreturnModel;
        //    }
        //}

        //public async Task<FlightMulticityResponse> FlightMulticitySearch(FlightMulticityRequest flightmulticityrequest, string controllerName, long? userId, string IpAddress)
        //{
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightMulticity;
        //    FlightMulticityResponse flightmilticityModel = null;
        //    try
        //    {
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightmilticityModel));
        //        var json = JsonConvert.SerializeObject(flightmulticityrequest);
        //        response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
        //        var resultFlight = response.Content.ReadAsStringAsync().Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            flightmilticityModel = JsonConvert.DeserializeObject<FlightMulticityResponse>(resultFlight);
        //            return flightmilticityModel;
        //        }
        //        else
        //        {
        //            flightmilticityModel = new FlightMulticityResponse
        //            {

        //            };
        //            return flightmilticityModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        flightmilticityModel = new FlightMulticityResponse
        //        {

        //        };
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
        //        return flightmilticityModel;
        //    }
        //}
        //public async Task<FlightAdvanceResponse> FlightAdvanceSearch(FlightAdvanceRequest flightadvancerequest, string controllerName, long? userId, string IpAddress)
        //{
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightAdvance;
        //    FlightAdvanceResponse flightadvanceModel = null;
        //    try
        //    {
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightadvanceModel));
        //        var json = JsonConvert.SerializeObject(flightadvancerequest);
        //        response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
        //        var resultFlight = response.Content.ReadAsStringAsync().Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            flightadvanceModel = JsonConvert.DeserializeObject<FlightAdvanceResponse>(resultFlight);
        //            return flightadvanceModel;
        //        }
        //        else
        //        {
        //            flightadvanceModel = new FlightAdvanceResponse
        //            {

        //            };
        //            return flightadvanceModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        flightadvanceModel = new FlightAdvanceResponse
        //        {

        //        };
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
        //        return flightadvanceModel;
        //    }
        //}
        //public async Task<FlightSpecialReturnResponse> FlightSpecialReturn(FlightSpecialReturnRequest flightspecialrequest, string controllerName, long? userId, string IpAddress)
        //{
        //    HttpResponseMessage response = new HttpResponseMessage();
        //    string url = this._configKeys.Value.FlightSearchUrl_BaseUrl + "/" + Api.FlightAPI.FlightSpecial;
        //    FlightSpecialReturnResponse flightspecialModel = null;
        //    try
        //    {
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request FlightSearch " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(flightspecialModel));
        //        var json = JsonConvert.SerializeObject(flightspecialrequest);
        //        response = await CommonFunction.Sightseenfunction(url, json, this._configKeys);
        //        var resultFlight = response.Content.ReadAsStringAsync().Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            flightspecialModel = JsonConvert.DeserializeObject<FlightSpecialReturnResponse>(resultFlight);
        //            return flightspecialModel;
        //        }
        //        else
        //        {
        //            flightspecialModel = new FlightSpecialReturnResponse
        //            {

        //            };
        //            return flightspecialModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        flightspecialModel = new FlightSpecialReturnResponse
        //        {

        //        };
        //        CommonFunction.WriteLog(this._configKeys.Value.LogLocation, controllerName, "Request ` " + " User ID: " + userId + " " + System.DateTime.Now.ToString() + " IP: " + IpAddress + "  <................>\r\n" + JsonConvert.SerializeObject(ex.Message));
        //        return flightspecialModel;
        //    }
        //}
        //public async Task<IEnumerable<SP_GetCountryFlight>> FlightCountry(FlightCountryRequest countryRequest)
        //{
        //    object[] parameters = { countryRequest.IsActive };
        //    string sqlQuery = "Call SP_GetCountryFlight({0});";
        //    return (await _context.SP_GetCountryFlight.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        //}
        //public async Task<IEnumerable<SP_GetCityFlight>> GetFlightCities(FlightCityRequest cityRequest)
        //{
        //    object[] parameters = { cityRequest.countryId };
        //    string sqlQuery = "Call SP_GetCityFlight({0});";
        //    return await _context.SP_GetCityFlight.FromSqlRaw(sqlQuery, parameters).ToListAsync();
        //}
        #endregion

    }
    }




