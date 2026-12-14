/**
 * Script to update MESOP_Logic.xlsx with BE Logic and Store Procedure Names
 * Based on analysis of ESOP and ESOPLDAP Controller code and MSSQL_Schema_script.sql
 */
const XLSX = require('xlsx');
const path = require('path');
const fs = require('fs');

const inputFile = path.join(__dirname, 'Docs', 'MESOP_Logic_2.xlsx');
const outputDir = path.join(__dirname, 'Docs');
const outputFile = path.join(outputDir, 'MESOP_Logic_2_updated.xlsx');

if (!fs.existsSync(outputDir)) {
  fs.mkdirSync(outputDir, { recursive: true });
}

// ============================================================
// API -> BE Logic and Stored Procedures mapping
// Key = "API_URL" (exact or partial match), Value = { beLogic, sps }
// ============================================================
const apiMapping = {

  // Row 1 - /api/Home/GetMaintenanceStatus
  '/api/Home/GetMaintenanceStatus': {
    beLogic: 'Executes stored procedure usp_GetMaintenanceStatus to check if the system is currently in maintenance mode. Returns the maintenance flag along with start and end dates. If maintenance is active the UI is blocked for all users.',
    sps: 'usp_GetMaintenanceStatus'
  },

  // Row 2 - /api/Home/GetFYEndStatus
  '/api/Home/GetFYEndStatus': {
    beLogic: 'Executes stored procedure usp_GetFYEndWindowClosureStatus to check whether the financial year-end window closure is active. Returns a response object indicating status and relevant dates for the FY-end window closure.',
    sps: 'usp_GetFYEndWindowClosureStatus'
  },

  // Row 3 - /api/Login/GetCaptcha, /api/Login/LoginWithPin
  '/api/Login/GetCaptcha': {
    beLogic: 'ESOPLDAP LoginController: Validates phone number, generates a random 6-digit captcha, stores it via USP_Insert_Captcha, and returns it for display. Used as a pre-step before OTP-based login to prevent bot access.',
    sps: 'USP_Get_ExpectedCaptcha, USP_Insert_Captcha'
  },
  '/api/Login/LoginWithPin': {
    beLogic: 'ESOPLDAP LoginController: For mobile users, validates PIN against the stored device-level PIN using USP_VerifyPin. On success, fetches user details and roles via sp_getUserDetails and sp_getUserRoles, logs device information, and returns a JWT-based session token with employee profile and role data.',
    sps: 'USP_VerifyPin, sp_getUserDetails, sp_getUserRoles'
  },

  // Row 9 - /api/Login/VerifyPhoneNo
  '/api/Login/VerifyPhoneNo': {
    beLogic: 'ESOPLDAP LoginController: Accepts a phone number, executes USP_Get_VerifyPhoneNo to check whether the phone number is registered in the system, and returns a status indicating if the phone number is valid and associated with an active employee record.',
    sps: 'USP_Get_VerifyPhoneNo'
  },

  // Row 14 - /api/Trade/GetWindowClosureSchedule, /api/Secreterial/getwindowClosure
  '/api/Trade/GetWindowClosureSchedule': {
    beLogic: 'TradeController: Calls usp_GetWindowClosureSchedule to retrieve the trading window closure schedule. Returns a list of upcoming and past window closure periods for the current employee.',
    sps: 'usp_GetWindowClosureSchedule'
  },
  '/api/Secreterial/getwindowClosure': {
    beLogic: 'SecreterialController: Calls proc_secreterial_getWindowClosureStatus passing the employee token number. Returns the current window closure status (open/closed) and applicable batch details for the employee.',
    sps: 'proc_secreterial_getWindowClosureStatus'
  },

  // Row 16 - /api/AlertsNotification/GetCustomizeNotification, CustomizeNotification
  '/api/AlertsNotification/GetCustomizeNotification': {
    beLogic: 'AlertsNotificationController: Calls GetNotificationByToken passing the employee token to fetch the current notification customization settings (FMV, Exercisable, VestingPeriod, Expiry60Days flags) for the employee.',
    sps: 'GetNotificationByToken'
  },
  '/api/AlertsNotification/CustomizeNotification': {
    beLogic: 'AlertsNotificationController: Accepts notification preference flags (FMV, Exercisable, VestingPeriod, Expiry60Days) from the employee and calls SubmitCustomiseNotification to save or update the employee\'s notification customization settings.',
    sps: 'SubmitCustomiseNotification'
  },

  // Row 17 - /api/Dashboard/GetDashboardGrantedOptionsList
  '/api/Dashboard/GetDashboardGrantedOptionsList': {
    beLogic: 'DashboardController: Accepts employee token and type="Granted". Calls usp_GetDashboardOptionsList to return a summary of all options granted to the employee across active schemes, including grant details and current status.',
    sps: 'usp_GetDashboardOptionsList'
  },

  // Row 18 - /api/Dashboard/GetDashboardExercisableOptionsList
  '/api/Dashboard/GetDashboardExercisableOptionsList': {
    beLogic: 'DashboardController: Accepts employee token and type="Exercisable". Calls usp_GetDashboardOptionsList to return options that are vested and currently available for exercise by the employee.',
    sps: 'usp_GetDashboardOptionsList'
  },

  // Row 19 - /api/Dashboard/GetDashboardExercisedOptionsList
  '/api/Dashboard/GetDashboardExercisedOptionsList': {
    beLogic: 'DashboardController: Accepts employee token and type="Exercised". Calls usp_GetDashboardOptionsList to return options already exercised by the employee, including exercise date and amount.',
    sps: 'usp_GetDashboardOptionsList'
  },

  // Row 20 - /api/Dashboard/GetDashboardUnvestedOptionsList
  '/api/Dashboard/GetDashboardUnvestedOptionsList': {
    beLogic: 'DashboardController: Accepts employee token and type="Unvested". Calls usp_GetDashboardOptionsList to return a summary of unvested options along with their vesting schedules.',
    sps: 'usp_GetDashboardOptionsList'
  },

  // Row 21 - /api/Dashboard/GetDashboardLapsedOptionsList, /api/Dashboard/OptionsAboutToLapse
  '/api/Dashboard/GetDashboardLapsedOptionsList': {
    beLogic: 'DashboardController: Accepts employee token and type="Lapsed". Calls usp_GetDashboardOptionsList to return lapsed and cancelled options for the employee.',
    sps: 'usp_GetDashboardOptionsList'
  },
  '/api/Dashboard/OptionsAboutToLapse': {
    beLogic: 'DashboardController: Accepts employee token. Calls usp_GetLapsingIn30Days to return options that will lapse within the next 30 days, allowing the employee to take timely action.',
    sps: 'usp_GetLapsingIn30Days'
  },

  // Row 23 - /api/Profile/GetProfile, /api/Employee/GetEmployeeDetails, /api/Employee/UpdatePersonalDetails
  '/api/Profile/GetProfile': {
    beLogic: 'ProfileController: Accepts employee token. Retrieves comprehensive employee profile data including personal details, contact information, employment details, role mappings, demat account status, and beneficiary information from multiple entity framework tables.',
    sps: 'None (uses EF LINQ queries on EmployeeMaster, DematAccountDetails, DematAccountMapping, RoleMapping, RoleMaster tables)'
  },
  '/api/Employee/GetEmployeeDetails': {
    beLogic: 'EmployeeController: Accepts employee token. Calls sp_getEmployeeDetails and sp_getModeOfSeperation to fetch full employee profile including personal details, employment info, separation mode, demat account approval status, and nomination grant list via sp_GetApprDematAccStatus and usp_GetNominationGrants.',
    sps: 'sp_getEmployeeDetails, sp_getModeOfSeperation, sp_GetApprDematAccStatus, usp_GetNominationGrants'
  },
  '/api/Employee/UpdatePersonalDetails': {
    beLogic: 'EmployeeController: Accepts updated personal details (phone, email, residential status, communication address). Validates the request header for authorized user token, then updates the EmployeeMaster record using EF and also updates the role and designation-related flags via usp_UpdateRole. Sends Form A email if triggered.',
    sps: 'usp_UpdateRole, USP_FormATransferMail, USP_FormAUpdateMailURL, usp_GetMailerContent'
  },

  // Row 24 - /api/Employee/GeAlltDematAccountByToken
  '/api/Employee/GeAlltDematAccountByToken': {
    beLogic: 'EmployeeController: Accepts employee token and a status filter (active/inactive/all). Queries DematAccountDetails joined with DematAccountMappings to return all demat accounts for the employee, filtered by activation status. Marks EndDate as null for currently active accounts.',
    sps: 'None (uses EF LINQ joins on DematAccountDetails, DematAccountMappings)'
  },

  // Row 25 - /api/Employee/UpdateDematDetails
  '/api/Employee/UpdateDematDetails': {
    beLogic: 'EmployeeController: Accepts updated demat account details (DP ID, Client ID, Account No, Depository, account type). Validates authorization header, inserts or updates the DematAccountDetails and DematAccountMapping records using Entity Framework. Also triggers notification via sp_Notification. If a beneficiary demat update is needed, updates BeneficiaryDetail records as well.',
    sps: 'None (direct EF updates on DematAccountDetails, DematAccountMapping); sp_Notification may be called if notification flag is set'
  },

  // Row 26 - /api/Employee/GetBeneficiaryDetails, /api/Employee/GetBeneficiaryLog
  '/api/Employee/GetBeneficiaryDetails': {
    beLogic: 'EmployeeController: Accepts employee token. Calls uspGetDPPANName to retrieve the beneficiary DP and PAN details linked to the employee.',
    sps: 'uspGetDPPANName'
  },
  '/api/Employee/GetBeneficiaryLog': {
    beLogic: 'EmployeeController: Accepts employee token. Calls uspGetBeneficiaryLog to return the history of beneficiary detail changes submitted by the employee.',
    sps: 'uspGetBeneficiaryLog'
  },

  // Row 27 - /api/Employee/UpdateBeneficiaryDet
  '/api/Employee/UpdateBeneficiaryDet': {
    beLogic: 'EmployeeController: Accepts updated beneficiary details (DP ID, client ID, PAN). Updates the beneficiary record linked to the employee token directly using Entity Framework on the relevant beneficiary table.',
    sps: 'None (direct EF update on employee beneficiary entity)'
  },

  // Row 28 - /api/Employee/GetNominationGrantList, /api/Employee/GetNominationLog
  '/api/Employee/GetNominationGrantList': {
    beLogic: 'EmployeeController: Accepts employee token. Calls usp_GetNominationGrantList to retrieve the list of grants for which nomination can be done, including scheme details and current nomination status.',
    sps: 'usp_GetNominationGrantList'
  },
  '/api/Employee/GetNominationLog': {
    beLogic: 'EmployeeController: Accepts employee token. Calls usp_GetNominationLog to return the historical log of all nomination submissions and changes made by the employee.',
    sps: 'usp_GetNominationLog'
  },

  // Row 29 - /api/Employee/SubmitNomineeDetails
  '/api/Employee/SubmitNomineeDetails': {
    beLogic: 'EmployeeController: Accepts nominee details for each grant. For each grant, resets existing nomination mappings via usp_ResetNominationGrantMapping, then inserts new mappings via usp_AddNominationGrantMapping. If full reset is needed, calls usp_ResetNominations before re-inserting mappings. Also triggers usp_UpdateRole to update designation fields and sends Form A email via USP_FormATransferMail.',
    sps: 'usp_ResetNominationGrantMapping, usp_AddNominationGrantMapping, usp_ResetNominations, usp_UpdateRole, usp_GetMailerContent, USP_FormATransferMail, USP_FormAUpdateMailURL'
  },

  // Row 30-31 - /api/EsopStatus/GetExerciseSummary (two versions based on role)
  '/api/EsopStatus/GetExerciseSummary': {
    beLogic: 'EsopStatusController: Two overloaded methods. First version (for standard roles): calls usp_GetExerciseSummary to list all exercise form submissions for the employee, then fetches scheme items per exercise via usp_GetExerciseSummarySchemes and attached form files via usp_GetExerciseFormsByExerciseID. Also fetches combined exercise-history records via usp_GetExerciseDetailsSameExNo. Second version (for payment gateway roles): uses usp_GetExerciseSummaryPGNew and same subsidiary calls.',
    sps: 'usp_GetExerciseSummary, usp_GetExerciseSummaryPGNew, usp_GetExerciseSummarySchemes, usp_GetExerciseFormsByExerciseID, usp_GetExerciseDetailsSameExNo'
  },

  // Row 32 - /api/EsopStatus/GetEsopStatusWithExpiry
  '/api/EsopStatus/GetEsopStatusWithExpiry': {
    beLogic: 'EsopStatusController: Accepts employee token. Executes stored procedure usp_GetEsopStatus_MultiExpiry via a raw SQL data reader to return multi-scheme ESOP status data including granted, vested, exercised, lapsed options with expiry details for each grant/vesting combination.',
    sps: 'usp_GetEsopStatus_MultiExpiry'
  },

  // Row 34 - /api/Exercise/GetExerciseForm, /api/Employee/GetEmployeeInfo
  '/api/Exercise/GetExerciseForm': {
    beLogic: 'ExerciseController: Accepts an exercise ID. Calls usp_GetExerciseFormsByExerciseID to return the exercise application form details and associated uploaded documents for the specified exercise.',
    sps: 'usp_GetExerciseFormsByExerciseID'
  },
  '/api/Employee/GetEmployeeInfo': {
    beLogic: 'EmployeeController: Accepts an exercise number or employee token. Executes USP_GetEmployeeInfoWithBeneficiary (or USP_GetEmployeeInfoNew for newer version) via a multi-result-set data reader to return comprehensive employee information including personal details, demat accounts, beneficiary details, and scheme-wise grant info for exercise processing.',
    sps: 'USP_GetEmployeeInfoWithBeneficiary, USP_GetEmployeeInfoNew'
  },

  // Row 35 - /api/Analysis/GetTaxSimulatorDetails, /api/Analysis/CalculateTaxSimulatorDetails
  '/api/Analysis/GetTaxSimulatorDetails': {
    beLogic: 'AnalysisController: Accepts perquisite value and employee token. Calls usp_GetTaxSimulatorDetails to return pre-calculated tax simulation data for the given perquisite value, including tax breakdowns at different income levels.',
    sps: 'usp_GetTaxSimulatorDetails'
  },
  '/api/Analysis/CalculateTaxSimulatorDetails': {
    beLogic: 'AnalysisController: Accepts perquisite value, other income, and employee token. Calls usp_CalculateTaxSimulatorDetails to dynamically calculate tax on exercise for the specified perquisite value and other income, returning tax slab-wise breakdown.',
    sps: 'usp_CalculateTaxSimulatorDetails'
  },

  // Row 36 - /api/EsopStatus/GetAccountStatus
  '/api/EsopStatus/GetAccountStatus': {
    beLogic: 'EsopStatusController: Accepts employee token. Queries AccountStatus entity via Entity Framework to return the current demat account approval and confirmation status for the employee, indicating whether demat is approved, pending, or rejected.',
    sps: 'None (uses EF query on AccountStatus entity)'
  },

  // Row 37 - /api/Employee/GetDematAccountByToken
  '/api/Employee/GetDematAccountByToken': {
    beLogic: 'EmployeeController: Accepts employee token. Validates the request header matches the token. Queries DematAccountDetails joined with DematAccountMappings via EF LINQ to return the single active demat account record for the employee.',
    sps: 'None (uses EF LINQ joins on DematAccountDetails and DematAccountMappings)'
  },

  // Row 38 - /api/Analysis/GetAnalysisDetailNew, /api/Analysis/GetAnalysis, /api/FMV/GetFMV
  '/api/Analysis/GetAnalysisDetailNew': {
    beLogic: 'AnalysisController: Accepts employee token. Fetches current FMV via usp_getFMV, calculates tax using sp_getEmpTaxNew, checks pre-clearance status via usp_Check_Preclearance_Applied, and returns detailed analysis data including potential exercise amounts, tax estimates, and gain/loss calculations per scheme.',
    sps: 'usp_getFMV, sp_getEmpTaxNew, usp_Check_Preclearance_Applied, USP_GET_MarketPriceDetails'
  },
  '/api/Analysis/GetAnalysis': {
    beLogic: 'AnalysisController: Accepts employee token. Fetches current FMV market price details via USP_GET_MarketPriceDetails and usp_getFMV. Calculates options analysis including potential gain, tax impact, and exercise cost using current stock price, grant price, and employee options data from EF entities.',
    sps: 'USP_GET_MarketPriceDetails, usp_getFMV'
  },
  '/api/FMV/GetFMV': {
    beLogic: 'FMVController: Calls usp_getFMVForDashborad to return the latest FMV (Fair Market Value) data for display on the employee dashboard.',
    sps: 'usp_getFMVForDashborad'
  },

  // Row 41 - /api/Exercise/GetPaymentGatewayListDetails
  '/api/Exercise/GetPaymentGatewayListDetails': {
    beLogic: 'ExerciseController: Accepts exercise number. Calls usp_getPaymentDetailsPG to return payment gateway transaction details for the specified exercise, including CAMS payment gateway status, transaction IDs, bank details, and payment amounts.',
    sps: 'usp_getPaymentDetailsPG'
  },

  // Row 43, 49, 50, 51 - /api/Exercise/GetPaymentListDetails
  '/api/Exercise/GetPaymentListDetails': {
    beLogic: 'ExerciseController: Accepts exercise number. Calls usp_getPaymentDetails to return full payment details for an exercise including exercise amount, perquisite tax, payment mode (RTGS/NEFT/Cheque), payment status, and payment gateway response details.',
    sps: 'usp_getPaymentDetails'
  },

  // Row 48 - /api/Reports/GetEmpExerciseHistory
  '/api/Reports/GetEmpExerciseHistory': {
    beLogic: 'ReportsController: Accepts filter parameters (employee ID, grant date range, search value, page number). Calls sp_getEmpExerciseHistoryReportNew to return a paginated list of all exercise history entries for the employee with grant details, exercise amounts, tax paid, and approval status.',
    sps: 'sp_getEmpExerciseHistoryReportNew'
  },

  // Row 52 - /api/Reports/GetGrantLetters
  '/api/Reports/GetGrantLetters': {
    beLogic: 'ReportsController: Accepts employee token. Calls USP_GetGrantLetters to return a list of all grant letters available for download by the employee, including scheme name, grant date, and document path.',
    sps: 'USP_GetGrantLetters'
  },

  // Row 53, 105 - /api/Employee/GetAllAnnexurePDFs
  '/api/Employee/GetAllAnnexurePDFs': {
    beLogic: 'EmployeeController: Accepts role ID and employee token. Calls uspGetAllAnnexurePDFs to return a list of all available annexure PDF documents for the employee, filtered by role, including document name, year, grant date, and file path.',
    sps: 'uspGetAllAnnexurePDFs'
  },

  // Row 54, 106, 168 - /api/Reports/GetReportUIMapping
  '/api/Reports/GetReportUIMapping': {
    beLogic: 'ReportsController: Accepts role and username. Calls sp_getReportUIMapping to return the list of report sections and sub-reports visible and accessible to the logged-in user based on their role and permissions.',
    sps: 'sp_getReportUIMapping'
  },

  // Row 56, 108 - /api/Exercise/GetExerciseCertificateDetails
  '/api/Exercise/GetExerciseCertificateDetails': {
    beLogic: 'ExerciseController: Accepts employee token. Executes usp_GetExercisableLapsedCancelled via a raw SQL stored procedure call with multiple result sets to return the exercise certificate data including exercisable, lapsed, and cancelled options grouped by scheme and vesting period.',
    sps: 'usp_GetExercisableLapsedCancelled'
  },

  // Row 57, 109, 169 - /api/Reports/ReportsContent
  '/api/Reports/ReportsContent': {
    beLogic: 'ReportsController: Returns static content/configuration for the reports module including available report types, filter options, and display metadata. Typically no direct SP call; returns data from application configuration or static content.',
    sps: 'None'
  },

  // Row 58, 63, 111, 175 - /api/Reports/GetVestedOptionsVestingWise
  '/api/Reports/GetVestedOptionsVestingWise': {
    beLogic: 'ReportsController: Accepts filter parameters (employee ID, grant/vesting/expiry date ranges, scheme name, page number). Calls sp_getVestedOptionsHistoryVestingWiseReport to return a paginated, filterable report of vested options for the employee grouped by vesting period.',
    sps: 'sp_getVestedOptionsHistoryVestingWiseReport'
  },

  // Row 59 - /api/Reports/GrantOptionStatusReport
  '/api/Reports/GrantOptionStatusReport': {
    beLogic: 'ReportsController: Accepts employee token, page start, and search value. Calls uspGetGrantStatusReport to return a grant-wise status summary showing granted, vested, exercised, lapsed, and unvested options for the employee.',
    sps: 'uspGetGrantStatusReport'
  },

  // Row 60, 116, 172 - /api/Reports/IndividualActionSummaryPDF
  '/api/Reports/IndividualActionSummaryPDF': {
    beLogic: 'ReportsController: Accepts employee token. Executes sp_getindividualoption_report via a multi-result-set raw SQL call to generate a comprehensive individual action summary PDF report with grant details, vesting schedule, exercise history, and outstanding options.',
    sps: 'sp_getindividualoption_report'
  },

  // Row 61 - /api/Reports/GetExercisePlanning
  '/api/Reports/GetExercisePlanning': {
    beLogic: 'ReportsController: Accepts employee token and page number. Calls usp_GetExercisePlanningReport to return exercise planning data for the employee, showing vesting dates, available options, current FMV, estimated tax, and net gain for future exercise planning.',
    sps: 'usp_GetExercisePlanningReport'
  },

  // Row 64 - /api/Reports/GetNotExercisedOptionsVestingWise
  '/api/Reports/GetNotExercisedOptionsVestingWise': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_getNotExercisedOptionsHistoryVestingWiseReport to return a paginated report of options that are vested but not yet exercised, grouped by vesting period.',
    sps: 'sp_getNotExercisedOptionsHistoryVestingWiseReport'
  },

  // Row 65, 66 - /api/Reports/GetUnvestedOptionsVestingWise
  '/api/Reports/GetUnvestedOptionsVestingWise': {
    beLogic: 'ReportsController: Accepts filter parameters (employee ID, grant/vesting/expiry date ranges, scheme name, page number). Calls sp_getUnvestedOptionsHistoryVestingWiseReport to return a paginated report of unvested options grouped by vesting period with future vesting dates.',
    sps: 'sp_getUnvestedOptionsHistoryVestingWiseReport'
  },

  // Row 67, 112, 113, 171, 176 - /api/Reports/LapsedCancelledOptionsReport
  '/api/Reports/LapsedCancelledOptionsReport': {
    beLogic: 'ReportsController: Accepts employee token, page number, and search value. Calls usp_GetLapsedCancelledOptions to return a paginated report of all lapsed and cancelled options for the employee with lapse/cancellation dates and reasons.',
    sps: 'usp_GetLapsedCancelledOptions'
  },

  // Row 69, 114, 177 - /api/Reports/EmpStockPriceReport
  '/api/Reports/EmpStockPriceReport': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_getTrustStockPriceReport to return a paginated stock price history report showing historical FMV and stock prices for the employee\'s exercise planning reference.',
    sps: 'sp_getTrustStockPriceReport'
  },

  // Row 71 - /api/Reports/GetMMAnnualReport
  '/api/Reports/GetMMAnnualReport': {
    beLogic: 'ReportsController: Calls USP_AnnaulReportPath to return the list of annual report documents available for download including file paths and year information.',
    sps: 'USP_AnnaulReportPath'
  },

  // Row 73 - /api/FAQ/GetFAQ
  '/api/FAQ/GetFAQ': {
    beLogic: 'FAQController: Queries the FAQMapping and FAQMaster entity tables via Entity Framework to return the list of frequently asked questions and answers categorized by FAQ category.',
    sps: 'None (uses EF queries on FAQMapping, FAQMaster, FAQCategory entities)'
  },

  // Row 74, 76 - /api/reports/GetVideoTraing
  '/api/reports/GetVideoTraing': {
    beLogic: 'ReportsController: Calls USP_VideoTraining to return the list of available training video entries including title, URL, and description for the video training section of the portal.',
    sps: 'USP_VideoTraining'
  },

  // Row 77 - /api/Logout/Logout
  '/api/Logout/Logout': {
    beLogic: 'LogoutController: Accepts employee token. Calls sp_updatessoid to invalidate the SSO session token, then calls Submitusercount to log the logout event. Returns success if the session was active and invalidated, or Unauthorized if no active session found.',
    sps: 'sp_updatessoid, Submitusercount'
  },

  // Row 78 - /api/RsuGrant/getRoleSummary
  '/api/RsuGrant/getRoleSummary': {
    beLogic: 'RsuGrantController: Accepts scheme ID and employee token with role. For HR role, calls usp_getAllOptionsSummary to return summary of all options across all employees. For employee role, calls Usp_getRoleSummary with token and role ID to return a role-specific summary of granted, vested, exercised, and unvested options.',
    sps: 'usp_getAllOptionsSummary, Usp_getRoleSummary'
  },

  // Row 79 - /api/Grant/GetGrantStatusSummary
  '/api/Grant/GetGrantStatusSummary': {
    beLogic: 'Controller not found in available codebase. Based on API name and schema, this API likely queries grant status summary data for HR/admin users showing total grants, pending approvals, active grants, and scheme-wise distribution.',
    sps: 'Not determinable from available source code'
  },

  // Row 80 - /api/Grant/GetOpenGrants
  '/api/Grant/GetOpenGrants': {
    beLogic: 'Controller not found in available codebase. Based on API purpose and RsuGrantController pattern, this API likely calls a stored procedure to return the list of open/active grant records requiring action by HR.',
    sps: 'Not determinable from available source code'
  },

  // Row 81 - /api/Grant/GetOnHoldCases
  '/api/Grant/GetOnHoldCases': {
    beLogic: 'Controller not found in available codebase. Based on DashboardController pattern and USP_GET_OnHoldHRDashNew, this API likely calls USP_GET_OnHoldHRDashNew to return employees or grants currently placed on hold for action by HR.',
    sps: 'Not determinable from available source code (likely USP_GET_OnHoldHRDashNew)'
  },

  // Row 82, 120, 166, 179 - /api/Employee/GetEmployeeList
  '/api/Employee/GetEmployeeList': {
    beLogic: 'EmployeeController: Accepts search criteria, page number, and filters. Queries EmployeeMaster and related entity tables via Entity Framework to return a paginated list of employees with their profile summary, role, entity, and cost center details.',
    sps: 'None (uses EF LINQ queries on EmployeeMaster, RoleMapping, CostCenterMaster, EntityMaster)'
  },

  // Row 83 - /api/Employee/AddEmployee, /api/Employee/UpdateEmployee
  '/api/Employee/AddEmployee': {
    beLogic: 'EmployeeController/EmployeeCRUDController: For Add - inserts a new EmployeeMaster record with all personal, employment, and payroll details using Entity Framework. For Update - finds the existing employee record by token and updates all relevant fields. Role mappings are also inserted or updated in RoleMapping table.',
    sps: 'None (direct EF insert/update on EmployeeMaster, RoleMapping entities)'
  },
  '/api/Employee/UpdateEmployee': {
    beLogic: 'EmployeeController: Accepts complete employee profile data. Updates EmployeeMaster record and related mapping tables (RoleMapping, CostCenterMaster assignments) via Entity Framework. Triggers email notifications for role changes via usp_UpdateRole.',
    sps: 'usp_UpdateRole, usp_GetMailerContent, USP_FormATransferMail, USP_FormAUpdateMailURL'
  },

  // Row 84 - /api/Employee/UpdatePayrollDetails
  '/api/Employee/UpdatePayrollDetails': {
    beLogic: 'EmployeeController: Accepts employee payroll-related details. Updates the EmployeeMaster record with payroll group, PAN, and financial details using Entity Framework. No stored procedure is directly called for this operation.',
    sps: 'None (direct EF update on EmployeeMaster)'
  },

  // Row 87 - /api/Separation/GetSeparationList
  '/api/Separation/GetSeparationList': {
    beLogic: 'Controller not found in available codebase. Based on ModeOfSepController pattern, this API likely calls GetModeOfSepration or usp_GetESOPModeOfSepration to return the list of employee separations (resignation, retirement, etc.) for HR management.',
    sps: 'Not determinable from available source code (likely GetModeOfSepration)'
  },

  // Row 88 - /api/Separation/GetOpenCases
  '/api/Separation/GetOpenCases': {
    beLogic: 'Controller not found in available codebase. Likely lists ModeOfSeperation records that are pending action. May use USP_GET_OnHoldHRDash or a related SP to return open/pending separation cases.',
    sps: 'Not determinable from available source code'
  },

  // Row 89 - /api/Separation/UpdateSeparation
  '/api/Separation/UpdateSeparation': {
    beLogic: 'Controller not found in available codebase. Likely calls Proc_UpdateMoSepration or Proc_UpdateOnHold to update the status of a separation case, triggering option cancellation, forfeiture, or hold as applicable.',
    sps: 'Not determinable from available source code (likely Proc_UpdateMoSepration, Proc_UpdateCancelNew)'
  },

  // Row 90 - /api/Separation/GetSeparationHistory
  '/api/Separation/GetSeparationHistory': {
    beLogic: 'Controller not found in available codebase. Likely returns history of executed mode-of-separation transactions for an employee via GetModeOfSepration or a related procedure.',
    sps: 'Not determinable from available source code'
  },

  // Row 91 - /api/Separation/GetSeparationDetails
  '/api/Separation/GetSeparationDetails': {
    beLogic: 'Controller not found in available codebase. Likely calls GetEmpDetailsModeOfSepration to return details of an employee\'s separation event including scheme-wise option impact.',
    sps: 'Not determinable from available source code (likely GetEmpDetailsModeOfSepration)'
  },

  // Row 92 - /api/Separation/AddSeparation
  '/api/Separation/AddSeparation': {
    beLogic: 'Controller not found in available codebase. Likely calls Proc_ExecuteMoSepration to execute the separation logic, updating option balances, triggering lapse or forfeiture based on the separation mode and vesting schedule.',
    sps: 'Not determinable from available source code (likely Proc_ExecuteMoSepration, Proc_UpdateMoSepration)'
  },

  // Row 95 - /api/Grant/GetGrantList
  '/api/Grant/GetGrantList': {
    beLogic: 'Controller not found in available codebase. Based on RsuGrantController and schema, this API likely calls a stored procedure to return the list of all grants created in the system with scheme, employee count, and status details.',
    sps: 'Not determinable from available source code'
  },

  // Row 96, 102 - /api/Grant/GetGrantDetails
  '/api/Grant/GetGrantDetails': {
    beLogic: 'Controller not found in available codebase. Based on schema (usp_GetGrantDetails), this API retrieves details of a specific grant including granted options, vesting schedule, exercise price, and employee allocations.',
    sps: 'Not determinable from available source code (likely usp_GetGrantDetails)'
  },

  // Row 97 - /api/Grant/UpdateBonusDetails
  '/api/Grant/UpdateBonusDetails': {
    beLogic: 'Controller not found in available codebase. Likely calls sp_addBonusScheme or sp_AddSchemeBonusOrSplitScheme to update bonus/split scheme details for an existing grant.',
    sps: 'Not determinable from available source code (likely sp_addBonusScheme, sp_AddSchemeBonusOrSplitScheme)'
  },

  // Row 98 - /api/Grant/AddGrant
  '/api/Grant/AddGrant': {
    beLogic: 'Controller not found in available codebase. Likely calls sp_InsertUpdateRSUGrantMapping or sp_InsertUpdateRSUGrantMappingNewRSU to insert a new grant record for employees, creating RSU grant mappings with options, allocation date, and scheme details.',
    sps: 'Not determinable from available source code (likely sp_InsertUpdateRSUGrantMapping, sp_InsertUpdateRSUGrantMappingNewRSU)'
  },

  // Row 99 - /api/Notification/GetGrantEmailTemplate
  '/api/Notification/GetGrantEmailTemplate': {
    beLogic: 'AlertsNotificationController (or a Notification controller): Calls uspGetEmailTemplate to return the available email templates for grant notifications, allowing HR to select or preview templates before sending grant emails.',
    sps: 'uspGetEmailTemplate'
  },

  // Row 100, 101 - /api/Grant/GetEmployeeGrantList
  '/api/Grant/GetEmployeeGrantList': {
    beLogic: 'Controller not found in available codebase. Based on RsuGrantController GetUserRSUGrantsNew pattern, this API calls sp_getUserRSUGrantsNew to return an employee-level grant listing with granted options, vesting schedule, exercised options, and balance for HR review.',
    sps: 'Not determinable from available source code (likely sp_getUserRSUGrantsNew)'
  },

  // Row 103 - /api/Grant/UploadGrantDetails
  '/api/Grant/UploadGrantDetails': {
    beLogic: 'Controller not found in available codebase. Based on RsuGrantController EditRsu pattern, this API handles bulk upload of grant details, calls Usp_BulkUploadTokens to validate tokens, and then calls sp_InsertUpdateRSUGrantMappingNewRSU to insert or update grant records in bulk.',
    sps: 'Not determinable from available source code (likely Usp_BulkUploadTokens, sp_InsertUpdateRSUGrantMappingNewRSU)'
  },

  // Row 104 - /api/Employee/GetDesignatedList
  '/api/Employee/GetDesignatedList': {
    beLogic: 'EmployeeController: Queries EmployeeMaster via Entity Framework filtering on designated employee flag (IsDesignated) to return the list of employees marked as designated persons for insider trading compliance purposes.',
    sps: 'None (likely EF query on EmployeeMaster filtered by designated flag)'
  },

  // Row 110, 174 - /api/Reports/GetGrantSummaryReport
  '/api/Reports/GetGrantSummaryReport': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_getTrustGrantSummaryReport to return a paginated grant summary report with employee-wise and scheme-wise grant details including granted, vested, exercised, and outstanding options.',
    sps: 'sp_getTrustGrantSummaryReport'
  },

  // Row 115, 170 - repeat of GetEmpExerciseHistory already covered

  // Row 117, 178 - /api/Reports/GetNominationReport
  '/api/Reports/GetNominationReport': {
    beLogic: 'ReportsController: Accepts filter parameters (employee ID, date range, page number, search value). Calls sp_NominationReport to return a paginated nomination report showing nominee details, nomination status, and grant mapping for compliance purposes.',
    sps: 'sp_NominationReport'
  },

  // Row 118, 180 - /api/Reports/GetPayrollReport
  '/api/Reports/GetPayrollReport': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_TrustHRLotWisePayrollReportNew to return a lot-wise payroll report with perquisite tax details suitable for payroll processing and Form 16 generation.',
    sps: 'sp_TrustHRLotWisePayrollReportNew'
  },

  // Row 119, 173 - /api/Reports/GetGrantConsolidatedReport
  '/api/Reports/GetGrantConsolidatedReport': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_getTrustGrantConsolidateReport to return a consolidated grant report including total options granted, vested, exercised, lapsed, and cancelled across schemes and cost centers.',
    sps: 'sp_getTrustGrantConsolidateReport'
  },

  // Row 121, 182 - /api/Reports/GetOptionExpiryReport
  '/api/Reports/GetOptionExpiryReport': {
    beLogic: 'ReportsController: Accepts filter parameters. Calls sp_ExpiryReportLogs to return a report of options that have expired or are about to expire, showing scheme, vesting, and expiry dates for each grant.',
    sps: 'sp_ExpiryReportLogs'
  },

  // Row 122 - /api/Tax/GetPerquisiteData
  '/api/Tax/GetPerquisiteData': {
    beLogic: 'Controller not found in available codebase. Based on API purpose and schema, this API likely queries perquisite tax data for approved/completed exercises, returning perquisite value, tax amount, and payment status for download/view.',
    sps: 'Not determinable from available source code'
  },

  // Row 123 - /api/Tax/GetPendingPerquisite
  '/api/Tax/GetPendingPerquisite': {
    beLogic: 'Controller not found in available codebase. Likely returns exercises that have pending perquisite tax payments, using usp_GetPendingPaymentExercises or a similar SP.',
    sps: 'Not determinable from available source code (likely usp_GetPendingPaymentExercises)'
  },

  // Row 124 - /api/Tax/GetPerquisiteHistory
  '/api/Tax/GetPerquisiteHistory': {
    beLogic: 'Controller not found in available codebase. Likely returns historical perquisite tax records for completed exercises using sp_getEmpExerciseHistoryReportNew or a perquisite-specific SP.',
    sps: 'Not determinable from available source code'
  },

  // Row 125 - /api/Options/GetHoldingCC
  '/api/Options/GetHoldingCC': {
    beLogic: 'Controller not found in available codebase. Based on API name, this likely queries the options balance grouped by cost center, returning a summary of holdings by cost center for ESOP accounting purposes.',
    sps: 'Not determinable from available source code'
  },

  // Row 126 - /api/Options/GetHoldingCCDetails
  '/api/Options/GetHoldingCCDetails': {
    beLogic: 'Controller not found in available codebase. Likely returns detailed options holding data filtered by cost center, with employee-level breakdown of granted, vested, exercised, and outstanding options.',
    sps: 'Not determinable from available source code'
  },

  // Row 127 - /api/Trust/GetDashboardSummary
  '/api/Trust/GetDashboardSummary': {
    beLogic: 'TrustApprovalController or TrustProfileController: Validates the trust user via usp_checkUserTrust header check. Returns dashboard summary data including pending payment exercises, acknowledged exercises, lot-allotted exercises, and open lots counts for the trust user.',
    sps: 'usp_checkUserTrust, usp_GetPendingPaymentExercises, usp_GetApplicationAcknowledgedExercisesMoveToLot, usp_LotAllotedExercises, usp_GetOpenLots'
  },

  // Row 128 - /api/Trust/GetGrantStatus
  '/api/Trust/GetGrantStatus': {
    beLogic: 'TrustApprovalController: Validates trust user via usp_checkUserTrust. Returns grant status summary for trust operations showing pending, active, and closed grant counts from scheme master data.',
    sps: 'usp_checkUserTrust'
  },

  // Row 129 - /api/Trust/GetExerciseRequests
  '/api/Trust/GetExerciseRequests': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_GetPendingPaymentExercises to return the list of exercise requests pending payment confirmation from the trust side, with employee and exercise details.',
    sps: 'usp_checkUserTrust, usp_GetPendingPaymentExercises'
  },

  // Row 130 - /api/Trust/GetPendingAnnexures
  '/api/Trust/GetPendingAnnexures': {
    beLogic: 'TrustApprovalController or DISlipController: Lists exercise requests that need annexure generation. Queries pending exercises that have not yet had DI slips or annexures created for them.',
    sps: 'usp_checkUserTrust'
  },

  // Row 131 - /api/Trust/GetTrustProfile
  '/api/Trust/GetTrustProfile': {
    beLogic: 'TrustProfileController: Validates trust user via usp_checkUserTrust header check. Executes GetTrustProfile stored procedure via raw SQL data reader returning multiple result sets: trust profile, trustees, contacts, signatories, and demat accounts.',
    sps: 'usp_checkUserTrust, GetTrustProfile'
  },

  // Row 132 - /api/Trust/GetTrustDetails
  '/api/Trust/GetTrustDetails': {
    beLogic: 'TrustProfileController or TrustApprovalController: Retrieves detailed trust entity information including entity name, PAN, address, incorporation details. Returns data from TrustDetail entity table via Entity Framework.',
    sps: 'usp_checkUserTrust'
  },

  // Row 133 - /api/Trust/GetBankDetails
  '/api/Trust/GetBankDetails': {
    beLogic: 'TrustApprovalController or TrustProfileController: Returns bank account details of the trust including IFSC, account number, bank name, and branch. Data comes from TrustDetail or related entity via EF.',
    sps: 'usp_checkUserTrust'
  },

  // Row 134 - /api/Trust/GetDematDetails
  '/api/Trust/GetDematDetails': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_GetTrustDemats to return the list of demat accounts held by the trust, including depository info, client IDs, and holding quantities.',
    sps: 'usp_checkUserTrust, usp_GetTrustDemats'
  },

  // Row 135 - /api/Trust/GetEntityDetails
  '/api/Trust/GetEntityDetails': {
    beLogic: 'TrustApprovalController or TrustProfileController: Returns entity/company details relevant to the trust, including entity name, CIN, registered address, and associated cost centers and departments.',
    sps: 'usp_checkUserTrust'
  },

  // Row 136 - /api/Trust/GetPaymentList
  '/api/Trust/GetPaymentList': {
    beLogic: 'ExerciseController: Validates trust user via header check. Calls usp_getPaymentListDetails to return a list of all pending payment transactions including exercise number, employee, amount, and payment status for trust-side review.',
    sps: 'usp_checkUserTrust, usp_getPaymentListDetails'
  },

  // Row 137 - /api/Trust/GetPaymentDetails
  '/api/Trust/GetPaymentDetails': {
    beLogic: 'ExerciseController: Validates trust user. Calls usp_getPaymentDetails to return detailed payment information for a specific exercise transaction including payment mode, instrument number, bank details, and perquisite tax breakdown.',
    sps: 'usp_checkUserTrust, usp_getPaymentDetails'
  },

  // Row 138, 145 - /api/Trust/GetExercisePayments
  '/api/Trust/GetExercisePayments': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_GetPendingPaymentExercises to return exercise payment records grouped by payment status (pending, verified, completed) for trust reconciliation and approval.',
    sps: 'usp_checkUserTrust, usp_GetPendingPaymentExercises'
  },

  // Row 139, 146 - /api/Trust/GetPerquisitePayments
  '/api/Trust/GetPerquisitePayments': {
    beLogic: 'TrustApprovalController: Validates trust user. Returns perquisite tax payment details for exercises, fetching records where perquisite payment is pending or completed. Used for payroll coordination.',
    sps: 'usp_checkUserTrust, usp_GetPendingPaymentExercises'
  },

  // Row 140, 147 - /api/Trust/ResubmitPayment
  '/api/Trust/ResubmitPayment': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_SubmitApplicationPaymentDoneExercise to mark a payment as done/acknowledged, moving the exercise from pending to acknowledged state.',
    sps: 'usp_checkUserTrust, usp_SubmitApplicationPaymentDoneExercise'
  },

  // Row 141 - /api/Trust/GetLotList
  '/api/Trust/GetLotList': {
    beLogic: 'ReportsController or ExerciseController: Calls usp_getAllLots to return a list of all lots created for exercise processing, with lot name, date range, and status.',
    sps: 'usp_getAllLots'
  },

  // Row 142 - /api/Trust/GetPayInSlip
  '/api/Trust/GetPayInSlip': {
    beLogic: 'ExerciseController: Validates trust user via header check. Calls usp_getPayInList or usp_getPayInListNew to return pay-in slip details for a specific lot, including employee demat, share count, and bank details for CDSL/NSDL pay-in process.',
    sps: 'usp_checkUserTrust, usp_getPayInList, usp_getPayInListNew'
  },

  // Row 143 - /api/Trust/GetLotDetails
  '/api/Trust/GetLotDetails': {
    beLogic: 'ExerciseController: Accepts lot ID. Calls usp_getLotDetails to return exercise records assigned to a specific lot, including employee token, exercise scheme, options count. Also fetches scheme names via usp_getExercisedSchemes and option counts via usp_getExercisedOptions.',
    sps: 'usp_getLotDetails, usp_getExercisedSchemes, usp_getExercisedOptions'
  },

  // Row 144 - /api/Trust/GetLotPaymentDetails
  '/api/Trust/GetLotPaymentDetails': {
    beLogic: 'ExerciseController: Accepts lot ID. Returns payment details for all exercises in the lot using usp_getPaymentDetails, aggregated for trust payment processing.',
    sps: 'usp_getPaymentDetails'
  },

  // Row 148 - /api/Trust/RejectPayment
  '/api/Trust/RejectPayment': {
    beLogic: 'TrustApprovalController: Validates trust user. Accepts exercise number and calls usp_reverseOptions to reverse the exercise, restoring the option balance and marking the exercise as rejected/cancelled with audit trail.',
    sps: 'usp_checkUserTrust, usp_reverseOptions'
  },

  // Row 149 - /api/Trust/CreateLot
  '/api/Trust/CreateLot': {
    beLogic: 'ExerciseController: Validates trust user. Checks for existing lot name via usp_checkLotExists. If validation passes, creates a new lot and assigns exercises to it via usp_createLot. Returns the new lot ID. If duplicate lot exists, deletes it via usp_deleteLot before creation.',
    sps: 'usp_checkUserTrust, usp_checkLotExists, usp_createLot, usp_deleteLot'
  },

  // Row 150 - /api/Trust/AddLotPayments
  '/api/Trust/AddLotPayments': {
    beLogic: 'ExerciseController: Validates trust user. Processes lot-level payment details submitted by trust. Calls usp_Update_PaymentMethod to update payment instrument details and usp_RemoveExistingPerquisitePayments to clear old perquisite records before re-inserting new ones.',
    sps: 'usp_checkUserTrust, usp_Update_PaymentMethod, usp_RemoveExistingPerquisitePayments, Usp_Update_Exer_perq_Status'
  },

  // Row 151 - /api/Trust/AssignLot
  '/api/Trust/AssignLot': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_MoveExerciseToLot to assign a specific exercise to a lot for processing, updating the exercise record with the lot assignment.',
    sps: 'usp_checkUserTrust, usp_MoveExerciseToLot'
  },

  // Row 152 - /api/Trust/GetAnnexureHistory
  '/api/Trust/GetAnnexureHistory': {
    beLogic: 'TrustApprovalController or DISlipController: Validates trust user. Calls SecretarialReportTrustByLotID or SecretarialReportTrustByEmpId to return the history of annexures generated for exercises, including lot details and employee allocations.',
    sps: 'usp_checkUserTrust, SecretarialReportTrustByLotID'
  },

  // Row 153 - /api/Trust/GetDISlipList
  '/api/Trust/GetDISlipList': {
    beLogic: 'DISlipController: Validates trust user via header. Calls USP_getDISlipList to return a paginated list of Delivery Instruction (DI) slips with filtering by search criteria, date range, and status.',
    sps: 'usp_checkUserTrust, USP_getDISlipList'
  },

  // Row 154 - /api/Trust/GetDISlipDetails
  '/api/Trust/GetDISlipDetails': {
    beLogic: 'DISlipController: Returns details of a specific DI slip including employee demat details, share quantities, and DP information for a given DI slip ID.',
    sps: 'usp_checkUserTrust'
  },

  // Row 155 - /api/Trust/ViewDISlip
  '/api/Trust/ViewDISlip': {
    beLogic: 'DISlipController: Returns view data for a specific DI slip including multi-result-set data from Usp_getAnnextureDetailedView having employee details, annexure entries, and scheme assignments.',
    sps: 'usp_checkUserTrust, Usp_getAnnextureDetailedView'
  },

  // Row 156 - /api/Trust/CloseDISlip
  '/api/Trust/CloseDISlip': {
    beLogic: 'DISlipController: Validates trust user. Calls ExerciseStatusUpdation logic (sp_Update_ExerciseApproveRejectStatus or similar SP) to mark the DI slip as closed, updating exercise status to indicate shares have been transferred.',
    sps: 'usp_checkUserTrust, sp_Update_ExerciseApproveRejectStatus'
  },

  // Row 157 - /api/Trust/GetEmployeeDemat
  '/api/Trust/GetEmployeeDemat': {
    beLogic: 'EmployeeController or TrustApprovalController: Validates trust user. Calls uspGetListPendingApproval_Beneficiary to return employee demat account records pending trust approval, including account details and verification status.',
    sps: 'usp_checkUserTrust, uspGetListPendingApproval_Beneficiary'
  },

  // Row 158 - /api/Trust/GetEmployeeDematDetails
  '/api/Trust/GetEmployeeDematDetails': {
    beLogic: 'TrustApprovalController: Validates trust user. Returns detailed demat account information for a specific employee including DP ID, client ID, account type, depository, and confirmation status for trust review.',
    sps: 'usp_checkUserTrust'
  },

  // Row 159 - /api/Trust/RejectEmployeeDemat
  '/api/Trust/RejectEmployeeDemat': {
    beLogic: 'TrustApprovalController or EmployeeController: Validates trust user. Calls UpdateTrustBeneficiaryDet or equivalent to reject a pending employee demat account submission with remarks, updating the account status to rejected.',
    sps: 'usp_checkUserTrust'
  },

  // Row 160 - /api/Trust/GetBeneficiaryList
  '/api/Trust/GetBeneficiaryList': {
    beLogic: 'EmployeeController/TrustApprovalController: Validates trust user. Calls uspGetListPendingApproval_Beneficiary to return a list of beneficiary detail submissions pending trust review and approval.',
    sps: 'usp_checkUserTrust, uspGetListPendingApproval_Beneficiary'
  },

  // Row 161 - /api/Trust/GetBeneficiaryDetails
  '/api/Trust/GetBeneficiaryDetails': {
    beLogic: 'EmployeeController or TrustApprovalController: Validates trust user. Returns detailed beneficiary information for a specific employee including DP ID, PAN, client ID, and nominee details for trust verification.',
    sps: 'usp_checkUserTrust, uspGetDPPANName'
  },

  // Row 162 - /api/Trust/RejectBeneficiary
  '/api/Trust/RejectBeneficiary': {
    beLogic: 'EmployeeController or TrustApprovalController: Validates trust user. Updates the beneficiary record status to rejected using Entity Framework update on the beneficiary entity, with remarks for rejection reason.',
    sps: 'usp_checkUserTrust'
  },

  // Row 163 - /api/Trust/GetTrustDematAccounts
  '/api/Trust/GetTrustDematAccounts': {
    beLogic: 'TrustApprovalController: Validates trust user via usp_checkUserTrust. Calls usp_GetTrustDemats to return all demat accounts registered under the trust, including depository-wise account details, client IDs, and share holding quantities.',
    sps: 'usp_checkUserTrust, usp_GetTrustDemats'
  },

  // Row 164 - /api/Trust/GetTrustDematDetails
  '/api/Trust/GetTrustDematDetails': {
    beLogic: 'TrustApprovalController: Validates trust user. Returns specific demat account details for a trust demat entry by ID, including depository, client ID, share count, and account type.',
    sps: 'usp_checkUserTrust, usp_GetTrustDemats'
  },

  // Row 165 - /api/Trust/AddTrustDemat
  '/api/Trust/AddTrustDemat': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_InsertUpdateTrustDemats to insert or update a trust demat account record with depository ID, client ID, options count, and account type.',
    sps: 'usp_checkUserTrust, usp_InsertUpdateTrustDemats'
  },

  // Row 167 - UpdatePersonalDetails already covered

  // Row 181 - /api/Reports/GetDematMasterReport
  '/api/Reports/GetDematMasterReport': {
    beLogic: 'ReportsController: Calls sp_getdematvalidation_report to return a demat account validation report showing employees with valid and invalid demat account configurations for compliance purposes.',
    sps: 'sp_getdematvalidation_report'
  },

  // Row 183 - /api/Trust/GetOptionReversal
  '/api/Trust/GetOptionReversal': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_GetReversedExercises to return a list of exercises that have been reversed/rejected, showing reversal date, employee, and options restored.',
    sps: 'usp_checkUserTrust, usp_GetReversedExercises'
  },

  // Row 184 - /api/Trust/GetPendingReversals
  '/api/Trust/GetPendingReversals': {
    beLogic: 'TrustApprovalController: Validates trust user. Returns exercises that are in a state pending reversal action, calling usp_GetPendingPaymentExercises filtered for reversal-eligible records.',
    sps: 'usp_checkUserTrust, usp_GetPendingPaymentExercises'
  },

  // Row 185 - /api/Trust/GetReversalHistory
  '/api/Trust/GetReversalHistory': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_GetReversedExercises with history filter to return the complete historical log of reversed exercises including original exercise details and reversal reason.',
    sps: 'usp_checkUserTrust, usp_GetReversedExercises'
  },

  // Row 186 - /api/Trust/GetExerciseStatusList
  '/api/Trust/GetExerciseStatusList': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls uspGetListPendingApproval to return the list of exercise requests with their current status (pending, acknowledged, lot-allotted, payment done) for trust monitoring.',
    sps: 'usp_checkUserTrust, uspGetListPendingApproval'
  },

  // Row 187 - /api/Trust/SubmitExerciseStatus
  '/api/Trust/SubmitExerciseStatus': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_SubmitApplicationPaymentDoneExercise to update the status of exercises in bulk, moving them through the workflow stages (acknowledged, payment done, etc.).',
    sps: 'usp_checkUserTrust, usp_SubmitApplicationPaymentDoneExercise'
  },

  // Row 188 - /api/Trust/MoveToLot
  '/api/Trust/MoveToLot': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_MoveExerciseToLot to move selected exercise requests into a specified lot for batch processing of demat transfers.',
    sps: 'usp_checkUserTrust, usp_MoveExerciseToLot'
  },

  // Row 189 - /api/Trust/RemoveFromLot
  '/api/Trust/RemoveFromLot': {
    beLogic: 'TrustApprovalController: Validates trust user. Calls usp_RemoveExerciseFromLot to remove selected exercises from a lot, returning them to the unassigned pool for re-assignment.',
    sps: 'usp_checkUserTrust, usp_RemoveExerciseFromLot'
  }
};

