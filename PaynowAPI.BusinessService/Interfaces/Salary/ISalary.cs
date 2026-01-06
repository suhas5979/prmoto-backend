using PaynowAPI.Objects.Request.PmsReq;
using PaynowAPI.Objects.Request.SalaryReq;
using PaynowAPI.Objects.Response.PmsRes;
using PaynowAPI.Objects.Response.SalaryRes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PaynowAPI.BusinessService.Interfaces.Salary
{
    public interface ISalary
    {
        //  Task<SP_GetFlightToken> GetFlightToken(long? userId);


        Task<IEnumerable<SP_SalaryFirm>> addSalaryFirm(AddSalaryFirmRequest req);
        Task<IEnumerable<SP_AddEmployee>> addEmployee(AddEmployeeRequest req);
        Task<IEnumerable<firmlist>> getSalaryFirm(GetSalaryFirmRequest req);
        Task<IEnumerable<Expenselist>> getExpense(GetExpenseRequest req);
        Task<IEnumerable<emplist>> getEmployee(GetEmployeeReq req);
        Task<IEnumerable<SP_EditEmployee>> editEmployee(EditemployeeReq req);
        Task<IEnumerable<DeleteEmployee>> deleteEmployee(DeleteEmployeeReq req);
        Task<IEnumerable<BillList>> getEmployeeBill(GetEmployeeBill req);
        Task<IEnumerable<Add_Employee_Expense_Res>> addEmployeeExpense(AddEmployeeExpenseReq req);
        Task<IEnumerable<Add_employee_bill>> addEmployeeBill(AddBillerEmployeeReq req);

        Task<IEnumerable<SalaryDetails>> addSalarydetails(AddSalaryEmployeeDetailReq req);
        Task<IEnumerable<SalaryList>> getSalaryDetails(GetSalaryDetailsReq req);
        Task<IEnumerable<Documentupload>> addDocuments(AddDocumentReq req);

        Task<IEnumerable<genSalaryList>> generateEmployeeSalary(GenerateSalaryRequest req);
        Task<IEnumerable<salaryResponse>> getGeneratedSalary(GetGeneratedSalaryRequest req);
        Task<IEnumerable<Add_Employee_Leave>> addEmployeeLeave(AddEmployeeLeaveRequest req);

        Task<IEnumerable<SalaryBillItem>> getSalaryBills(GetSalaryBillsRequest req);
        Task<IEnumerable<firm_biller_response>> addFirmBill(AddFirmBillerRequest req);

        Task<IEnumerable<MarkList>> getAttendanceMark(GetAttendanceMarkRequest req);
        Task<IEnumerable<AttendanceSummary>> getAttendanceSummary(GetAttendanceSummaryRequest req);
        Task<IEnumerable<HolidayList>> getgazzatedholidays(GetGazatedHolidayRequest req);
        Task<IEnumerable<DepartmentList>> getEmployeeDepartment(GetEmployeeDepartmentRequest req);
        Task<IEnumerable<nameList>> getEmployeeNamebyDepartment(GetEmployeeNameByDepartmentRequest req);

        Task<IEnumerable<AttendanceRes>> addAttendanceMark(AddAttendanceMarkRequest req);
        Task<IEnumerable<AttendanceReportResponse>> AddAttendanceReport(AddAttendanceReportRequest req);

        Task<IEnumerable<LeaveSummary>> getEmployeeLeave(GetEmployeeLeavessRequest req);
        Task<IEnumerable<LeaveResponse>> AddEmployeeLeave(AddEmployeeLeavessRequest req);
        Task<IEnumerable<EditEmployeeleave>> editEmployeeLeave(EditEmployeeLeaveReq req);
        Task<IEnumerable<DeleteEmployeeLeave>> deleteLeave(DeleteEmployeeLeaveReq req);

        Task<IEnumerable<UpdateBiller>> updateSalaryBill(UpdateSalaryBillRequest req);


        /* New Code */

        Task<IEnumerable<ManageWallet>> SalaryManageWallet(SalaryManageWalletRequest req);
        Task<IEnumerable<FirmTransaction>> FirmTransactionHistory(FirmTransactionHistoryRequest req);
        Task<IEnumerable<FirmExpenseCategories>> getFirmExpenseCategories(GetAllFirmExpenseCategoriesRequest req);

        Task<IEnumerable<UpdateSalary>> updateSalaryDetails(UpdateSalaryDetailsReq req);
        Task<IEnumerable<LoginSalaryDetails>> LoginSalary(LoginSalaryRequest req);

        Task<IEnumerable<ApproveLeave>> ApproveRejectLeave(ApproveLeaveRequest req);
        Task<IEnumerable<Add_Employee_Leave>> AddLeaveEmployee(AddEmployeeLeaveRequest req);
        Task<IEnumerable<LeaveSummary>> GetEmployeeLeave(GetEmployeeLeavessRequest req);
        Task<IEnumerable<AllLeaveSummary>> GetAllEmployeeLeave(GetAllEmployeeLeaveRequest req);
        Task<IEnumerable<ProfileDetails>> GetEmployeeProfileDetails(GetEmployeeProfileDetailsRequest req);
        Task<IEnumerable<AttendanceData>> insertAttendanceData(AttendanceDataRequest req);
        Task<IEnumerable<GenerateSalaryRecord>> generateSalaryRecord(GenerateSalaryRecordRequest req);
        Task<IEnumerable<FetchSalaryRecord>> FetchSalaryRecord(FetchSalaryRecordRequest req);
        Task<IEnumerable<FetchSalaryRecordEmployee>> FetchSalaryRecordEmployee(FetchSalaryRecordEmployeeRequest req);

        Task<IEnumerable<insertSalaryData>> insertSalaryData(insertSalaryDataRequest req);
        Task<IEnumerable<updatetSalaryData>> updatetSalaryData(updatetSalaryDataRequest req);






    }
}