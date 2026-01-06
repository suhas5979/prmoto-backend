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

namespace PaynowAPI.BusinessService.Services.Pms
{
    public class PmsServices : IPms
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public PmsServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }

        public async Task<IEnumerable<PropertyMember>> getPropertyMembers(GetPropertyMembersRequest req)
        {
            object[] parameters = { req.propertyId };
            string sqlQuery = "Call sp_r_pms_get_property_members({0});";
            return (await _context.sp_r_pms_get_property_members.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SP_AddPropertyMember>> addPropertyMembers(AddPropertyMembersRequest req)
        {
            object[] parameters = { req.propertyid, req.name, req.mobile, req.email, req.flatno, req.address, req.city, req.district, req.state, req.country };
            string sqlQuery = "Call sp_r_pms_add_property_members({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_r_pms_add_property_members.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PropertyTower>> getPropertyTowers(GetPropertyTowersRequest req)
        {
            object[] parameters = { req.propertyId,req.ownerId };
            string sqlQuery = "Call sp_r_pms_get_towers({0},{1});";
            return (await _context.sp_r_pms_get_towers.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddPropertyTower>> addPropertyTower(AddPropertyTowerRequest req)
        {
            object[] parameters = { req.parentid,req.ownerId, req.name, req.address, req.city, req.district, req.state, req.country, req.pincode, req.type, req.billerid,
                req.regno, req.gstno, req.date, req.contactName, req.contactNo, req.contactInfo,req.property_image };
            string sqlQuery = "Call sp_r_pms_add_property_tower({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17});";
            return (await _context.sp_r_pms_add_property_tower.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<DeletePropertyTower>> deletePropertyTower(DeletePropertyTowerRequest req)
        {
            object[] parameters = { req.towerId };
            string sqlQuery = "Call sp_r_pms_delete_property_tower({0});";
            return (await _context.sp_r_pms_delete_property_tower.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<EditPropertyTower>> editPropertyTower(EditPropertyTowerRequest req)
        {
            object[] parameters = { req.towerid, req.parentid, req.name, req.address, req.city, req.district, req.state, req.country, req.pincode, req.type, req.billerid,
                req.regno, req.gstno, req.date, req.contactName, req.contactNo, req.contactInfo };
            string sqlQuery = "Call sp_r_pms_edit_property_tower({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16});";
            return (await _context.sp_r_pms_edit_property_tower.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PropertyCollection>> getAllPropertyCollection(GetAllPropertyCollectionRequest req)
        {
            object[] parameters = { req.propertyId };
            string sqlQuery = "Call sp_r_pms_get_collection({0});";
            return (await _context.sp_r_pms_get_collection.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<MaintenanceByMember>> getAllMaintenanceByMember(GetAllMaintenanceByMemberRequest req)
        {
            object[] parameters = { req.memberId };
            string sqlQuery = "Call sp_r_pms_get_all_maintenance_by_member({0});";
            return (await _context.sp_r_pms_get_all_maintenance_by_member.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PayPropertyDue>> payPropertyDueOnline(PayPropertyDueRequest req)
        {
            // `sp_r_pms_pay_due`(_userid VARCHAR(20),_propertyid VARCHAR(20),_towerid VARCHAR(20),_collectionid VARCHAR(20),_type VARCHAR(20),_amount VARCHAR(20),_tpin VARCHAR(150),_usercomment VARCHAR(150))

            object[] parameters = { req.userid,req.propertyid,req.towerid,req.collectionid,req.type,req.amount,req.tpin,req.usercomment };
            string sqlQuery = "Call sp_r_pms_pay_due({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_r_pms_pay_due.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PayPropertyDueOffline>> payPropertyDueOffline(PayPropertyDueOfflineRequest req)
        {
            // `sp_r_pms_pay_due`(_userid VARCHAR(20),_propertyid VARCHAR(20),_towerid VARCHAR(20),_collectionid VARCHAR(20),_type VARCHAR(20),_amount VARCHAR(20),_tpin VARCHAR(150),_usercomment VARCHAR(150))

            object[] parameters = { req.userid, req.propertyid, req.towerid, req.collectionid, req.type, req.amount, req.tpin, req.usercomment };
            string sqlQuery = "Call sp_r_pms_pay_due_offline({0},{1},{2},{3},{4},{5},{6},{7});";
            return (await _context.sp_r_pms_pay_due_offline.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllPropertyDuePayment>> getAllPropertyDuePayments(GetAllPropertyDuePaymentsRequest req)
        {
            // `sp_r_pms_pay_due`(_userid VARCHAR(20),_propertyid VARCHAR(20),_towerid VARCHAR(20),_collectionid VARCHAR(20),_type VARCHAR(20),_amount VARCHAR(20),_tpin VARCHAR(150),_usercomment VARCHAR(150))

            object[] parameters = { req.propertyId, req.towerid };
            string sqlQuery = "Call sp_r_pms_all_due_payments({0},{1});";
            return (await _context.sp_r_pms_all_due_payments.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PropertyAccountLedger>> getAllPropertyAccountLedger(GetAllPropertyAccountLedgerRequest req)
        {
            // `sp_r_pms_pay_due`(_userid VARCHAR(20),_propertyid VARCHAR(20),_towerid VARCHAR(20),_collectionid VARCHAR(20),_type VARCHAR(20),_amount VARCHAR(20),_tpin VARCHAR(150),_usercomment VARCHAR(150))

            object[] parameters = { req.propertyId, req.towerid,req.fromDate,req.toDate };
            string sqlQuery = "Call sp_r_pms_get_ledger_report({0},{1},{2},{3});";
            return (await _context.sp_r_pms_get_ledger_report.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AddPropertyCollection>> addPropertyCollection(AddPropertyCollectionRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = { req.memberid, req.propertyid,req.towerid,req.amount,req.collection_type, req.typedesc,req.duration_type };
            string sqlQuery = "Call sp_r_pms_add_collection({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_r_pms_add_collection.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GetAllPropertyType>> getAllPropertyTypes(GetAllPropertyTypesRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = {  };
            string sqlQuery = "Call sp_r_pms_get_property_types();";
            return (await _context.sp_r_pms_get_property_types.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<CollectionType>> getAllCollectionTypes(GetAllCollectionTypesRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = { };
            string sqlQuery = "Call sp_r_pms_get_collection_type();";
            return (await _context.sp_r_pms_get_collection_type.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GetPropertyCollectionDataItem>> getPropertyCollectionData(GetPropertyCollectionDataRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = {req.propertyId };
            string sqlQuery = "Call sp_r_pms_get_all_property_data({0});";
            return (await _context.sp_r_pms_get_all_property_data.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PropertyMemberAccessInfoItem>> getPropertyMemberAccess(GetPropertyMemberAccessInfoRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = { req.memberid,req.towerid };
            string sqlQuery = "Call sp_r_pms_get_member_access_info({0},{1});";
            return (await _context.sp_r_pms_get_member_access_info.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<PropertyMemberAccesMenuItem>> getPropertyMemberAccessMenu(GetPropertyMemberAccessInfoRequest req)
        {
            // `sp_r_pms_add_collection`(_memberid VARCHAR(20), _propertyid VARCHAR(20),_towerid VARCHAR(20),_amount VARCHAR(20),_type VARCHAR(20),_typedesc VARCHAR(20))
            object[] parameters = { req.memberid, req.towerid };
            string sqlQuery = "Call sp_r_pms_get_member_access_menu();";
            return (await _context.sp_r_pms_get_member_access_menu.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AllDueByMemberItem>> getAllDueByMember(GetAllDueByMemberRequest req)
        {
            object[] parameters = { req.memberId };
            string sqlQuery = "Call sp_r_pms_get_all_due_by_member({0});";
            return (await _context.sp_r_pms_get_all_due_by_member.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<PropertyMemberTransactionHistoryItem>> getAllPropertyMemberTransactionHistory(GetAllPropertyMemberTransactionHistoryRequest req)
        {
            object[] parameters = { req.memberId,req.propertyId,req.towerId,req.fromDate,req.toDate };
            string sqlQuery = "Call sp_r_pms_get_user_property_transactions_v1({0},{1},{2},{3},{4});";
            return (await _context.sp_r_pms_get_user_property_transactions_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetInOutAmountTowerItem>> getInOutAmountTower(GetInOutAmountTowerRequest req)
        {
            object[] parameters = { req.propertyId, req.towerId, req.towerId, req.fromdate, req.todate };
            string sqlQuery = "Call sp_r_pms_get_inout_amount({0},{1},{2},{3});";
            return (await _context.sp_r_pms_get_inout_amount.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllPropertyExpensesItem>> getAllPropertyExpenses(GetAllPropertyExpensesRequest req)
        {
            object[] parameters = { req.propertyId,req.towerid };
            string sqlQuery = "Call sp_r_pms_get_all_property_expenses({0},{1});";
            return (await _context.sp_r_pms_get_all_property_expenses.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<GetAllPropertyExpenseCategoriesItem>> getAllPropertyExpenseCategories(GetAllPropertyExpenseCategoriesRequest req)
        {
            object[] parameters = { req.propertyId };
            string sqlQuery = "Call sp_r_pms_get_all_property_expense_caterory({0});";
            return (await _context.sp_r_pms_get_all_property_expense_caterory.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AddPropertyExpenseItem>> addPropertyExpenses(AddPropertyExpenseRequest req)
        {
            // _propertyid VARCHAR(50),_towerid VARCHAR(50),_category VARCHAR(50),_amount VARCHAR(50),
            // _description VARCHAR(50),_duedate VARCHAR(50)
            object[] parameters = { req.propertyid, req.towerid, req.category, req.amount, req.description, req.due_date };
            string sqlQuery = "Call sp_r_pms_add_property_expense({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_r_pms_add_property_expense.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<PropertyBillItem>> getPropertyBills(GetPropertyBillsRequest req)
        {
            object[] parameters = { req.id };
            string sqlQuery = "Call sp_r_pms_get_biller({0});";
            return (await _context.sp_r_pms_get_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<Sp_billerResponse>> addPropertyBills(AddPropertyBillerRequest req)
        {
            object[] parameters = { req.id, req.towerid, req.service, req.provider, req.consumerid, req.mobile, req.amount,req.ref_no,req.paramsList };
            string sqlQuery = "Call sp_r_pms_add_biller({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_r_pms_add_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<updateBill>> updatePropertyBill(UpdatePropertyBillRequest req)
        {
            object[] parameters = { req.id, req.towerid, req.service, req.provider, req.consumerid, req.mobile, req.amount, req.ref_no, req.paramsList };
            string sqlQuery = "Call sp_r_pms_update_biller({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_r_pms_update_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }


    }
}