// Helper to get mapping for a given API URL (handles partial and multi-URL cells)
function getMapping(apiUrl) {
  if (!apiUrl) return null;
  const url = apiUrl.trim();
  // Direct match
  if (apiMapping[url]) return apiMapping[url];
  // Try without trailing slash
  if (apiMapping[url.replace(/\/$/, '')]) return apiMapping[url.replace(/\/$/, '')];
  return null;
}

// For cells with multiple APIs, combine all mappings
function getMappingForCell(cellValue) {
  if (!cellValue) return null;
  
  const apis = cellValue.split(',').map(a => a.trim()).filter(Boolean);
  
  // Collect all unique data
  let beLogics = [];
  let allSps = new Set();
  
  for (const api of apis) {
    const mapping = getMapping(api);
    if (mapping) {
      beLogics.push(mapping.beLogic);
      if (mapping.sps && mapping.sps !== 'None') {
        mapping.sps.split(',').map(s => s.trim()).filter(Boolean).forEach(sp => allSps.add(sp));
      }
    }
  }
  
  if (beLogics.length === 0) return null;
  
  const combinedBeLogic = beLogics.length === 1 
    ? beLogics[0] 
    : beLogics.map((l, i) => `${apis[i]}: ${l}`).join(' | ');
  
  const combinedSps = allSps.size > 0 ? Array.from(allSps).join(', ') : 'None';
  
  return { beLogic: combinedBeLogic, sps: combinedSps };
}

