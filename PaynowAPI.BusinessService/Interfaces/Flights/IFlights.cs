using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Flights
{
    public interface IFlights
    {
        Task<SP_GetFlightToken> GetFlightToken(long? userId);

        Task<sp_insertTicketInfo> InsertFlightRequest(FlightTicketRequest flightticketRequest, string xml);

        Task<FlightAuthenticationResponse> FlightAuthentication(string controllerName, long? userId, string IpAddress, string json);

        Task<SP_InsertFlightToken> InsertFlightToken(string TokenId, long? userId);

        Task<sp_updateticketBooking> UpdateFlightInfo(string PNR, int BookingId, int ResponseStatus, int ErrorCode, string ErrorMessage, long OrderId);
        Task<FlightSearchResponse> FlightSearch(FlightSearchRequest flightsearchrequest, string controllerName, long? userId, string IpAddress);
        Task<FlightGetAgencyBalResponse> FlightGetAgency(FlightGetAgencyBalRequest flightAgencyrequest, string controllerName, long? userId, string IpAddress);
        Task<GetCalenderFareResponse> FlightGetCalender(GetCalenderFareRequest flightGetRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightUpdateResponse> FlightUpdateDay(FlightUpdateRequest flightupdateRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightPriceRBDResponse> FlightPriceRBD(FlightPriceRBDRequest flightRBDRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightFareRuleResponse> FlightFareRule(FlightFareRuleRequest flightfireruleRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightQuoteResponse> FlightFareQuote(FlightFareQuoteRequest flightquoteRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightSSRResponse> FlightSSR(FlightSSRequest flighssrRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightTicketResponse> BookFlightTicket(FlightTicketRequest flightgeticketRequest, string controllerName, long? userId, string IpAddress);
        string ConvertFlightTicketRequestToXML(FlightTicketRequest flighgeticketRequest);
        Task<FlightGetBookingDetailsRes> FlightBookingDetailsByPNR(FlightGetBookingDetailsReq flighgetbookingRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightSendChangeResponse> FlightSendChange(FlightSendChangeRequest flighsendchangeRequest, string controllerName, long? userId, string IpAddress);
        Task<FlightGetChangeStatusRes> FlightChangeReqStatus(FlightGetChangeStatusReq flighchangestatusRequest, string controllerName, long? userId, string IpAddress);       

        Task<SP_GetFlightBookingDetails> FlightBookingDetails(FlightBookingDetailsRequest detailsRequest, long? userId);
        Task<IEnumerable<SP_FindAirports>> FlightSearchCities(FlightSearchModel flightSearchModel);
        Task<IEnumerable<FlightLoginItem>> signIn(FlightLoginRequest req);

        #region CommentedCode
        //Task<FlightSearchResponse> FlightOneWaySearch(FlightSearchRequest flightsearchrequest, string controllerName, long? userId, string IpAddress);
        //Task<FlightReturnSearchResponse> FlightReturnSearch(FlightReturnSearchRequest flightreturnrequest, string controllerName, long? userId, string IpAddress);
        //Task<FlightMulticityResponse> FlightMulticitySearch(FlightMulticityRequest flightmulticityrequest, string controllerName, long? userId, string IpAddress);
        //Task<FlightAdvanceResponse> FlightAdvanceSearch(FlightAdvanceRequest flightadvancerequest, string controllerName, long? userId, string IpAddress);
        //Task<FlightSpecialReturnResponse> FlightSpecialReturn(FlightSpecialReturnRequest flightspecialrequest, string controllerName, long? userId, string IpAddress);
        //Task<IEnumerable<SP_GetCountryFlight>> FlightCountry(FlightCountryRequest countryRequest);

        //Task<IEnumerable<SP_GetCityFlight>> GetFlightCities(FlightCityRequest cityRequest);
        #endregion

    }
}
    

