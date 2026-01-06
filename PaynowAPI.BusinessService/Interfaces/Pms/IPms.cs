using PaynowAPI.Objects.DbModel.SP_Flights;
using PaynowAPI.Objects.Entities.Flight;
using PaynowAPI.Objects.Request;
using PaynowAPI.Objects.Request.FlightsReq;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Response;
using PaynowAPI.Objects.Response.FlightsRes;
using PaynowAPI.Objects.Response.PmsRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace PaynowAPI.BusinessService.Interfaces.Pms
{
    public interface IPms
    {
        //  Task<SP_GetFlightToken> GetFlightToken(long? userId);
        Task<IEnumerable<PropertyMember>> getPropertyMembers(GetPropertyMembersRequest req);

        Task<IEnumerable<SP_AddPropertyMember>> addPropertyMembers(AddPropertyMembersRequest req);
        Task<IEnumerable<PropertyTower>> getPropertyTowers(GetPropertyTowersRequest req);

        Task<IEnumerable<AddPropertyTower>> addPropertyTower(AddPropertyTowerRequest req);

        Task<IEnumerable<DeletePropertyTower>> deletePropertyTower(DeletePropertyTowerRequest req);

        Task<IEnumerable<EditPropertyTower>> editPropertyTower(EditPropertyTowerRequest req);

        Task<IEnumerable<PropertyCollection>> getAllPropertyCollection(GetAllPropertyCollectionRequest req);
        Task<IEnumerable<MaintenanceByMember>> getAllMaintenanceByMember(GetAllMaintenanceByMemberRequest req);

        Task<IEnumerable<PayPropertyDue>> payPropertyDueOnline(PayPropertyDueRequest req);

        Task<IEnumerable<PayPropertyDueOffline>> payPropertyDueOffline(PayPropertyDueOfflineRequest req);

        Task<IEnumerable<GetAllPropertyDuePayment>> getAllPropertyDuePayments(GetAllPropertyDuePaymentsRequest req);
        Task<IEnumerable<PropertyAccountLedger>> getAllPropertyAccountLedger(GetAllPropertyAccountLedgerRequest req);
        Task<IEnumerable<AddPropertyCollection>> addPropertyCollection(AddPropertyCollectionRequest req);
        Task<IEnumerable<GetAllPropertyType>> getAllPropertyTypes(GetAllPropertyTypesRequest req);

        Task<IEnumerable<CollectionType>> getAllCollectionTypes(GetAllCollectionTypesRequest req);
        Task<IEnumerable<GetPropertyCollectionDataItem>> getPropertyCollectionData(GetPropertyCollectionDataRequest req);
        Task<IEnumerable<PropertyMemberAccessInfoItem>> getPropertyMemberAccess(GetPropertyMemberAccessInfoRequest req);
        Task<IEnumerable<PropertyMemberAccesMenuItem>> getPropertyMemberAccessMenu(GetPropertyMemberAccessInfoRequest req);

        Task<IEnumerable<AllDueByMemberItem>> getAllDueByMember(GetAllDueByMemberRequest req);
        Task<IEnumerable<PropertyMemberTransactionHistoryItem>> getAllPropertyMemberTransactionHistory(GetAllPropertyMemberTransactionHistoryRequest req);
        Task<IEnumerable<GetInOutAmountTowerItem>> getInOutAmountTower(GetInOutAmountTowerRequest req);
        Task<IEnumerable<GetAllPropertyExpensesItem>> getAllPropertyExpenses(GetAllPropertyExpensesRequest req);
        Task<IEnumerable<GetAllPropertyExpenseCategoriesItem>> getAllPropertyExpenseCategories(GetAllPropertyExpenseCategoriesRequest req);
        Task<IEnumerable<AddPropertyExpenseItem>> addPropertyExpenses(AddPropertyExpenseRequest req);

        Task<IEnumerable<PropertyBillItem>> getPropertyBills(GetPropertyBillsRequest req);
        Task<IEnumerable<Sp_billerResponse>> addPropertyBills(AddPropertyBillerRequest req);

        Task<IEnumerable<updateBill>> updatePropertyBill(UpdatePropertyBillRequest req);



    }
}


