using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.BusinessService.Common
{
    internal struct Api
    {
        internal struct Agent
        {
            internal const string FetchAgent = @"api/1.0/enc/agent/fetch";
            internal const string CreateAgent = @"api/1.0/enc/agent/create";
            internal const string UpdateAgent = @"api/1.0/enc/agent/update";
        }
        internal struct Customer
        {
            internal const string FetchCustomer = @"api/1.0/enc/customer/fetch";
            internal const string CreateCustomer = @"api/1.0/enc/customer/create";
            internal const string UpdateCustomerKYC = @"api/1.0/enc/customer/updateKyc";
            internal const string AddCustomerProduct = @"api/1.0/enc/customer/addCustomerProduct";
        }
        internal struct Beneficiary
        {
            internal const string GenerateBenAddOTP = @"api/1.0/enc/otp/generateBeneAddOtp";
            internal const string CreateBeneficiary = @"api/1.0/enc/beneficiary/create";
            internal const string FetchBeneficiary = @"api/1.0/enc/beneficiary/fetch";
            internal const string BeneficiaryActivation = @"api/1.0/enc/beneficiary/activateDeActivate";
            internal const string BeneficiaryDeactivationAPI = @"api/1.0/enc/beneficiary/activateDeActivate";
        }
        internal struct Transaction
        {
            internal const string FundTransfer = @"api/1.0/enc/transaction/fundtransfer/dmt";
            internal const string TransactionHistory = @"api/1.0/enc/transaction/txnhistory";
            internal const string FetchTransactionStatus = @"api/1.0/enc/transaction/fetchtxnstatus";
            internal const string RefundTransaction = @"api/1.0/enc/transaction/refundtransfer";
            internal const string GenerateRefundOTP = @"api/1.0/enc/otp/generateRefundOtp";
        }
        internal struct BBPS
        {
            internal const string GetAllMDM = @"biller/downloadMDM/all/mdm";
            internal const string GetBillerByDate = @"biller/downloadMDM/date/";

            internal const string BillFetch = @"npciservice/fetch";
            internal const string BillPay = @"npciservice/pay";

            internal const string RegisterComplain = @"complain/register";
        }
        internal struct FlightAPI
        {

            internal const string FlightSearchs = @"BookingEngineService_Air/AirService.svc/rest/Search";

            internal const string FlightReturn = @"BookingEngineService_Air/AirService.svc/rest/Search";

            internal const string FlightMulticity = @"BookingEngineService_Air/AirService.svc/rest/Search";

            internal const string FlightAdvance = @"BookingEngineService_Air/AirService.svc/rest/Search";

            internal const string FlightSpecial = @"BookingEngineService_Air/AirService.svc/rest/Search";

            internal const string FlightAgency = @"SharedServices/SharedData.svc/rest/GetAgencyBalance";

            internal const string FlightGets = @"BookingEngineService_Air/AirService.svc/rest/GetCalendarFare";

            internal const string FlightUpdate = @"BookingEngineService_Air/AirService.svc/rest/UpdateCalendarFareOfDay";

            internal const string FlightRBD = @"BookingEngineService_Air/AirService.svc/rest/PriceRBD";

            internal const string FlightFareRule = @"BookingEngineService_Air/AirService.svc/rest/FareRule";

            internal const string FlightQuote = @"BookingEngineService_Air/AirService.svc/rest/FareQuote";

            internal const string Flightssr = @"BookingEngineService_Air/AirService.svc/rest/SSR";

            internal const string Flightticket = @"BookingEngineService_Air/AirService.svc/rest/Ticket";

            internal const string FlightBookingDetails = @"BookingEngineService_Air/AirService.svc/rest/GetBookingDetails";

            internal const string Flightsendchange = @"BookingEngineService_Air/AirService.svc/rest/SendChangeRequest";

            internal const string FlightChangeRequest = @"BookingEngineService_Air/AirService.svc/rest/GetChangeRequestStatus";

            internal const string FlightAuthenticationRequest = @"SharedServices/SharedData.svc/rest/Authenticate";

        }
        internal struct HotelAPI
        {
            internal const string ClientLogin = @"SharedServices/SharedData.svc/rest/Authenticate";
            internal const string Logout = @"SharedServices/SharedData.svc/rest/Logout";
            internal const string TopDestination = @"SharedServices/SharedData.svc/rest/TopDestinationList";
            internal const string Country = @"SharedServices/SharedData.svc/rest/CountryList";
            internal const string SearchCity = @"SharedServices/StaticData.svc/rest/GetDestinationSearchStaticData";
            internal const string SearchHotel = @"SharedServices/StaticData.svc/rest/GetDestinationSearchStaticData";
            internal const string GetHotelResult = @"BookingEngineService_Hotel/hotelservice.svc/rest/GetHotelResult/";
            internal const string HotelInfo = @"BookingEngineService_Hotel/hotelservice.svc/rest/GetHotelInfo";
            internal const string HotelRoom = @"BookingEngineService_Hotel/hotelservice.svc/rest/GetHotelRoom";
            internal const string BlockRoom = @"BookingEngineService_Hotel/hotelservice.svc/rest/BlockRoom";
            internal const string BookHotel = @"BookingEngineService_Hotel/hotelservice.svc/rest/Book";
            internal const string GetBookingDetail = @"BookingEngineService_Hotel/HotelService.svc/rest/GetBookingDetail";
            internal const string SendChange = @"BookingEngineService_Hotel/hotelservice.svc/rest/SendChangeRequest";
            internal const string GetChangeStatus = @"BookingEngineService_Hotel/hotelservice.svc/rest/GetChangeRequestStatus/";
        }
        internal struct HotelAAPI
        {
            internal const string TransferStaticData = @"staticdata.svc/rest/GetTransferStaticData";
        }
        internal struct SightAPI
        {
            internal const string CreateSight = @"BookingEngineService_SightSeeing/SightseeingService.svc/rest/Search";

            internal const string SightGet = @"BookingEngineService_SightSeeing/SightseeingService.svc/rest/GetAvailability";

            internal const string SightBlock = @"BookingEngineService_SightSeeing/SightseeingService.svc/rest/Block";

            internal const string SightBook = @"BookingEngineService_SightSeeingBook/SightseeingService.svc/rest/Book";

            internal const string SightBokingDetails = @"BookingEngineService_SightSeeingBook/SightseeingService.svc/rest/GetBookingDetail";

            internal const string SightSendChange = @"BookingEngineService_SightSeeingBook/SightseeingService.svc/rest/SendChangeRequest";
        }
    }
}