// Read input file
const wb = XLSX.readFile(inputFile);
const wsName = wb.SheetNames[0];
const ws = wb.Sheets[wsName];
const data = XLSX.utils.sheet_to_json(ws, { header: 1 });

// Find column indices
const headerRow = data[0];
const colBELogic = headerRow.indexOf('BE Logic');
const colSPs = headerRow.indexOf('Store Procedure Names');
const colLegacyAPI = headerRow.indexOf('Legacy API Details');

console.log(`Column indices - BE Logic: ${colBELogic}, Store Procedure Names: ${colSPs}, Legacy API Details: ${colLegacyAPI}`);
console.log(`Total rows: ${data.length}`);

let updatedCount = 0;
let notFoundCount = 0;

// Update each data row
for (let i = 1; i < data.length; i++) {
  const row = data[i];
  const apiCell = row[colLegacyAPI];
  
  if (!apiCell) continue;
  
  const mapping = getMappingForCell(String(apiCell));
  
  if (mapping) {
    row[colBELogic] = mapping.beLogic;
    row[colSPs] = mapping.sps;
    updatedCount++;
    console.log(`Row ${i + 1}: Updated - ${String(apiCell).substring(0, 60)}`);
  } else {
    notFoundCount++;
    console.log(`Row ${i + 1}: No mapping found for: ${String(apiCell).substring(0, 80)}`);
  }
}

console.log(`\nUpdated: ${updatedCount} rows`);
console.log(`Not found: ${notFoundCount} rows`);

// Write back to sheet
const newWs = XLSX.utils.aoa_to_sheet(data);

// Preserve column widths if any
if (ws['!cols']) newWs['!cols'] = ws['!cols'];
if (ws['!rows']) newWs['!rows'] = ws['!rows'];
if (ws['!merges']) newWs['!merges'] = ws['!merges'];

wb.Sheets[wsName] = newWs;

XLSX.writeFile(wb, outputFile);
console.log(`\nFile saved to: ${outputFile}`);
