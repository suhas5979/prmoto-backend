using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PaynowAPI.BusinessService.Interfaces.Salary;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.Objects.Model;
using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalaryReq;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SalaryRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Services.Salary
{
    public class SalaryServices : ISalary
    {
        public PaynowAPIDbContext _context { get; }
        private readonly IOptions<ConfigKeys> _configKeys;
        public SalaryServices(PaynowAPIDbContext context, IOptions<ConfigKeys> configKeys)
        {
            this._context = context;
            this._configKeys = configKeys;
        }


        public async Task<IEnumerable<Expenselist>> getExpense(GetExpenseRequest req)
        {
            object[] parameters = { req.firmId };
            string sqlQuery = "Call sp_r_salary_get_expense({0});";
            return (await _context.sp_r_get_expense.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<firmlist>> getSalaryFirm(GetSalaryFirmRequest req)
        {
            object[] parameters = { req.firmId };
            string sqlQuery = "Call sp_r_salary_get_salaryfirm({0});";
            return (await _context.sp_r_salary_get_salaryfirm.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SP_SalaryFirm>> addSalaryFirm(AddSalaryFirmRequest req)
        {
            object[] parameters = { req.FirstName, req.LastName, req.MobileNumber, req.EmailId, req.Address, req.City, req.State, req.Country, req.FirmType, req.CompanyName, req.NatureOfBusiness };
            string sqlQuery = "Call sp_r_salary_add_salaryfirm({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10});";
            return (await _context.sp_r_salary_add_salaryfirm.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<Add_Employee_Expense_Res>> addEmployeeExpense(AddEmployeeExpenseReq req)
        {
            object[] parameters = { req.e_name, req.e_designation, req.e_category, req.amount, req.e_description, req.e_status, req.bill_image };

            string sqlQuery = "Call sp_r_salary_add_expense({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_r_salary_add_expense.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<BillList>> getEmployeeBill(GetEmployeeBill req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_salary_get_bill_details({0});";
            return (await _context.sp_r_salary_get_bill_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<Add_employee_bill>> addEmployeeBill(AddBillerEmployeeReq req)
        {
            object[] parameters = { req.service_name, req.provider_name, req.consumer_id, req.bill_amount, req.bill_month };
            string sqlQuery = "Call sp_r_salary_add_employee_bill({0},{1},{2},{3},{4});";
            return (await _context.sp_r_salary_add_employee_bill.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        /*
        public async Task<IEnumerable<SP_EditEmployee>> editEmployee(EditemployeeReq req)
        {

            object[] parameters = { req.empid, req.firm_id, req.firstname, req.middlename, req.lastname, req.mobile, req.designation, req.department, req.emp_type, req.address, req.email, req.dob, req.epf_no, req.aadharno, req.panno, req.joiningdate };
            string sqlQuery = "Call sp_r_salary_edit_employee({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15});";
            return (await _context.sp_r_salary_edit_employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */
        /*
        public async Task<IEnumerable<Documentupload>> addDocuments(AddDocumentReq req)
        {
            object[] parameters = { req.id, req.firmid, req.xcertificate, req.xiicertificate, req.degreecertificate, req.aadharcard, req.pancard };
            string sqlQuery = "Call sp_r_salary_upload_docs({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_r_salary_upload_docs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */

        /*
        public async Task<IEnumerable<SalaryDetails>> addSalarydetails(AddSalaryEmployeeDetailReq req)
        {
            object[] parameters = { req.fk_emp_id, req.firmid, req.bankname, req.bankifsc, req.bankaccno, req.basicpay, req.hra, req.travel_allowance, req.medical_allowance, req.totalsalary };
            string sqlQuery = "Call sp_r_add_employee_salary_details({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_r_add_employee_salary_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        */
        public async Task<IEnumerable<emplist>> getEmployee(GetEmployeeReq req)
        {
            object[] parameters = { req.firmId };
            string sqlQuery = "Call sp_r_salary_get_employee({0});";
            return (await _context.sp_r_salary_get_employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SalaryList>> getSalaryDetails(GetSalaryDetailsReq req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_get_employee_salary_details({0});";
            return (await _context.sp_r_get_employee_salary_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<DeleteEmployee>> deleteEmployee(DeleteEmployeeReq req)
        {
            object[] parameters = { req.empId };
            string sqlQuery = "Call sp_r_salary_delete_Employee({0});";
            return (await _context.sp_r_salary_delete_Employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        /*
        public async Task<IEnumerable<SP_AddEmployee>> addEmployee(AddEmployeeRequest req)
        {
            object[] parameters = { req.firm_id, req.firstname, req.middlename, req.lastname, req.mobile, req.designation, req.department, req.emp_type, req.address, req.email, req.dob, req.epf_no, req.aadharno, req.panno, req.joiningdate };


            string sqlQuery = "Call sp_r_salary_employee_details({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14});";
            return (await _context.sp_r_salary_employee_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */

        public async Task<IEnumerable<genSalaryList>> generateEmployeeSalary(GenerateSalaryRequest req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_salary_generate_salary({0});";
            return (await _context.sp_r_salary_generate_salary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        /*
        public async Task<IEnumerable<Add_Employee_Leave>> addEmployeeLeave(AddEmployeeLeaveRequest req)
        {
            object[] parameters = { req.id, req.present_days, req.absent_days, req.sick_leave, req.paid_leave };

            string sqlQuery = "Call sp_r_salary_emp_leave({0},{1},{2},{3},{4});";
            return (await _context.sp_r_salary_emp_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */
        public async Task<IEnumerable<salaryResponse>> getGeneratedSalary(GetGeneratedSalaryRequest req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_salary_get_generated_salary({0});";
            return (await _context.sp_r_salary_get_generated_salary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<nameList>> getEmployeeNamebyDepartment(GetEmployeeNameByDepartmentRequest req)
        {
            object[] parameters = { req.departmentname };
            string sqlQuery = "Call sp_r_salary_get_emp_by_category({0});";
            return (await _context.sp_r_salary_get_emp_by_category.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<HolidayList>> getgazzatedholidays(GetGazatedHolidayRequest req)
        {
            object[] parameters = { };
            string sqlQuery = "Call sp_r_salary_get_gazetted_holidays();";
            return (await _context.sp_r_salary_get_gazetted_holidays.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<DepartmentList>> getEmployeeDepartment(GetEmployeeDepartmentRequest req)
        {
            object[] parameters = { };
            string sqlQuery = "Call sp_r_salary_get_emp_category();";
            return (await _context.sp_r_salary_get_emp_category.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<SalaryBillItem>> getSalaryBills(GetSalaryBillsRequest req)
        {
            object[] parameters = { req.id };
            string sqlQuery = "Call sp_r_salary_get_biller({0});";
            return (await _context.sp_r_salary_get_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<firm_biller_response>> addFirmBill(AddFirmBillerRequest req)
        {
            object[] parameters = { req.firmid, req.service, req.provider, req.consumerid, req.paramsList, req.refno, req.month, req.mobile , req.amount };
            string sqlQuery = "Call sp_r_salary_add_biller({0},{1},{2},{3},{4},{5},{6},{7},{8});";
            return (await _context.sp_r_salary_add_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AttendanceRes>> addAttendanceMark(AddAttendanceMarkRequest req)
        {
            object[] parameters = { req.id, req.attendance_date, req.attendance_status };
            string sqlQuery = "Call sp_r_salary_insert_or_update_attendance({0},{1},{2});";
            return (await _context.sp_r_salary_insert_or_update_attendance.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AttendanceReportResponse>> AddAttendanceReport(AddAttendanceReportRequest req)
        {
            object[] parameters = { req.id, req.month, req.year };
            string sqlQuery = "Call sp_update_monthly_attendance_summary({0},{1},{2});";
            return (await _context.sp_update_monthly_attendance_summary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<MarkList>> getAttendanceMark(GetAttendanceMarkRequest req)
        {
            object[] parameters = { req.id, req.month };
            string sqlQuery = "Call sp_r_salary_get_attendance_mark({0},{1});";
            return (await _context.sp_r_salary_get_attendance_mark.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AttendanceSummary>> getAttendanceSummary(GetAttendanceSummaryRequest req)
        {
            object[] parameters = { req.id, req.month };
            string sqlQuery = "Call sp_r_salary_get_attendance_summary({0},{1});";
            return (await _context.sp_r_salary_get_attendance_summary.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<LeaveResponse>> AddEmployeeLeave(AddEmployeeLeavessRequest req)
        {
            object[] parameters = { req.empid, req.name, req.department, req.fromdate, req.todate, req.reason };
            string sqlQuery = "Call sp_r_salary_add_leave({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_r_salary_add_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /*
        public async Task<IEnumerable<LeaveSummary>> getEmployeeLeave(GetEmployeeLeavessRequest req)
        {
            object[] parameters = { req.id };
            string sqlQuery = "Call sp_r_get_employee_leave({0});";
            return (await _context.sp_r_get_employee_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        */

        public async Task<IEnumerable<EditEmployeeleave>> editEmployeeLeave(EditEmployeeLeaveReq req)
        {
            object[] parameters = { req.id, req.empid, req.name, req.department, req.fromdate, req.todate, req.reason };
            string sqlQuery = "Call sp_r_salary_edit_leave({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_r_salary_edit_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<DeleteEmployeeLeave>> deleteLeave(DeleteEmployeeLeaveReq req)
        {
            object[] parameters = { req.id };
            string sqlQuery = "Call sp_r_salary_delete_leave({0});";
            return (await _context.sp_r_salary_delete_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<UpdateBiller>> updateSalaryBill(UpdateSalaryBillRequest req)
        {
            object[] parameters = { req.b_id, req.firmid, req.service, req.provider, req.consumerid, req.mobile, req.month, req.amount, req.refno, req.paramslist };
            string sqlQuery = "Call sp_r_salary_update_biller({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_r_salary_update_biller.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        /* New Code */

        public async Task<IEnumerable<SP_EditEmployee>> editEmployee(EditemployeeReq req)
        {
            object[] parameters = { req.empid, req.firm_id, req.firstname, req.middlename, req.lastname, req.mobile, req.designation, req.department, req.emp_type, req.address, req.email, req.dob, req.joiningdate, req.bankname, req.bankifsc, req.bankaccno };
            string sqlQuery = "Call sp_r_salary_edit_employee({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15});";
            return (await _context.sp_r_salary_edit_employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<Documentupload>> addDocuments(AddDocumentReq req)
        {
            object[] parameters = { req.empid, req.firmid, req.xcertificate, req.xiicertificate, req.degreecertificate, req.aadharcard, req.pancard, req.aadharnumber, req.pannumber, req.uannumber };
            string sqlQuery = "Call sp_r_salary_upload_docs({0},{1},{2},{3},{4},{5},{6},{7},{8},{9});";
            return (await _context.sp_r_salary_upload_docs.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SalaryDetails>> addSalarydetails(AddSalaryEmployeeDetailReq req)
        {
            object[] parameters = { req.fk_emp_id, req.basicpay, req.hra, req.travel_allowance, req.medical_allowance, req.totalsalary };
            string sqlQuery = "Call sp_r_add_employee_salary_details({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_r_add_employee_salary_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<UpdateSalary>> updateSalaryDetails(UpdateSalaryDetailsReq req)
        {
            object[] parameters = { req.pk_s_id, req.fk_emp_id, req.basicpay, req.hra, req.travel_allowance, req.medical_allowance, req.totalsalary };
            string sqlQuery = "Call sp_r_update_salary_details({0},{1},{2},{3},{4},{5},{6});";
            return (await _context.sp_r_update_salary_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<SP_AddEmployee>> addEmployee(AddEmployeeRequest req)
        {
            object[] parameters = { req.firm_id, req.firstname, req.middlename, req.lastname, req.mobile, req.designation, req.department, req.emp_type, req.address, req.email, req.dob, req.joiningdate, req.bankname, req.bankifsc, req.bankaccno };


            string sqlQuery = "Call sp_r_salary_employee_details({0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14});";
            return (await _context.sp_r_salary_employee_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<ManageWallet>> SalaryManageWallet(SalaryManageWalletRequest req)
        {
            object[] parameters = { req.fk_firm_id, req.wl_balance, req.wl_status };
            string sqlQuery = "Call sp_r_salary_manage_wallet({0},{1},{2});";
            return (await _context.sp_r_salary_manage_wallet.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<FirmTransaction>> FirmTransactionHistory(FirmTransactionHistoryRequest req)
        {
            object[] parameters = { req.fk_emp_id, req.month, req.amount, req.status, req.category };
            string sqlQuery = "Call sp_r_salary_ledger_history({0},{1},{2},{3},{4});";
            return (await _context.sp_r_salary_ledger_history.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FirmExpenseCategories>> getFirmExpenseCategories(GetAllFirmExpenseCategoriesRequest req)
        {
            object[] parameters = { };
            string sqlQuery = "Call sp_r_salary_get_firm_expense_categories();";
            return (await _context.sp_r_salary_get_firm_expense_categories.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<LoginSalaryDetails>> LoginSalary(LoginSalaryRequest req)
        {
            object[] parameters = { req.username, req.password };
            string sqlQuery = "Call sp_r_salary_validate_user({0},{1});";
            return (await _context.sp_r_salary_validate_user.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        // ==============================

        public async Task<IEnumerable<ApproveLeave>> ApproveRejectLeave(ApproveLeaveRequest req)
        {
            object[] parameters = { req.leaveid, req.status };
            string sqlQuery = "Call sp_r_salary_update_leave({0},{1});";
            return (await _context.sp_r_salary_update_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<Add_Employee_Leave>> AddLeaveEmployee(AddEmployeeLeaveRequest req)
        {
            object[] parameters = { req.empid, req.category, req.discription, req.fromdate, req.todate, req.status };
            string sqlQuery = "Call sp_r_salary_add_leave_request({0},{1},{2},{3},{4},{5}});";
            return (await _context.sp_r_salary_add_leave_request.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<LeaveSummary>> GetEmployeeLeave(GetEmployeeLeavessRequest req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_get_employee_leave({0});";
            return (await _context.sp_r_get_employee_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<AllLeaveSummary>> GetAllEmployeeLeave(GetAllEmployeeLeaveRequest req)
        {
            object[] parameters = { req.firmid };
            string sqlQuery = "Call sp_r_get_all_employee_leave({0});";
            return (await _context.sp_r_get_all_employee_leave.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<ProfileDetails>> GetEmployeeProfileDetails(GetEmployeeProfileDetailsRequest req)
        {
            object[] parameters = { req.empid };
            string sqlQuery = "Call sp_r_get_perticular_employee_details({0});";
            return (await _context.sp_r_get_perticular_employee_details.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<AttendanceData>> insertAttendanceData(AttendanceDataRequest req)
        {
            object[] parameters = { req.empid, req.total_present, req.total_absent, req.month, req.employee_code };
            string sqlQuery = "Call sp_insert_attendance_record({0},{1},{2},{3},{4});";
            return (await _context.sp_insert_attendance_record.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<GenerateSalaryRecord>> generateSalaryRecord(GenerateSalaryRecordRequest req)
        {
            object[] parameters = { req.empid, req.month, req.year, req.category };
            string sqlQuery = "Call sp_insert_salary_record_v1({0},{1},{2},{3});";
            return (await _context.sp_insert_salary_record_v1.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchSalaryRecord>> FetchSalaryRecord(FetchSalaryRecordRequest req)
        {
            object[] parameters = { };
            string sqlQuery = "Call sp_fetch_salary_record();";
            return (await _context.sp_fetch_salary_record.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<FetchSalaryRecordEmployee>> FetchSalaryRecordEmployee(FetchSalaryRecordEmployeeRequest req)
        {
            object[] parameters = { req.empid, req.month };
            string sqlQuery = "Call sp_get_employee_salary_info({0},{1});";
            return (await _context.sp_get_employee_salary_info.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        public async Task<IEnumerable<insertSalaryData>> insertSalaryData(insertSalaryDataRequest req)
        {
            object[] parameters = { req.empid, req.salaryamount, req.category, req.pf, req.month };
            string sqlQuery = "Call sp_insert_salary_by_employee({0},{1},{2},{3},{4});";
            return (await _context.sp_insert_salary_by_employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }
        public async Task<IEnumerable<updatetSalaryData>> updatetSalaryData(updatetSalaryDataRequest req)
        {
            object[] parameters = { req.record_id, req.empid, req.salaryamount, req.category, req.pf, req.month };
            string sqlQuery = "Call sp_update_salary_by_employee({0},{1},{2},{3},{4},{5});";
            return (await _context.sp_update_salary_by_employee.FromSqlRaw(sqlQuery, parameters).ToListAsync());
        }

        Task<IEnumerable<Add_Employee_Leave>> ISalary.addEmployeeLeave(AddEmployeeLeaveRequest req)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<LeaveSummary>> ISalary.getEmployeeLeave(GetEmployeeLeavessRequest req)
        {
            throw new NotImplementedException();
        }
    }
}