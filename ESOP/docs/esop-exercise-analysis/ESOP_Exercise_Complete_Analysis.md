# ESOP Exercise Functionality — Complete Analysis & Rebuild Documentation

**Project:** MESOP (Mahindra Employee Stock Option Plan) — Legacy ASP.NET Web API  
**Framework:** ASP.NET Web API (.NET 4.6.1), Entity Framework 6, SQL Server  
**Context Entity:** `esopdbEntities` (Model1.edmx)  
**Analysis Date:** May 2026  
**Purpose:** Full reverse-engineering to rebuild the Exercise ESOP Options feature in a new system.

---

## Table of Contents

1. [System Architecture Overview](#1-system-architecture-overview)
2. [Database Configuration](#2-database-configuration)
3. [Role System](#3-role-system)
4. [Complete Exercise Workflow](#4-complete-exercise-workflow)
5. [API Endpoint Reference — Exercise Flow](#5-api-endpoint-reference--exercise-flow)
6. [Stored Procedure Catalog](#6-stored-procedure-catalog)
7. [Financial Calculations (Detailed)](#7-financial-calculations-detailed)
8. [Tax Simulation Logic (Deep Analysis)](#8-tax-simulation-logic-deep-analysis)
9. [FMV (Fair Market Value) System](#9-fmv-fair-market-value-system)
10. [Payment Gateway Integration](#10-payment-gateway-integration)
11. [Request/Response Model Reference](#11-requestresponse-model-reference)
12. [Status Code Dictionary](#12-status-code-dictionary)
13. [Notification & Alert System](#13-notification--alert-system)
14. [SAP Integration](#14-sap-integration)
15. [Key Validations & Business Rules](#15-key-validations--business-rules)
16. [Data Flow: UI → API → DB → Response](#16-data-flow-ui--api--db--response)
17. [Known Bugs & Technical Debt](#17-known-bugs--technical-debt)
18. [Rebuild Checklist](#18-rebuild-checklist)

---

## 1. System Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                        MESOP Web Application                        │
│                      (Frontend — Angular/React)                     │
└──────────────────────────────┬──────────────────────────────────────┘
                               │  HTTPS / Basic Auth
┌──────────────────────────────▼──────────────────────────────────────┐
│                    ASP.NET Web API (Legacy)                          │
│                                                                      │
│  ┌──────────────────┐  ┌──────────────────┐  ┌───────────────────┐ │
│  │ ExerciseController│  │EsopStatusController│ │AnalysisController │ │
│  │  (3837 lines)    │  │  (1424 lines)    │  │   (747 lines)    │ │
│  └────────┬─────────┘  └────────┬─────────┘  └────────┬──────────┘ │
│           │                     │                      │             │
│  ┌────────▼─────────┐  ┌────────▼─────────┐  ┌────────▼──────────┐ │
│  │EmployeeController│  │  FMVController   │  │PaymentGatewayCtrl │ │
│  │  (5486 lines)    │  │   (200 lines)    │  │  (389 lines)      │ │
│  └────────┬─────────┘  └────────┬─────────┘  └────────┬──────────┘ │
└───────────┼─────────────────────┼──────────────────────┼────────────┘
            └─────────────────────┴──────────────────────┘
                                │  Entity Framework / ADO.NET
┌───────────────────────────────▼─────────────────────────────────────┐
│                    SQL Server Database (esopdb-uat01)                │
│              50+ Stored Procedures   |   30+ Tables                  │
└─────────────────────────────────────────────────────────────────────┘
                                │
         ┌──────────────────────┼──────────────────────┐
         ▼                      ▼                       ▼
  SAP HR System          PayU (legacy)          Online PG
  (Tax Updation)       (commented out)         (Payment Gateway)
```

### Authentication
- **Filter:** `[BasicAuthantication]` on all controllers — HTTP Basic Auth
- **Action filter:** `[BasicAction]` — applied globally
- **Role authorization:** `[AllRolesAuthorization(new int[] {...})]` per method
- **Token identity check:** `UserName` HTTP header validated against request body `TokenNumber` on sensitive endpoints (GetLots, GetPayInList, GetExerciseList, GetExerciseSummary, GetPaymentListFilters, DownloadApplicationForm)

---

## 2. Database Configuration

### Active Connection String (from Web.config)

```xml
<add name="esopdbEntities"
     connectionString="metadata=res://*/Model1.csdl|res://*/Model1.ssdl|res://*/Model1.msl;
       provider=System.Data.SqlClient;
       provider connection string=&quot;
         data source=NMLTCI0683\SQLEXPRESS;
         initial catalog=esopdb-uat01;
         persist security info=True;
         user id=sa;
         password=Mesop@123;
         MultipleActiveResultSets=True;
         App=EntityFramework&quot;"
     providerName="System.Data.EntityClient"/>
```

| Parameter | Value |
|---|---|
| Server | `NMLTCI0683\SQLEXPRESS` |
| Database | `esopdb-uat01` |
| Auth | SQL Auth (`sa` / `Mesop@123`) |
| MARS | Enabled |
| EF Model | `Model1.edmx` |

### Historical/Other Environments (commented in web.config)

| Environment | Server | Database |
|---|---|---|
| Azure UAT | `esopdbsrv01.database.windows.net` | `esopdb-uat`, `esopdb-uat01` |
| Azure Prod | `esopdbsrv01.database.windows.net` | `esopdb-prod` |
| Azure UAT (Mazumdar) | `mazumesomssql-svr01-svr.database.windows.net` | `esopdb-uat01` |
| Local Dev | `MUM-9KG95M2\SQLEXPRESS` | `TestDataDemo_Mob` |
| Remote Dev | `10.40.3.158` | `TestDataDemo_Mob` |

### Key App Settings

| Key | Value | Purpose |
|---|---|---|
| `SAPTaxUpdationAPI` | `http://rq2mitcapcs.corp.mahindra.com:8001/sap/bc/zzhr_mesop_tax?sap-client=500` | SAP HR tax upload API |
| `SAPTaxUpdationAPIUsername` | `bcone-10361` | SAP Basic Auth username |
| `SAPTaxUpdationAPIPassword` | `Critical@106` | SAP Basic Auth password |
| `FormFilePath` | `C:\ESOP\ExerciseForms\` | Physical path for exercise PDF forms |
| `FormFileURL` | `http://1b.bcone.com/ESOP_Dev/ExerciseForms/` | URL to serve exercise forms |
| `SURL` | `https://uat.mesop.in/SSO/PaymentResponse.aspx` | PayU success callback |
| `FURL` | `https://uat.mesop.in/SSO/PaymentResponse.aspx` | PayU failure callback |
| `SendUrl` | `https://test.payu.in/_payment` | PayU payment endpoint |
| `Key` | `tXjTgO` | PayU merchant key |
| `Salt` | `QYcSzlbk` | PayU salt |
| `MRiseURL` | `https://servicebus-newmrise-uat.servicebus.windows.net/topic-uat/messages` | MRise notification bus |
| `DefaultTimeoutInMinutes` | `5256` | Session timeout (~3.6 days) |

---

## 3. Role System

| Role ID | Role Name | Access Level |
|---|---|---|
| 1 | Admin / Super Admin | Full access |
| 2 | HR | HR operations + exercise list management |
| 3 | Employee | Core exercise operations |
| 4–7 | Various HR sub-roles | Partial HR access |
| 8 | Trust Admin | Trust operations (SAP, lots) |
| 9 | Trust Operations | Trust exercise management |
| 10 | Auditor/View Only | Read-only reports |
| 11 | System / Integration | Background processes |

**Trust role** = Role 3 (used for lot management, pay-in, exercise approval)  
**Employee role** = Role 3 is also the self-service employee (context-dependent by authentication)

---

## 4. Complete Exercise Workflow

### 4.1 High-Level State Machine

```
                         [EMPLOYEE]
                             │
                    ① Check Eligibility
                    (Demat + Options)
                             │
                  ┌──────────▼──────────┐
                  │  ESOP Status Check  │
                  │  (vested options,   │
                  │   exercisable qty)  │
                  └──────────┬──────────┘
                             │
                    ② Tax Simulation
                    (AnalysisController)
                             │
                    ③ Fill Exercise Form
                    (SaveEmployeeExercise)
                             │
                    ④ Submit Exercise Form
                    (SubmitEmployeeExercise)
                             │
              ┌──────────────┼──────────────┐
              │              │              │
          OFFLINE         ONLINE         QUICK
          PAYMENT         PAYMENT        EXERCISE
              │              │              │
         ⑤ Submit       ⑤ PG Init    ⑤ Direct
         Cheque Det.    (CAMS/PayU)   Confirm
              │              │              │
              └──────────────▼──────────────┘
                             │
                    [TRUST REVIEW]
                             │
                   ⑥ GetPaymentList
                   (Trust views all)
                             │
                   ⑦ SubmitPaymentListStatus
                             │
              ┌──────────────┼──────────────┐
              │              │              │
           APPROVE        REJECT         ACK
           (A)            (R)            (E)
              │              │              │
         ⑧ Options      ⑧ Options    ⑧ Alert
         Confirmed      Reversed     Sent
              │
         ⑨ Share Transfer
         (Trust updates date)
              │
         ⑩ SAP Tax
         Updation Push
```

### 4.2 Detailed Step-by-Step Workflow

#### STEP 1: Eligibility Checks (Pre-Exercise)

**API Call:** `POST /api/EsopStatus/GetAccountStatus`  
**Purpose:** Verify demat account is active and complete  
**Logic:**
```
JOIN DematAccountDetails + DematAccountMappings
WHERE TokenID = @TokenNumber AND IsActive = true
AND ALL fields non-null: DematAccountType, DepositoryID, 
    DepositoryParticipantsName, DPIDNo, ClientID, AccountNo
ORDER BY ID DESC — take first
```
- Returns `AccountStatus: false` if no valid demat exists
- Returns `AccountStatus: false` if demat `Status = false` (not approved by trust)
- Returns `AccountStatus: true` only if active + approved + all fields present

**API Call:** `POST /api/EsopStatus/GetEsopStatus` or `GetEsopStatusNew`  
**SP:** `[dbo].[usp_GetEsopStatus] @TokenNumber` (6 result sets)  
**Returns:**
1. `RSUGrantMappings` — all grants for employee
2. `SchemeMasters` — scheme definitions
3. `SchemeVestingMappings` — vesting schedule per scheme
4. `EmployeeExerciseForms` — past exercise records
5. `VestedOptionsResults` — current exercisable options breakdown
6. `ExercisePaymentDetails` — payment status per exercise

#### STEP 2: Option Quantity & Vesting Validation

**API Call:** `POST /api/EsopStatus/GetEsopStatus_New`  
**SP:** `[dbo].[usp_GetEsopStatus_multi_New] @TokenNumber`  
**Returns:** `List<VestedOptionsResult_Multi>` with bonus options segregation

Key fields returned per grant:
- `VestedOptions` — total vested quantity
- `ExercisedOptions` — already exercised
- `ExercisableOptions` = VestedOptions - ExercisedOptions - CancelledOptions
- `ExpiringDate` — when options expire
- `VestingExpiring30` — options expiring in 30 days (via `GetEsopStatusWithExpiry`)
- `isBonus` — whether this is a bonus grant (split logic applies)

**Bonus Split Logic:**
- Items with `isBonus == true` are moved to `VestedOptionsResult_Multi.BonusOptions`
- Matched by `SchemeName`
- Prevents double-counting

**Vesting Detail:**  
**API Call:** `POST /api/EsopStatus/GetExercisableVestings`  
**SP:** `uspGetExercisableVestings @TokenNumber, @SchemeId, @ExerciseOptions`  
**Returns:** `List<ExercisableVestingsResponse>` — vest-wise consumption order (FIFO)

```
Fields: Id, EmployeeVestingOptionsId, ExercisableOptions, ExerciseOptions,
        GrantDate, VestingDate, ExpiryDate
```

#### STEP 3: Tax & Gain Analysis (Pre-Exercise Simulation)

**API Call:** `POST /api/Analysis/GetAnalysisDetailNew`  
**Input:** `List<GetAnalysisOption>` (per grant: TokenNumber, GrantOptionId, NoOfOption, ExercisePrice, MarketPrice)

**API Call:** `POST /api/EsopStatus/GetRecalculateExercises`  
**SP:** `GetExerciseOptionsByExerciseId @Token`

Both compute pre-exercise gain estimates.  
*(See Section 7 for full financial formulas)*

**Tax Simulator:**  
**API Call:** `POST /api/Analysis/GetTaxSimulatorDetails`  
**SP:** `usp_GetTaxSimulatorDetails @PerqValue, @Token`  
**Returns:** `TaxSimulatorDetailsResponse`  
— Shows regime, taxable income, tax payable before exercise is committed.

**API Call:** `POST /api/Analysis/CalculateTaxSimulatorDetails`  
**SP:** `usp_CalculateTaxSimulatorDetails @PerqValue, @OtherIncome, @Token`  
**Returns:** `CalculateTaxSimulatorDetailsResponse`  
— Full calculation with OtherIncome input, tax on ESOP, balance tax, per-month tax installment.

#### STEP 4: Pre-Clearance Check (for Designated Employees)

**API Call:** `POST /api/Analysis/GetAnalysisDetailNew`  
**SP (embedded):** `usp_Check_Preclearance_Applied @Ck_Preclr_Applied, @TokenNumber, @ExerciseId, @ExercisePrice`  
**Input type:** TVP `dbo.udt_Check_Preclearance_AppliedNew`  
**Returns:** `CheckPreclearanceApplied`

```json
{
  "Status": 1,            // 1=allowed, other=blocked
  "StatusDesc": "...",    // descriptive message
  "MaximumOptions": 500,  // max options allowed
  "Remarks": "...",
  "ProceedFurther": true,
  "EnableLink": true
}
```

#### STEP 5: Save Exercise Form (Draft)

**API Call:** `POST /api/Exercise/ExerciseForm`  
**Method:** `SaveEmployeeExercise`  
**Request model:** `EmployeeExerciseNew`

```json
{
  "ExerciseID": 0,              // 0 = new; non-zero = update draft
  "TokenNumber": "M12345",
  "Approval": "S",              // "S" = save draft
  "Schemes": [
    {
      "SchemeId": 12,
      "ExercisePrice": 250.00,
      "OptionsOpted": 100,
      "PerquisiteTax": 15000.00,
      "ExerciseAmount": 25000.00,
      "ExerciseItemId": null,
      "PerquisiteValue": 60000.00
    }
  ],
  "PerquisiteTax": 15000.00,
  "ExerciseAmount": 25000.00,
  "InternetPaymentCharges": 0,
  "isOfferedPricePaid": false,
  "isPerquisiteTaxPaid": false,
  "ExercisePaymentMethod": "Offline",
  "PerquesitePaymentMethod": "Offline",
  "UserName": "M12345",
  "Action": "Save"
}
```

**Internal Processing:**
1. Get current FMV: call `usp_getFMVByDate @date_` — if no FMV record → fallback to `MnMStocks` table latest `CurrentClosePrice`
2. Get employee tax rate: call `sp_getEmpTaxNew @EmpId, @PV` (PV = sum of all PerquisiteValue across schemes)
   - Returns `NewTaxRate` (TaxRate, OldTaxRate, NewTaxMessage)
   - **Default fallback:** if null or rate < 31.2 → use **31.2%**
3. Get exercise price per scheme: query `SchemeMasters.ExercisePrice WHERE SchemeID = @SchemeId`
4. Get existing tax rate if updating: `usp_GetExTaxRate @ExId` — override only if stored rate exists
5. If `ExerciseID == 0` (new):
   - Generate exercise number: `usp_getExerciseNumber` → next exercise serial
   - Create transaction: `usp_CreateExerciseTransaction` → returns `{ExId, ExNo}`
   - For each scheme: `usp_InsertExerciseItem` → returns 8 (scheme not allotted) or 9 (insufficient options)
   - Activate all items: `usp_ActivateExerciseItems @ExerciseId`
6. If `ExerciseID != 0` (update draft):
   - Check saved status: `usp_checkSavedExercise @ExNo` → false = invalid, return error
   - Check exercise date exists: `usp_checkExerciseDateExists @ExerciseId`
   - Set exercise date if missing: `DateTime.UtcNow.AddMinutes(330)` (IST)
7. Handle payment methods: branch Offline vs Online for both Exercise and Perquisite payments
8. On `Approval == "C"` (cancel): call `Usp_CancelExercise @ExId`
9. On `Approval == "D"` (offline payment submitted): 
   - call `Usp_Update_Exer_perq_Status @ExerciseID`
   - notify trust (role 3) via `sp_Notification`
10. On `Approval == "O"` (online payment submitted): call `Usp_Update_Exer_perq_Status @ExerciseID`

**Response:**
```json
{
  "ExerciseID": 456,
  "ExerciseNumber": "MESOP/2024/000123",
  "Message": "Success"
}
```

#### STEP 6: Submit Exercise Form (Commit)

**API Call:** `POST /api/Exercise/SubmitExerciseForm`  
**Method:** `SubmitEmployeeExercise`  
**Request model:** `EmployeeExerciseNew` (same as above, but `Approval = "Q"` or `"I"`)

This is identical to `SaveEmployeeExercise` but for final submission.  
Approval codes used at submission: `"Q"` (quick/immediate), `"I"` (immediate).

#### STEP 7: Online Payment Initiation

For online payment, the employee is redirected to the payment gateway (configured via `SURL`/`FURL`/`SendUrl` in Web.config). The legacy PayU controller (`PaymentGatewayController`) handles the redirect form generation using SP `SP_GetExercisePmtDetails` and records the transaction via `SP_ins_PayTransMapping`. On callback, the exercise record is updated via `AddPaymentGatewayExercise` → `usp_AddPGDetails`. The online payment path then proceeds to `Approval = "O"` (online payment submitted) to trigger `Usp_Update_Exer_perq_Status`.

#### STEP 8: Trust Review & Approval

**API Call (Trust):** `POST /api/Exercise/GetPaymentList` or `GetPaymentListFilters`  
**SP:** `usp_getPaymentListDetails @TokenNumber` or `usp_getPaymentListDetails_FilterNew @TokenNumber, @ToDate, @FromDate, @SeacrhVal, @Status`  

**Lot Management (pre-payment):**
- `GetLots` → `usp_GetLots @pageStart`
- `GetLotDetails` → `usp_getLotDetails @LotId, @pageStart`
- `CreateLot` → `usp_checkLotExists + usp_createLot + usp_deleteLot`
- `CloseLots` → `usp_CloseLot @LotId`

**Trust submits decision:**  
**API Call:** `POST /api/Exercise/SubmitPaymentListStatus`  
**Request:** `SubmitPaymentListStatus_req`

```json
{
  "TokenNumber": "TRUST001",
  "Status": "A",           // A=Approve, R=Reject, E=Acknowledge, O=Re-submit
  "ExercisedStatus": "A",
  "PerquisiteStatus": "A",
  "ExercisedRemarks": "",
  "PerquisiteRemarks": "",
  "ExerciseList": [
    { "EmployeeID": "M12345", "ExerciseRequestID": 456 }
  ]
}
```

**SP:** `usp_SubmitPaymentListStatus @TokenNumber, @EmployeeID, @ExerciseRequestID, @Status, @ExercisedStatus, @PerquisiteStatus, @ExerciseRemarks, @PerquisiteRemarks`  
**Returns:** `List<SubmitPaymentListStatusResponse>` with ID, Message, alertResponse

**On Rejection ("R"):** Also calls `usp_reverseOptions @ExerciseId` — reverses the consumed options back to available pool.

#### STEP 9: SAP Tax Upload

**API Call (Admin):** `POST /api/Exercise/SubmitSAPTaxUpdation`  
**Request:** `List<PendingSAPTaxUpdation>`  

**Internal Flow:**
1. Builds `List<SAPTaxItem>` with currency, date, perquisite value, tax, exercise number
2. POST to SAP via HTTP Basic Auth: `SAPTaxUpdationAPI`
3. On SAP success (sapStatusType == "S"): calls `usp_UpdateSAPTaxUpdation @ExNo`
4. Returns count: `"{n} items pushed to SAP successfully. Pushing of {m} items to SAP failed."`

---

## 5. API Endpoint Reference — Exercise Flow

### ExerciseController (`/api/Exercise/`)

| Endpoint | Method | Roles | SP(s) Called | Purpose |
|---|---|---|---|---|
| `ExerciseForm` | POST | All (1–11) | `usp_getFMVByDate`, `sp_getEmpTaxNew`, `usp_getExerciseNumber`, `usp_CreateExerciseTransaction`, `usp_InsertExerciseItem`, `usp_ActivateExerciseItems`, `usp_checkSavedExercise` | Save/update draft exercise form |
| `SubmitExerciseForm` | POST | All (1–11) | Same as above + `Usp_Update_Exer_perq_Status`, `usp_getPaymentModes`, `usp_RemoveExistingPerquisitePayments`, `Usp_CancelExercise` | Submit exercise form with payment |
| `GetExerciseForm` | POST | All (1–11) | `usp_getPaymentModes`, `Usp_Get_ExerciseID`, `usp_Get_FileName`, `usp_GetExerciseFormsByExerciseID` | Get exercise form details by ID |
| `GetExerciseList` | POST | 3 | `usp_Get_FileName` (per item) | List exercise records for trust |
| `GetPaymentList` | POST | 3 | `usp_getPaymentListDetails @TokenNumber` | Employee's payment list |
| `GetPaymentListFilters` | POST | 3 | `usp_getPaymentListDetails_FilterNew` + `usp_getExercisedSchemes` + `usp_getExercisedOptions` per item | Filtered payment list |
| `SubmitPaymentListStatus` | POST | 3 | `usp_SubmitPaymentListStatus`, `usp_reverseOptions` (on R) | Trust approve/reject/ack exercise |
| `GetPaymentListAcknowledge` | POST | 3 | `usp_getPaymentListDetails_Acknowledge` + per-item SP calls | Acknowledged exercises list |
| `SubmitBankDetails` | POST | All | `usp_SubmitBankDetails @TransactionId, @BankName, @AccountNo, @Branch` | Submit employee bank details |
| `GetPaymentListDetails` | POST | All | `usp_getPaymentDetails @ExerciseNo` | Payment details for specific exercise |
| `GetPaymentGatewayListDetails` | POST | All | `usp_getPaymentDetailsPG @ExerciseNo` | PayU/PG payment details |
| `AddPaymentGatewayExercise` | POST | All | `usp_AddPGDetails @TransactionId`, `usp_getPaymentDetailsPGTrans @TransId` | Record online PG payment |
| `GetPaymentGatewayListDetailsExId` | POST | None | `usp_getPaymentDetailsPGExId` | PG details by exercise ID (**BUG: param mismatch**) |
| `GetLots` | POST | 3 | `usp_GetLots @pageStart`, `usp_LotDeatils`, `usp_IsLotClosable @LotId` | List lots for pay-in generation |
| `GetLotDetails` | POST | 3 | `usp_getLotDetails @LotId, @pageStart`, `usp_getExercisedSchemes @ExerciseId`, `usp_getExercisedOptions @ExerciseId` | Lot details with exercise items |
| `CreateLot` | POST | 3 | `usp_checkLotExists`, `usp_createLot`, `usp_deleteLot` | Create exercise lot |
| `CloseLots` | POST | 3 | `usp_CloseLot @LotId` | Close lot (finalize) |
| `GetExerciseListForLot` | POST | 3 | `usp_getExerciseListForLot @pageStart` | Exercises available for lot |
| `GetPayInList` | POST | 3 | `usp_getPayInList` or `usp_getPayInListNew` | Pay-in list for trust |
| `GetExerciseCertificateDetails` | POST | All | `[dbo].[usp_GetExercisableLapsedCancelled] @Token` (3 result sets) | Exercise certificate data |
| `DownloadApplicationForm` | POST | All | `[dbo].[USP_GetEmployeeInfoWithBeneficiary] @ExerciseID` (4 result sets) | Generate application PDF |
| `GetExerciseGrantOptionsList` | POST | None | `usp_ExercisableGrantList @TokenNumber` | Available options for new exercise |
| `Get_Form_C` | POST | None | (File download) | Download Form-C document |
| `SubmitSAPTaxUpdation` | POST | 1,2,8,9,11 | `usp_UpdateSAPTaxUpdation @ExNo` + external SAP API | Push tax to SAP |
| `GetPendingSAPTaxUpdation` | POST | 1,2,8,9,11 | `usp_GetPendingSAPTaxUpdation @PageNo, @Search` | Pending SAP tax push list |
| `GetCompletedSAPTaxUpdation` | POST | 1,2,8,9,10,11 | `usp_GetCompletedSAPTaxUpdation @PageNo, @Search` | Completed SAP tax pushes |

### EsopStatusController (`/api/EsopStatus/`)

| Endpoint | Method | SP(s) Called | Purpose |
|---|---|---|---|
| `GetAccountStatus` | POST | (LINQ only) | Check demat account validity |
| `GetExerciseSummary` | POST | `usp_GetExerciseSummaryPGNew`, `usp_GetExerciseSummarySchemes`, `usp_GetExerciseFormsByExerciseID`, `usp_GetExerciseDetailsSameExNo` | Employee exercise history |
| `GetEsopStatus` | POST | `usp_GetEsopStatus` (6 result sets) | Full ESOP status dashboard |
| `GetEsopStatusNew` | POST | `usp_GetEsopStatusNew` (6 result sets) | Full ESOP status (new version) |
| `GetEsopStatus_New` | POST | `usp_GetEsopStatus_multi_New` | Multi-grant status with bonus split |
| `GetEsopStatusWithExpiry` | POST | `usp_GetEsopStatus_MultiExpiry` | Status with expiry countdown |
| `GetEsopStatus_Vesting` | POST | `usp_GetEsopStatus_Vesting` | Per-scheme vesting details |
| `GetEsopStatus_VestingNew` | POST | `usp_GetEsopStatus_VestingNew` | Per-scheme vesting (new version) |
| `GetEsopPreClrStatus_New` | POST | `usp_GetEsopStatusPreClr_multi_New` | ESOP status for pre-clearance flow |
| `GetExerciseSummaryByDate` | POST | `usp_GetExerciseSummaryPGNewByDate` | Exercise history filtered by date |
| `GetRecalculateExercises` | POST | `GetExerciseOptionsByExerciseId`, `GetIndividualSchemeExerciseDetails`, `sp_getEmpTaxNew` | Recalculate exercise totals with new FMV |
| `GetExercisableVestings` | POST | `uspGetExercisableVestings` | FIFO vesting consumption for exercise |
| `GetVesingHistory` | POST | (LINQ only) | Full vesting schedule history |
| `DeleteEmployeeExerciseForm` | POST | (LINQ only) | Hard-delete exercise form (admin) |

### AnalysisController (`/api/Analysis/`)

| Endpoint | Method | SP(s) Called | Purpose |
|---|---|---|---|
| `GetTaxSimulatorDetails` | POST | `usp_GetTaxSimulatorDetails @PerqValue, @Token` | Tax simulation preview |
| `CalculateTaxSimulatorDetails` | POST | `usp_CalculateTaxSimulatorDetails @PerqValue, @OtherIncome, @Token` | Full tax calculation with other income |
| `GetAnalysis` | POST | `USP_GET_MarketPriceDetails`, `usp_getFMV` | Analysis view (grant data + FMV) |
| `GetAnalysisDetail` | POST | `sp_getEmpTax @EmpId`, `USP_GET_MarketPriceDetails`, `usp_getFMV`, `usp_Check_Preclearance_Applied` | Per-option gain calculation (legacy) |
| `GetAnalysisDetailNew` | POST | `sp_getEmpTaxNew @EmpId, @PV`, `usp_getFMV`, `usp_Check_Preclearance_Applied` | Per-option gain (current version) |
| `RecalculateExercise` | POST | `USP_GET_FMVDatewiseNew @ExerciseId`, `usp_getFMVByDate @date_`, `usp_RecalculateNewFMV @ExerciseID, @NewFMV` | Recalculate with updated FMV |

### FMVController (`/api/FMV/`)

| Endpoint | Method | SP(s) Called | Purpose |
|---|---|---|---|
| `GetFMV` | POST | `usp_getFMVForDashborad` | Get current FMV for dashboard |
| `GetNSEBSE` | POST | `usp_getNSEBSE` | NSE/BSE price data |
| `InsertFMV` | POST | `USP_Insert_FMVDetails @OpeningPrice, @ClosingPrice, @FMV, @CreatedBy, @Type, @FMVDate` | Admin inserts new FMV record |
| `GetAllFmvList` | POST | `USP_Get_GetAllFmvDetails @StartDate, @EndDate` | FMV history list |

### EmployeeController (`/api/Employee/`)

| Endpoint | Method | SP(s) Called | Purpose |
|---|---|---|---|
| `GetEmployeeInfo` | POST | `USP_GetEmployeeInfoWithBeneficiary @ExerciseID` (4 result sets) | Full exercise form employee data |
| `GetDematExerciseByToken` | POST | (LINQ) | Get demat linked to active exercise |
| `GetDematAccountByToken` | POST | (LINQ) | Get active demat account |
| `UpdateDematDetails` | POST | `uspUpdateDematDetails` | Update/add demat account |
| `GetBeneficiaryDetails` | POST | `uspGetDPPANName @TokenID` | Get DP/PAN for beneficiary |
| `UpdateBeneficiaryDet` | POST | `uspAddBenDematDetails` | Add demat joint-holder details |

### PaymentGatewayController (`/api/PaymentGateway/`) *(Legacy PayU)*

| Endpoint | Method | SP(s) Called | Purpose |
|---|---|---|---|
| `RequestUrl` | POST | `SP_GetExercisePmtDetails @Token, @ExerciseNumber`, `SP_ins_PayTransMapping` | Generate PayU payment form |
| `PaymentRequest` | POST | — | Test/sandbox PayU POST form (dev only) |

---

## 6. Stored Procedure Catalog

### 6.1 Exercise Core SPs

#### `usp_CreateExerciseTransaction`
**Purpose:** Atomically create a new exercise transaction header.  
**Parameters:**
```
@TokenNumber         VARCHAR
@Approval            VARCHAR        -- exercise status code
@ApplicationFormMode BIT
@PerquisiteTax       DECIMAL
@PerquisiteTaxPercent DECIMAL
@ExerciseDate        DATETIME
@CreatedBy           VARCHAR
@CreatedDate         DATETIME
@InternetPaymentCharges DECIMAL
@isOfferedPricePaid  BIT
@isPerquisiteTaxPaid BIT
@MarketPrice         DECIMAL
@OptionsOpted        INT
@ExerciseNumber      VARCHAR        -- generated exercise number
@ExerciseAmount      DECIMAL
```
**Returns:** Single row `ExerciseTransactionResponse { ExId INT, ExNo VARCHAR }`  
**Business logic:** Prevents duplicate exercise entries; wraps in a transaction; generates a unique exercise record in `EmployeeExerciseForms` table.

---

#### `usp_InsertExerciseItem`
**Purpose:** Insert a scheme-level exercise line item.  
**Parameters:**
```
@TokenNumber     VARCHAR
@SchemeId        INT
@ExerciseDate    DATETIME
@ExerciseItemId  INT (nullable — for update)
@ExerciseId      INT
@ExerciseOptions INT         -- options to exercise for this scheme
@PerquisiteTax   DECIMAL
@ExerciseAmount  DECIMAL
@ExercisePrice   DECIMAL
@PerquisiteValue DECIMAL
```
**Returns:** `INT`
- `8` = Scheme not allotted to employee (check `RSUGrantMappings`)
- `9` = Insufficient exercisable options (check `EmployeeVestingOptionsMapping`)
- Other = `ExerciseHistoryID` (success)

**Business logic:**
- Validates employee is enrolled in the scheme
- Validates available exercisable options >= `@ExerciseOptions`
- Deducts options from the employee's vesting balance
- Inserts into `ExerciseHistory` table (scheme-level detail)
- Allocates options FIFO from earliest vesting batches

---

#### `usp_ActivateExerciseItems`
**Purpose:** Mark all exercise items for a given exercise as active/committed.  
**Parameters:** `@ExerciseId INT`  
**Business logic:** Updates `ExerciseHistory.IsActive = true` for all items under the exercise.

---

#### `usp_getExerciseNumber`
**Purpose:** Generate the next sequential exercise number in format `MESOP/YYYY/NNNNNN`.  
**Parameters:** None  
**Returns:** `List<string>` — the next exercise number  

---

#### `usp_checkSavedExercise`
**Purpose:** Validate that a saved exercise's scheme/option allocation is still valid.  
**Parameters:** `@ExNo VARCHAR`  
**Returns:** `bool` — `false` if scheme no longer allotted or insufficient options remain

---

#### `usp_checkExerciseDateExists`
**Purpose:** Check if an exercise date has been set for the given exercise.  
**Parameters:** `@ExerciseId INT`  
**Returns:** `List<bool>`

---

#### `Usp_CancelExercise`
**Purpose:** Cancel an exercise request and reverse all option deductions.  
**Parameters:** `@ExId INT`  
**Business logic:** Reverses option deductions in `EmployeeVestingOptionsMapping`; marks exercise as cancelled.

---

#### `usp_reverseOptions`
**Purpose:** Reverse (return) exercised options to available pool on Trust rejection.  
**Parameters:** `@ExerciseId INT`  
**Business logic:** Called when Trust sets status = "R". Restores option counts so employee can re-exercise.

---

#### `usp_SubmitPaymentListStatus`
**Purpose:** Trust approves/rejects/acknowledges an exercise payment.  
**Parameters:**
```
@TokenNumber         VARCHAR
@EmployeeID          VARCHAR
@ExerciseRequestID   INT
@Status              VARCHAR  -- A/R/E/O
@ExercisedStatus     VARCHAR
@PerquisiteStatus    VARCHAR
@ExerciseRemarks     TEXT
@PerquisiteRemarks   TEXT
```
**Returns:** `List<SubmitPaymentListStatusResponse> { ID, Message, alertResponse }`  
**Business logic:** Updates exercise status; triggers notifications; on "A" updates share transfer pipeline.

---

### 6.2 Lot Management SPs

| SP | Parameters | Purpose |
|---|---|---|
| `usp_GetLots` | `@pageStart` | Paginated lot list |
| `usp_LotDeatils` | None | Total lot count |
| `usp_IsLotClosable` | `@LotId` | Check if lot can be closed |
| `usp_getLotDetails` | `@LotId, @pageStart` | Exercise items in a lot |
| `usp_checkLotExists` | `@LotName, @EmpId, @FromDate, @ToDate` | Prevent duplicate lots |
| `usp_createLot` | `@ExerciseId, @LotId, @EmpId` | Assign exercise to lot |
| `usp_deleteLot` | `@LotId` | Delete lot (rollback on all failures) |
| `usp_CloseLot` | `@LotId` | Close/finalize a lot |
| `usp_getExerciseListForLot` | `@pageStart` | Exercises eligible for lot assignment |
| `usp_getPayInList` | `@PaymentType, @BankType, @EmployeeType, @pageStart, @LotId` | Pay-in list for cheque processing |
| `usp_getPayInListNew` | `@BankType, @EmployeeType, @pageStart, @LotId` | Updated pay-in list |

---

### 6.3 Status/Query SPs

| SP | Parameters | Returns | Purpose |
|---|---|---|---|
| `usp_GetEsopStatus` | `@TokenNumber` | 6 result sets | Complete ESOP status |
| `usp_GetEsopStatusNew` | `@TokenNumber` | 6 result sets | Updated status version |
| `usp_GetEsopStatus_multi_New` | `@TokenNumber` | `VestedOptionsResult_Multi[]` + 1 unused result | Multi-grant status |
| `usp_GetEsopStatus_MultiExpiry` | `@TokenNumber` | `VestedOptionsResult_MultiExpiry[]` | Status with expiry |
| `usp_GetEsopStatus_Vesting` | `@TokenNumber, @SchemeID` | `VestedOptionsResults[]` | Per-scheme vesting |
| `usp_GetEsopStatus_VestingNew` | `@TokenNumber, @SchemeID` | `VestedOptionsResults[]` | Per-scheme vesting (new) |
| `usp_GetEsopStatusPreClr_multi_New` | `@TokenNumber, @TransactionId` | `VestedOptionsResult_Multi[]` | Pre-clearance status |
| `usp_GetExerciseSummaryPGNew` | `@TokenNumber` | `EmployeeExerciseFormNew[]` | Exercise history (active PG) |
| `usp_GetExerciseSummaryPGNewByDate` | `@TokenNumber, @StartDate, @EndDate` | `EmployeeExerciseFormNew[]` | Date-filtered history |
| `usp_GetExerciseSummarySchemes` | `@ExerciseId` | `SchemeItem[]` | Scheme details per exercise |
| `usp_GetExerciseDetailsSameExNo` | `@ExNo` | `EEF_EH_Combined[]` | Deduplication for multi-scheme exercises |
| `usp_GetExerciseFormsByExerciseID` | `@ExerciseID` | `ExerciseFormMappingBindingModel[]` | Attached documents for exercise |
| `usp_Get_FileName` | `@ExerciseID` | `FileNamesList[]` | Uploaded file list for exercise |
| `Usp_Get_ExerciseID` | `@ExerciseID` | `getexerciseid[]` | Exercise header details |
| `usp_getPaymentModes` | `@ExerciseId` | `PaymentMode[]` | Payment modes selected |
| `uspGetExercisableVestings` | `@TokenNumber, @SchemeId, @ExerciseOptions` | `ExercisableVestingsResponse[]` | FIFO vesting batches |
| `GetExerciseOptionsByExerciseId` | `@Token` | `ExerciseOptionsByExerciseId[]` | Exercise options for recalculation |
| `GetIndividualSchemeExerciseDetails` | `@ExerciseNo` | `IndividualSchemeExerciseDetails[]` | Scheme details for recalculation |
| `[dbo].[usp_GetExercisableLapsedCancelled]` | `@Token` | 3 result sets | Exercise certificate data |
| `[dbo].[USP_GetEmployeeInfoWithBeneficiary]` | `@ExerciseID` | 4 result sets | Full exercise form data |
| `usp_ExercisableGrantList` | `@TokenNumber` | `ExercisableGrantOptionsList[]` | Available grants for new exercise |

---

### 6.4 Payment SPs

| SP | Parameters | Purpose |
|---|---|---|
| `usp_Update_PaymentMethod` | `@IFSCCode, @InstrumentNumber, @IsActive, @ModifiedBy, @ModifiedDate, @ExerciseID, @Status, @ChequeDate, @BankName, @Branch, @AccountNo, @TypeAcc, @Mode, @ChequeImage, @InstrumentType, @AmountInWords, @Amount, @IsHDFC, @isUTR` | Insert/update cheque/instrument payment |
| `Usp_Update_Exer_perq_Status` | `@ExerciseID` | Update exercise + perquisite payment status |
| `usp_RemoveExistingPerquisitePayments` | `@ExerciseID` | Delete old perquisite payment records |
| `usp_getPaymentListDetails` | `@TokenNumber` | Employee payment list |
| `usp_getPaymentListDetails_FilterNew` | `@TokenNumber, @ToDate, @FromDate, @SeacrhVal, @Status` | Filtered payment list |
| `usp_getPaymentListDetails_Acknowledge` | `@TokenNumber, @Status` | Acknowledged exercise list |
| `usp_getPaymentDetails` | `@ExerciseNo` | Payment details for exercise |
| `usp_getPaymentDetailsPG` | `@ExerciseNo` | Online PG details by exercise number |
| `usp_getPaymentDetailsPGTrans` | `@TransId` | PG details by transaction ID |
| `usp_AddPGDetails` | `@TransactionId` | Record new PG transaction |
| `usp_SubmitBankDetails` | `@TransactionId, @BankName, @AccountNo, @Branch` | Submit bank details for online payment |
| `SP_GetExercisePmtDetails` | `@Token, @ExerciseNumber` | PayU: fetch payment details |
| `SP_ins_PayTransMapping` | `@ExerciseNumber, @TransactionId, @CreatedBy, @Amount, @RequestHash, @ExpectedResponsehashStr` | PayU: record transaction mapping |
| `usp_UpdateSAPTaxUpdation` | `@ExNo` | Mark SAP tax as pushed |
| `usp_GetPendingSAPTaxUpdation` | `@PageNo, @Search` | SAP push pending list |
| `usp_GetCompletedSAPTaxUpdation` | `@PageNo, @Search` | SAP push completed list |
| `sp_Notification` | `@Notification, @Type, @ForSpecficDate, @ForUser, @ForRole, @ForAll, @IsViewed` | Insert DB notification |

---

### 6.5 FMV/Market Price SPs

| SP | Parameters | Returns | Purpose |
|---|---|---|---|
| `USP_GET_MarketPrice` | None | `DECIMAL` | Latest stock market price |
| `USP_GET_MarketPriceDetails` | None | `AnalysisModel` (IsCurrentDateAvl, FMVDate, MarketPrice) | Market price with date flag |
| `USP_GET_FMVDatewiseNew` | `@ExerciseId` | `AnalysisModel` | FMV as of exercise date |
| `usp_getFMV` | None | `ValueForFMVR` or `ValueForFMVRNew` | Current FMV (with last-working-day flag) |
| `usp_getFMVByDate` | `@date_` | `ValueForFMVR` | FMV for a specific date |
| `usp_getFMVForDashborad` | None | `ValueForFMVR` | Dashboard FMV |
| `usp_getNSEBSE` | None | `ValueForNSEBSE` | NSE + BSE prices |
| `USP_Insert_FMVDetails` | `@OpeningPrice, @ClosingPrice, @FMV, @CreatedBy, @Type, @FMVDate` | — | Insert new FMV |
| `USP_Get_GetAllFmvDetails` | `@StartDate, @EndDate` | `GetAllFmvList[]` | FMV history |
| `usp_RecalculateNewFMV` | `@ExerciseID, @NewFMV` | `RecalculateSchemes[]` | Recalculate exercise with new FMV |

---

### 6.6 Tax SPs

| SP | Parameters | Returns | Purpose |
|---|---|---|---|
| `sp_getEmpTax` | `@EmpId` | `List<double>` | Legacy: employee flat tax rate |
| `sp_getEmpTaxNew` | `@EmpId, @PV` (total perquisite value) | `NewTaxRate { TaxRate, OldTaxRate, NewTaxMessage }` | Current: tax rate with regime-aware calculation |
| `usp_GetExTaxRate` | `@ExId` | `DECIMAL?` | Tax rate stored with a saved exercise |
| `usp_GetTaxSimulatorDetails` | `@PerqValue, @Token` | `TaxSimulatorDetailsResponse` | Tax simulation preview |
| `usp_CalculateTaxSimulatorDetails` | `@PerqValue, @OtherIncome, @Token` | `CalculateTaxSimulatorDetailsResponse` | Full tax calculation |
| `usp_Check_Preclearance_Applied` | TVP `@Ck_Preclr_Applied`, `@TokenNumber`, `@ExerciseId`, `@ExercisePrice` | `CheckPreclearanceApplied` | Pre-clearance check for designated employees |

---

## 7. Financial Calculations (Detailed)

### 7.1 FMV Determination (Priority Chain)

```
Priority 1: usp_getFMVByDate(@date_)
  → Returns FMV stored for that specific date in FMVDetails table
  → FMV = (OpeningPrice + ClosingPrice) / 2  [stored during InsertFMV]
  → If LastWorkingMarketClosing = true → use previous working day FMV

Priority 2: USP_GET_MarketPriceDetails
  → Returns latest market price with IsCurrentDateAvl flag

Priority 3: MnMStocks table
  → SELECT TOP 1 CurrentClosePrice FROM MnMStocks ORDER BY Date DESC
```

**FMV Insert Formula:**
```
FMV = (OpeningPrice + ClosingPrice) / 2
```

**`LastWorkingMarketClosing` flag:**
- `true` → Today's FMV not yet available; showing previous working day's closing
- `false` → Today's FMV is current and accurate
- When `true`: `IsCurrentDateAvl = false` in response

---

### 7.2 Perquisite Value Calculation

This is the **taxable gain at time of exercise** (income from perquisite benefit):

$$\text{SellingPrice (SPT)} = \text{Round}(\text{OptionsOpted} \times \text{FMV},\ 0,\ \text{AwayFromZero})$$

$$\text{BuyingPrice (BPT)} = \text{Round}(\text{ExercisePrice} \times \text{OptionsOpted},\ 0,\ \text{AwayFromZero})$$

$$\boxed{\text{PerquisiteValue} = \text{SPT} - \text{BPT}}$$

**Where:**
- `OptionsOpted` = number of options being exercised
- `FMV` = Fair Market Value at date of exercise
- `ExercisePrice` = predetermined exercise (strike) price from `SchemeMasters.ExercisePrice`

**Example:**
```
FMV           = ₹650.00
ExercisePrice = ₹250.00
OptionsOpted  = 100

SPT = Round(100 × 650, 0) = ₹65,000
BPT = Round(250 × 100, 0) = ₹25,000
PerquisiteValue = ₹65,000 - ₹25,000 = ₹40,000
```

---

### 7.3 Tax Rate Determination

**Current system uses `sp_getEmpTaxNew`:**

```csharp
TotalPerquisiteValue = Schemes.Sum(s => s.PerquisiteValue)
NewTaxRate result = sp_getEmpTaxNew(@EmpId = TokenNumber, @PV = TotalPerquisiteValue)
```

**Tax rate selection logic:**
```csharp
if (result != null && result.TaxRate >= 31.2)
    taxrate = result.TaxRate      // DB-computed rate (regime-aware, slab-aware)
else
    taxrate = 31.2                // DEFAULT FLOOR: 31.2% (base rate)
```

**Legacy tax slabs (commented out in code — preserved for reference):**
```
Income < ₹50,00,000        → taxrate = 31.2%   (30% + 4% cess)
₹50,00,000 – ₹1,00,00,000 → taxrate = 34.32%  (30% + 10% surcharge + 4% cess)
Income > ₹1,00,00,000      → taxrate = 35.88%  (30% + 15% surcharge + 4% cess = 30 × 1.15 × 1.04)
```

**Income aggregation (legacy pattern — still used in `GetAnalysisDetail`):**
```
EmpIncome = Employee.EmpIncome (from EmployeeMasters)
TotalIncome = EmpIncome + PerquisiteValue
→ Apply slab on TotalIncome to determine taxrate
```

---

### 7.4 Perquisite Tax Calculation

$$\boxed{\text{PerquisiteTax} = \text{Round}\!\left(\frac{\text{PerquisiteValue} \times \text{taxrate}}{100},\ 0,\ \text{AwayFromZero}\right)}$$

**Example:**
```
PerquisiteValue = ₹40,000
taxrate         = 31.2%
PerquisiteTax   = Round(40,000 × 31.2 / 100, 0) = Round(12,480, 0) = ₹12,480
```

---

### 7.5 Exercise Amount (Offered Price)

$$\boxed{\text{ExerciseAmount} = \text{ExercisePrice} \times \text{OptionsOpted}}$$

This is the amount the employee must pay to buy the shares.

**Example:**
```
ExercisePrice = ₹250
OptionsOpted  = 100
ExerciseAmount = ₹25,000
```

---

### 7.6 Net Profit Calculation

$$\text{Expense} = \text{ExerciseAmount} + \text{PerquisiteTax}$$

$$\boxed{\text{NetProfit} = \text{Round}(\text{SPT} - \text{Expense},\ 0,\ \text{AwayFromZero})}$$

**Example:**
```
SPT           = ₹65,000
ExerciseAmount = ₹25,000
PerquisiteTax = ₹12,480
Expense       = ₹25,000 + ₹12,480 = ₹37,480
NetProfit     = ₹65,000 - ₹37,480 = ₹27,520
```

---

### 7.7 Total Amount (Multi-Scheme Exercise)

When exercising across multiple schemes simultaneously:

$$\text{TotalExerciseAmount} = \sum_{i} (\text{ExercisePrice}_i \times \text{OptionsOpted}_i)$$

$$\text{TotalPerquisiteValue} = \sum_{i} \text{PerquisiteValue}_i$$

$$\text{TotalPerquisiteTax} = \text{Round}\!\left(\frac{\text{TotalPerquisiteValue} \times \text{taxrate}}{100},\ 0,\ \text{AwayFromZero}\right)$$

$$\boxed{\text{TotalAmount} = \text{TotalExerciseAmount} + \text{TotalPerquisiteTax}}$$

**Critical note:** The tax rate is computed on the TOTAL perquisite value (aggregated across all schemes), NOT scheme-by-scheme. This is because tax slabs are applied on total income.

---

### 7.8 SAP Payload Formatting

For SAP integration, values are formatted as:
```
esop_adj   = String.Format("{0:0.00}", PerquisiteTax)    -- 2 decimal places
perq_value = String.Format("{0:0.00}", PerquisiteValue)  -- 2 decimal places
```

---

### 7.9 Internet Payment Charges

Stored in `EmployeeExerciseForms.InternetPaymentCharges`  
Added to total payable amount when online payment is used.  
Currently set to `0` or a nominal flat fee per transaction.

---

## 8. Tax Simulation Logic (Deep Analysis)

### 8.1 Pre-Exercise Tax Simulation Flow

The system provides TWO separate APIs for tax simulation before the employee commits to exercising.

#### API 1: `GetTaxSimulatorDetails`
**SP:** `usp_GetTaxSimulatorDetails @PerqValue, @Token`

**Input:** Employee token + perquisite value (user-entered or calculated)  
**Output:** `TaxSimulatorDetailsResponse`

```json
{
  "RegimeSelected": "New",        // "New" or "Old" tax regime
  "TaxableIncomeBeforeESOP": 800000,
  "ESOPPerquisiteValue": 40000,
  "TotalTaxableIncome": 840000,
  "TaxPayable": 262080,
  "TaxDeductedSoFar": 240000,
  "TaxRate": 31.2,
  "OldTaxRate": null,
  "TaxChange": null
}
```

**Business rules in SP (inferred from response fields):**
- Retrieves employee's declared income from payroll data
- Determines tax regime (Old vs New) — stored per employee or default to New
- Computes tax on (existing taxable income + ESOP perquisite value)
- `TaxRate` = effective marginal rate at total income level
- `TaxDeductedSoFar` = TDS already deducted for the financial year
- If old regime applied previously → `OldTaxRate` shows previous rate, `TaxChange` shows message

#### API 2: `CalculateTaxSimulatorDetails`
**SP:** `usp_CalculateTaxSimulatorDetails @PerqValue, @OtherIncome, @Token`

**Additional field:** `@OtherIncome` (user-entered — allows simulation with custom income)  
**Output:** `CalculateTaxSimulatorDetailsResponse` (superset of above)

```json
{
  "RegimeSelected": "New",
  "TaxableIncomeBeforeESOP": 800000,
  "ESOPPerquisiteValue": 40000,
  "TotalTaxableIncome": 840000,
  "TaxPayable": 262080,
  "TaxDeductedSoFar": 240000,
  "TaxRate": 31.2,
  "OldTaxRate": null,
  "TaxChange": null,
  "TaxOnESOP": 12480,             // Tax attributable to ESOP alone
  "BalanceTax": 22080,            // TaxPayable - TaxDeductedSoFar
  "PerMonthTaxPayable": 5520,     // BalanceTax / remaining months in FY
  "OtherIncome": 0                // User-entered other income
}
```

---

### 8.2 Tax Rate SP Logic (`sp_getEmpTaxNew`)

**Input:** `@EmpId VARCHAR, @PV DECIMAL (TotalPerquisiteValue)`  
**Returns:** `NewTaxRate { TaxRate FLOAT, OldTaxRate FLOAT, NewTaxMessage VARCHAR }`

**Inferred DB Logic:**
1. Fetch employee record from `EmployeeMasters` → get `EmpIncome`, `TaxGroup`
2. Look up `TaxGroup` in `TaxGroup` table → get tax configuration (old/new regime, slab rates)
3. Add `@PV` to existing income
4. Apply tax slab calculation per regime
5. Compute effective marginal rate = `TaxPayable / TotalIncome × 100` (or direct slab lookup)
6. If rate has changed from stored rate → populate `OldTaxRate` and `NewTaxMessage`
7. Return result; if TaxRate < 31.2 → callers override with floor of 31.2

**Tax Rate Floor Enforcement (hardcoded in C#):**
```csharp
double taxrate = 31.2; // default
if (newtaxrate != null && newtaxrate.TaxRate >= 31.2)
    taxrate = newtaxrate.TaxRate ?? 31.2;
// else taxrate stays at 31.2 (minimum tax rate)
```

This ensures that even if a calculated rate is lower (due to exemptions), the system uses at minimum 31.2%.

---

### 8.3 Tax Scenarios

| Scenario | Tax Rate Used | Logic Path |
|---|---|---|
| SP returns null | 31.2% | Default floor |
| SP returns rate < 31.2% | 31.2% | Floor override |
| SP returns rate ≥ 31.2% | SP rate | Regime/slab based |
| Saving exercise (not final) | `usp_GetExTaxRate @ExId` → then same rules | Stored tax rate |
| High income (>10 lakh) | 34.32%+ | Surcharge slab in SP |
| NRI employee | 0% (commented out) | Was planned, not active |

---

### 8.4 Legacy Tax Calculation (Commented Out — Reference Only)

```csharp
// Old inline calculation (no longer used — replaced by sp_getEmpTaxNew)
decimal income = (OptionsOpted * MP) - (ExercisePrice * OptionsOpted);
decimal taxper;
if (income + EmpIncome < 5000000)
    taxper = 31.2m;
else if (income + EmpIncome < 10000000)
    taxper = 34.32m;
else
    taxper = 35.88m;
decimal PerquisiteTax = (income * taxper) / 100;
```

**Old slab breakdown:**
- Below ₹50L: 30% + 4% cess = **31.2%**
- ₹50L–₹1Cr: 30% × 110% surcharge × 104% cess = **34.32%**
- Above ₹1Cr: 30% × 115% surcharge × 104% cess = **35.88%**

---

### 8.5 Tax Rate Change Notification

The `NewTaxRate` model supports communicating rate changes to the employee:

```json
{
  "TaxRate": 34.32,
  "OldTaxRate": 31.2,     // if changed
  "NewTaxMessage": "Your tax rate has changed from 31.2% to 34.32% due to income crossing ₹50L threshold."
}
```

When `OldTaxRate != null`:
- `AnalysisNetGainNew.TaxRateChange = true`
- `AnalysisNetGainNew.TaxChangeMessage = NewTaxMessage`
- Frontend should display a warning to the employee

---

## 9. FMV (Fair Market Value) System

### 9.1 FMV Sources (Priority Order)

```
1. FMVDetails table (date-specific entry by admin)
   → Inserted via POST /api/FMV/InsertFMV
   → Formula: FMV = (OpeningPrice + ClosingPrice) / 2
   → Source: NSE/BSE official data

2. StockData/MnMStock tables
   → Aggregated from market data feed
   → Used as fallback when FMVDetails has no entry for target date

3. StockDataN table
   → Alternative market data table
```

### 9.2 Last Working Day Logic

When FMV is not available for today (weekend, holiday):
- `LastWorkingMarketClosing = true` → use previous day's FMV
- `IsCurrentDateAvl = false` → notify UI that FMV is from previous working day
- `LastFMV` field available in `ValueForFMVR` for the fallback value

### 9.3 FMV for Exercise Date

When recalculating an existing exercise with new FMV:
```
SP: USP_GET_FMVDatewiseNew @ExerciseId
→ Returns FMVDate and MarketPrice as of the exercise's original date

SP: usp_getFMVByDate @date_
→ Gets FMV for that specific date with LastWorkingMarketClosing flag

SP: usp_RecalculateNewFMV @ExerciseID, @NewFMV
→ Recomputes all scheme-level calculations with new FMV
→ Returns updated: ExerciseAmount, PerquisiteValue, PerquesiteTax, 
                    OptionPrice, NetProfit, Tax per scheme
```

---

## 10. Payment Gateway Integration

### 10.1 PayU (Legacy — Deprecated, Code Still Present)

**Status:** Commented out / not active in production  
**Configuration:**
```
Merchant Key: tXjTgO
Salt: QYcSzlbk
Payment URL: https://test.payu.in/_payment
Verify URL: https://test.payu.in/merchant/postservice.php?form=2
```

**Hash:** `SHA512(Key + "|" + txnid + "|" + amount + "|" + productinfo + "|" + firstname + "|" + email + "|||||||||||" + Salt)`

**Reverse Hash (for response verification):** `SHA512(Salt + "|" + status + "|||||||||||" + email + "|" + firstname + "|" + productinfo + "|" + String.Format("{0:0.00}", amount) + "|" + txnid + "|" + Key)`

---

### 10.2 Payment Tracking Flow

```
1. Employee initiates payment → PaymentGateway/RequestUrl
   → SP_ins_PayTransMapping records: ExerciseNumber, TransactionId, Amount, RequestHash
   → Returns HTML form that auto-submits to payment gateway URL

2. Payment processor redirects to success/failure URL
   → Response page calls AddPaymentGatewayExercise to record confirmation

3. On success: usp_AddPGDetails @TransactionId records confirmation
   → AddPaymentGatewayExercise called with TransactionId

4. Employee submits bank details: SubmitBankDetails
   → usp_SubmitBankDetails records NEFT/bank details

5. Trust reviews via GetPaymentGatewayListDetails
   → usp_getPaymentDetailsPG @ExerciseNo

6. Trust approves via SubmitPaymentListStatus
```

---

## 11. Request/Response Model Reference

### 11.1 Core Exercise Models

#### `EmployeeExerciseNew` (Primary Exercise Request)
```csharp
ExerciseID              int            // 0=new, non-zero=update
TokenNumber             string         // Employee token ID [RegEx validated]
Approval                string         // Status code (S/Q/I/D/C/O/P) [RegEx validated]
Schemes                 List<SchemeItem>  // Per-scheme details
PerquisiteTax           decimal        // Total perquisite tax
ExerciseAmount          decimal        // Total exercise amount
InternetPaymentCharges  decimal        // Online payment surcharge
isOfferedPricePaid      bool?
isPerquisiteTaxPaid     bool?
ExercisePaymentMethod   string         // "Offline" / "Online" [RegEx validated]
PerquesitePaymentMethod string         // "Offline" / "Online" [RegEx validated]
ExerciseChequePaymentLog  List<ChequePaymentLog>
PerquisiteChequePaymentLog List<ChequePaymentLog>
ExerciseOnlinePaymentLog  OnlinePaymentLog
onlinePaymentLog          OnlinePaymentLog
UserName                string         // [RegEx validated]
Action                  string         // "Save" / "Submit" [RegEx validated]
```

#### `SchemeItem` (Per-Scheme Details)
```csharp
SchemeId       int
ExercisePrice  decimal?
OptionsOpted   int
PerquisiteTax  decimal
ExerciseAmount decimal
ExerciseItemId int?          // null for new, existing ID for update
PerquisiteValue decimal?
```

#### `ExerciseNowResponse`
```csharp
ExerciseID     int
ExerciseNumber string
Message        string
```

#### `EmployeeExerciseFormNew` (Exercise History Item)
```csharp
ID                       int
TokenNumber              string
ExerciseNumber           string
ExerciseDate             DateTime?
MarketPrice              decimal?
OfferedPrice             decimal?
PerquisiteTax            decimal?
PerquisiteTaxPercent     decimal?
ExerciseAmount           decimal?
OptionsOpted             int            // Sum of all scheme OptionsOpted
Approval                 string
ExercisePaymentMethod    string
PerquesitePaymentMethod  string
isOfferedPricePaid       bool?
isPerquisiteTaxPaid      bool?
InternetPaymentCharges   decimal?
CreatedBy                string
CreatedDate              DateTime?
ModifiedBy               string
ModifiedDate             DateTime?
ApprovedBy               string
ApprovedDate             DateTime?
Remarks                  string
IsActive                 bool
ShareTransferDate        DateTime?
PaymentDate              DateTime?
ShareValuation           decimal?
schemeItems              List<SchemeItem>
FileNamesList            List<ExerciseFormMappingBindingModel>
```

### 11.2 Status/ESOP Models

#### `EsopStatus` (Full ESOP Dashboard)
```csharp
schemeMasters           List<SchemeMaster>
schemeVestingMappings   List<SchemeVestingMapping>
employeeExerciseForms   List<_EmployeeExerciseForm>    // with FileNamesList + exercisePayments
rsuGrantMappings        List<RSUGrantMapping>
VestedOptionsResult     List<VestedOptionsResults>
```

#### `VestedOptionsResult_Multi` (Current Status)
```csharp
// Fields include (inferred from usage):
SchemeName        string
GrantDate         DateTime
AllocationDate    DateTime
VestedOptions     int
ExercisedOptions  int
ExercisableOptions int
isBonus           bool
ExpiringDate      DateTime?      // (MultiExpiry version)
VestingExpiring30 int?           // (MultiExpiry version)
BonusOptions      IEnumerable<BonusOptions_Multi>
```

### 11.3 Analysis/Tax Models

#### `AnalysisNetGainNew` (Per-Option Gain)
```csharp
GrantOptionId        string
ExerciseAmount       decimal       // ExercisePrice × NoOfOption
GainPreTax           decimal       // (not computed; left as 0)
Tax                  decimal       // taxper (rate, not amount)
PerquesiteTax        decimal       // Round(PerquisiteValue × taxper / 100, 0)
OptionPrice          decimal       // BPT (exercise amount)
NetProfit            decimal       // Round(SPT - Expense, 0)
Expense              decimal       // OptionPrice + PerquisiteTax
PerquisiteValue      decimal       // SPT - BPT
UserName             string
IsCurrentDateAvl     bool
FMVDate              DateTime?
MarketPrice          decimal       // FMV used
LastWorkingMarketClosing bool?
TaxRateChange        bool?
TaxChangeMessage     string
PreClearanceStatus   CheckPreclearanceApplied
```

#### `TaxSimulatorDetailsResponse`
```csharp
RegimeSelected            string     // "New" or "Old"
TaxableIncomeBeforeESOP   double?
ESOPPerquisiteValue       double?
TotalTaxableIncome        double?
TaxPayable                double?
TaxDeductedSoFar          double?
TaxRate                   double?
OldTaxRate                double?
TaxChange                 string
```

#### `CalculateTaxSimulatorDetailsResponse` (Extended)
```csharp
// All fields from TaxSimulatorDetailsResponse PLUS:
TaxOnESOP            double?    // Tax attributable to ESOP perquisite only
BalanceTax           double?    // TaxPayable - TaxDeductedSoFar
PerMonthTaxPayable   double?    // BalanceTax / remaining months in financial year
OtherIncome          double?
```

---

## 12. Status Code Dictionary

### Exercise Approval Status (string, stored in `EmployeeExerciseForms.Approval`)

| Code | Name | Who Sets | Meaning |
|---|---|---|---|
| `"S"` | Saved | Employee | Draft saved, payment not yet submitted |
| `"Q"` | Quick | Employee | Immediate exercise request submitted |
| `"I"` | Immediate | Employee | Immediate exercise (same as Q, older code) |
| `"D"` | Payment Submitted | Employee | Offline payment details (cheque) submitted |
| `"O"` | Re-Submit Requested | Trust | Trust found discrepancy, employee must re-submit |
| `"C"` | Cancelled | Employee/Admin | Exercise cancelled, options reversed |
| `"E"` | Acknowledged | Trust | Trust acknowledged receipt of physical payment |
| `"A"` | Approved | Trust | Exercise fully approved, shares to be transferred |
| `"R"` | Rejected | Trust | Exercise rejected, options reversed via `usp_reverseOptions` |
| `"P"` | Transfer Delay | System | COVID/force-majeure transfer delay acknowledged |

### Exercise Status Flow Diagram

```
[Employee]              [System]                [Trust]
    │
    ├──Save Draft───────────────────────────────► "S" (Saved)
    │
    ├──Submit (Offline)──────────────────────────► "Q"/"I" (Submitted)
    │
    ├──Submit Payment────────────────────────────► "D" (Payment Submitted)
    │                                                     │
    │                                              ┌──────▼──────┐
    │                                              │ Trust Review │
    │                                              └──────┬───────┘
    │                                                     │
    │                                        ┌────────────┼────────────┐
    │                                        ▼            ▼            ▼
    │                                       "E"          "O"          "R"
    │                                   Acknowledged  Discrepancy  Rejected
    │                                       │            │            │
    │                                       │       [Employee        │
    │                                       │       Re-submits]       │
    │                                       ▼            ▼            ▼
    │                                      "A"         "D"    [Options
    │                                   Approved    (Retry)   Reversed]
    │                                       │
    │                                 [Share Transfer]
    │                                       │
    │                               [SAP Tax Upload]
```

### SP Return Codes (`usp_InsertExerciseItem`)

| Value | Meaning |
|---|---|
| `8` | Scheme not allotted to employee in `RSUGrantMappings` |
| `9` | Insufficient exercisable options in `EmployeeVestingOptionsMapping` |
| Other (positive) | `ExerciseHistoryID` — success |

---

## 13. Notification & Alert System

### 13.1 DB Notification (`sp_Notification`)

Called via `notify()` helper in ExerciseController and FMVController:
```sql
sp_Notification 
  @Notification VARCHAR,    -- message text
  @Type         VARCHAR,    -- notification type code
  @ForSpecficDate DATETIME,
  @ForUser      INT,        -- specific user ID (0 = any)
  @ForRole      INT,        -- specific role ID (0 = any)
  @ForAll       BIT,        -- true = broadcast to all
  @IsViewed     BIT
```

**Notification Types:**

| Trigger | Type | Message Pattern | Recipient |
|---|---|---|---|
| FMV inserted | `"FMV"` | `"Today's FMV: {value}!!"` | All (`ForAll=true`) |
| Offline payment submitted (`"D"`) | `"D"` | `"{EmpName} has submitted offline payment for {ExNo}!!"` | Trust Role 3 |
| Payment acknowledged (`"E"`) | `"E"` | `"Trust has acknowledged payment for {ExNo}!!"` | Employee (by ID) |
| Payment rejected (`"R"`) | `"R"` | `"Trust has rejected payment for {ExNo}. Reason: {Remarks}!!"` | Employee (by ID) |
| Online discrepancy (`"O"`) | `"O"` | `"Please re-submit. Trust rejected payment for {ExNo}. Reason: {Remarks}!!"` | Employee (by ID) |
| Exercise approved (`"A"`) | `"A"` | `"Trust has approved payment for {ExNo}!!"` | Employee (by ID) |

### 13.2 Alert System (`ESOP.Helper.Alerts`)

**`SendAlert(exerciseID, alertType)`** — email/SMS alert based on alert template

| Trigger | Alert Type | Purpose |
|---|---|---|
| `Status == "E"` | `"ShareTransferE"` | Acknowledgement email to employee |
| `Status == "R"` | `"ShareTransferR"` | Rejection email to employee |
| `Status == "O"` | `"ShareTransferO"` | Discrepancy/re-submit email |
| `Status == "A"` | `"ShareTransferA"` | Approval email to employee |
| `Approval == "P"` | `"CovidTransferDelay"` | Force-majeure delay notification |
| Demat DP updated | `"DPUpdate"` | Pre-clearance update for designated employees |

**`SendDefaultAlert(tokenNumber, alertType)`** — alert by token (no exercise ID needed)

### 13.3 MRise Notifications (Commented Out)

Azure Service Bus notification to employee's M-RISE app:
```
MESOP Pending Payment Complete → Approval == "D"
MESOP Application Form In Order → Status == "E"  
MESOP Application Form Discrepancy → Status == "O"
```
Uses `MriseAuth.GetServiceResponse(tokenNumber, exerciseId, identifier, content)`  
Only triggered for M&M employees (`mRiseDetResponse.isMnM == true`)

---

## 14. SAP Integration

### 14.1 SAP Tax Upload Flow

After an exercise is approved and share transfer is complete:

```
1. Admin views: GET /api/Exercise/GetPendingSAPTaxUpdation
   SP: usp_GetPendingSAPTaxUpdation @PageNo, @Search
   → Returns exercises approved but tax not yet pushed to SAP

2. Admin selects exercises and submits:
   POST /api/Exercise/SubmitSAPTaxUpdation
   Body: List<PendingSAPTaxUpdation> {
     Name, TokenNumber, Entity, ExerciseNumber,
     ExerciseAmount, PerquisiteValue, PerquisiteTax, ExerciseDate
   }

3. API builds SAP payload:
   List<SAPTaxItem> {
     currency = "INR",
     date1 = indianTime.ToString("yyyyMMdd"),
     esop_adj = "{PerquisiteTax:0.00}",
     esop_emp_name = Name,
     esop_vol_tax = "",          // voluntary tax (blank)
     pernr = TokenNumber,        // SAP personnel number
     perq_value = "{PerquisiteValue:0.00}",
     exercise_num = ExerciseNumber,
     exercise_date = ExerciseDate.ToString("yyyyMMdd")
   }

4. POST to SAP API with Basic Auth
   URL: http://rq2mitcapcs.corp.mahindra.com:8001/sap/bc/zzhr_mesop_tax?sap-client=500&saml2=disabled
   Header: Authorization: Basic base64(username:password)

5. SAP returns List<SAPTaxItemResponse>
   sapStatusType == "S" → success → call usp_UpdateSAPTaxUpdation @ExNo
   sapStatusType != "S" → failure → increment fcount

6. Return: "{scount} items pushed to SAP. {fcount} items failed."
```

### 14.2 SAP Allocation Letter

```
GET https://qaapps.mahindra.com/sap/opu/odata/sap/ZHR_SF_PAYROLL_NEW_SRV/ES_ESOP(User='_Input_',Date='')/NAV_GET_ESOP_RECS?sap-client=100
```
Used for Form-A generation / allocation letter (separate feature).

---

## 15. Key Validations & Business Rules

### 15.1 Demat Account Validation
Before exercise, employee MUST have:
- `DematAccountDetails.DematAccountType` ≠ null
- `DematAccountDetails.DepositoryID` ≠ null
- `DematAccountDetails.DepositoryParticipantsName` ≠ null
- `DematAccountDetails.DPIDNo` ≠ null
- `DematAccountDetails.ClientID` ≠ null
- `DematAccountDetails.AccountNo` ≠ null
- `DematAccountMappings.Status == true` (Trust approved)
- `DematAccountMappings.IsActive == true` (current record)

### 15.2 Option Availability Rules
- `ExercisableOptions = VestedOptions - ExercisedOptions - CancelledOptions`
- If `usp_InsertExerciseItem` returns `9` → insufficient options → abort with error message
- If returns `8` → scheme not allotted → abort

### 15.3 Exercise Amount Constraints
- Cannot exercise 0 options
- Cannot exercise more than `ExercisableOptions` per scheme per batch
- Options are consumed FIFO from earliest vesting batches (`uspGetExercisableVestings`)

### 15.4 Identity & Security Checks
- `UserName` HTTP header must match request `TokenNumber` on all employee self-service endpoints
- `usp_checkUserTrust @Username` must return `true` for trust-role operations (GetLots, GetPayInList, GetExerciseList, GetPaymentListFilters, DownloadApplicationForm)
- All string inputs validated with `RegularExpression("^([A-Za-z0-9 .,@:*'!_-]+)$")` — prevents injection
- ModelState validated on every action — returns 400 if invalid

### 15.5 Payment Method Rules
- Exercise payment and perquisite tax payment can have different methods
- Both can be "Offline" (cheque/NEFT instrument) or "Online" (payment gateway)
- On update with `PerquesitePaymentMethod = "Offline"`: `usp_RemoveExistingPerquisitePayments @ExerciseID` first
- `IsHDFC` flag stored for HDFC-routed cheque payments
- `isUTR` flag for UTR reference tracking

### 15.6 Tax Rate Floor
- Minimum tax rate enforced at **31.2%** in all code paths
- Even if SP returns a lower rate, 31.2% is used
- Exception: NRI logic was planned (0% rate) but commented out and not active

### 15.7 Pagination
- All list endpoints use 10 records per page
- `Skip((PageNo - 1) * 10).Take(10)` pattern

### 15.8 Date Handling
- All timestamps use India Standard Time: `DateTime.UtcNow.AddMinutes(330)`
- Exercise date set on submission if not already set
- `"01-01-2010"` is used as a null sentinel date for from/to filter ranges

### 15.9 Lot Management Rules
- Each exercise can only be in ONE lot at a time
- `usp_createLot` returns `0` if exercise already assigned → skipped
- If all exercises in a `CreateLot` request fail assignment → lot is deleted via `usp_deleteLot`
- Trust must close a lot before generating pay-in

---

## 16. Data Flow: UI → API → DB → Response

### 16.1 Employee Initiates Exercise (Full Flow)

```
Browser/App
  │
  ├─1─► POST /api/EsopStatus/GetAccountStatus {TokenNumber}
  │     └─► LINQ join DematAccountDetails + DematAccountMappings
  │         ◄─── {AccountStatus: true/false, message}
  │
  ├─2─► POST /api/EsopStatus/GetEsopStatus_New {TokenNumber}
  │     └─► SP: usp_GetEsopStatus_multi_New @TokenNumber
  │         ◄─── List<VestedOptionsResult_Multi> with BonusOptions
  │
  ├─3─► POST /api/Analysis/GetAnalysisDetailNew [{GrantOptionId, ExercisePrice, NoOfOption, ...}]
  │     └─► SP: usp_getFMV → get current FMV
  │     └─► SP: sp_getEmpTaxNew @EmpId, @PV → get tax rate
  │     └─► SP: usp_Check_Preclearance_Applied → check designation constraint
  │         ◄─── List<AnalysisNetGainNew> with PerquisiteValue, PerquisiteTax, NetProfit
  │
  ├─4─► POST /api/Analysis/GetTaxSimulatorDetails {PerquisiteValue, Token}
  │     └─► SP: usp_GetTaxSimulatorDetails @PerqValue, @Token
  │         ◄─── TaxSimulatorDetailsResponse (regime, tax, rates)
  │
  ├─5─► POST /api/Exercise/ExerciseForm {ExerciseID:0, TokenNumber, Schemes:[], Approval:"S"}
  │     SAVE DRAFT:
  │     └─► SP: usp_getFMVByDate → get FMV
  │     └─► SP: sp_getEmpTaxNew → get tax rate
  │     └─► SP: usp_getExerciseNumber → get next exercise number
  │     └─► SP: usp_CreateExerciseTransaction → create header
  │     └─► SP: usp_InsertExerciseItem (×N schemes) → create items
  │     └─► SP: usp_ActivateExerciseItems → activate
  │         ◄─── {ExerciseID: 456, ExerciseNumber: "MESOP/2024/000123", Message: "Success"}
  │
  ├─6─► [Employee reviews form, selects payment method]
  │
  ├─7a─► OFFLINE PAYMENT:
  │     POST /api/Exercise/SubmitExerciseForm {ExerciseID:456, Approval:"D", ExerciseChequePaymentLog:[...]}
  │     └─► SP: usp_Update_PaymentMethod (for each cheque)
  │     └─► SP: Usp_Update_Exer_perq_Status
  │     └─► SP: sp_Notification (→ Trust notified)
  │     └─► Helper: SendAlert(exerciseID, "ShareTransferD")
  │         ◄─── {ExerciseID: 456, ExerciseNumber: "...", Message: "Success"}
  │
  ├─7b─► ONLINE PAYMENT:
  │     POST /api/PaymentGateway/RequestUrl {Token, ExerciseNumber}
  │     └─► SP: SP_GetExercisePmtDetails → get employee + amount
  │     └─► Build payment hash (SHA-512)
  │     └─► SP: SP_ins_PayTransMapping → record transaction
  │         ◄─── HTML form (auto-submits to payment gateway)
  │
  │     [Payment gateway processes → redirects to success URL]
  │
  │     POST /api/Exercise/AddPaymentGatewayExercise {TransactionId}
  │     └─► SP: usp_AddPGDetails @TransactionId
  │     └─► SP: usp_getPaymentDetailsPGTrans @TransId
  │         ◄─── List<PaymentDetailsPG>
  │
  └─8─► POST /api/Exercise/SubmitExerciseForm {ExerciseID:456, Approval:"O"}
        (Mark as online payment submitted)
        └─► SP: Usp_Update_Exer_perq_Status
            ◄─── {ExerciseID: 456, ..., Message: "Success"}
```

### 16.2 Trust Reviews & Approves Exercise

```
Trust User
  │
  ├─1─► POST /api/Exercise/GetPaymentListFilters {TokenNumber, Status, FromDate, ToDate, SearchVal}
  │     └─► usp_checkUserTrust @Username (header check)
  │     └─► SP: usp_getPaymentListDetails_FilterNew
  │     └─► SP: usp_getExercisedSchemes @ExerciseId (per item)
  │     └─► SP: usp_getExercisedOptions @ExerciseId (per item)
  │         ◄─── PaymentListResponse {ResponseData, count, LastLotNumber}
  │
  ├─2─► POST /api/Exercise/CreateLot {LotName, UserName, FromDate, ToDate, ExerciseIds:[...]}
  │     └─► SP: usp_checkLotExists → check no duplicate
  │     └─► SP: usp_createLot (per exercise) → assign to lot
  │     └─► SP: usp_deleteLot → if all fail
  │         ◄─── {Message, Errors:[]}
  │
  ├─3─► POST /api/Exercise/GetPayInList {LotId, ...}
  │     └─► SP: usp_getPayInListNew
  │         ◄─── {payInListPT (perquisite), payInListEx (exercise)} with SrNo assigned
  │
  ├─4─► POST /api/Exercise/SubmitPaymentListStatus 
  │         {Status:"A", ExercisedStatus:"A", PerquisiteStatus:"A", ExerciseList:[...]}
  │     └─► SP: usp_SubmitPaymentListStatus (per exercise)
  │     └─► SP: sp_Notification (→ employee notified)
  │     └─► Helper: SendAlert(exe.ID, "ShareTransferA")
  │         ◄─── SubmitPaymentListStatusResponseNew {ID, Message, alertResponse}
  │
  └─5─► POST /api/Exercise/SubmitSAPTaxUpdation [List of exercises]
        └─► Build SAPTaxItem list
        └─► POST to SAP API (Basic Auth)
        └─► On success: SP: usp_UpdateSAPTaxUpdation @ExNo
            ◄─── "{N} items pushed to SAP. {M} failed."
```

---

## 17. Known Bugs & Technical Debt

### 17.1 Critical Bug: `GetPaymentGatewayListDetailsExId`
```csharp
// ACTUAL CODE (BROKEN):
db.Database.SqlQuery<PaymentDetailsPG>("usp_getPaymentDetailsPGExId @ExerciseNo",
    new SqlParameter("ExerciseId", ...))   // ← WRONG parameter name

// CORRECT (should be):
new SqlParameter("ExerciseNo", ...)       // Match SP parameter name
```
**Impact:** This API will throw `SqlException` at runtime.

### 17.2 `DownloadApplicationForm` Always Returns "Success"
The method builds a `response` variable with all employee data but the outer method returns `Ok("Success")` instead of `Ok(response)`. **No data is actually returned.**

### 17.3 N+1 Query Pattern
- `GetExerciseList`: calls `usp_Get_FileName` once per exercise in a loop
- `GetPaymentListFilters`: calls `usp_getExercisedSchemes` + `usp_getExercisedOptions` per exercise
- `GetExerciseSummary`: calls `usp_GetExerciseSummarySchemes` + `usp_GetExerciseFormsByExerciseID` per exercise
**Impact:** Performance degrades linearly with exercise count.

### 17.4 Hard Delete in `DeleteEmployeeExerciseForm`
No soft delete — record is permanently removed from `EmployeeExerciseForms`. No audit trail.

### 17.5 `GetVesingHistory` (typo) Returns All Employees
`GetVesingHistory` (note: spelling) has no `TokenNumber` filter on the RSUGrantMappings query — it loads all employees' data.

### 17.6 Command Timeout = 144000
`GetEsopStatus` sets `db.Database.CommandTimeout = 144000` (40 hours). This is likely a bug (144 seconds = 2.4 minutes is probably intended).

### 17.7 NRI Tax Logic Commented Out
Employee residency-based tax exemption (0% for NRI) was planned but commented out:
```csharp
// if (ValueForNRI == true) { taxper = 0; PerquesiteTax = 0; }
```

### 17.8 MRise Notifications Commented Out
Mobile app push notifications to M-RISE are commented out throughout. Employees don't receive mobile push on exercise events.

---

## 18. Rebuild Checklist

Use this checklist when rebuilding the Exercise ESOP feature in the new system.

### 18.1 Core Entities to Create

- [ ] `Employee` — TokenNumber, EmpIncome, Designated, TaxGroup, ResidentialStatus
- [ ] `RSUGrantMapping` — EmployeeID, SchemeID, GrantOptionId, OptionsGranted, AllocationDate
- [ ] `SchemeMaster` — SchemeID, SchemeName, ExercisePrice, SchemeCode, ValidFrom, ValidTo
- [ ] `SchemeVestingMapping` — SchemeID, Months, Percentage, LapseDate
- [ ] `EmployeeVestingOptionsMapping` — EmployeeID, SchemeID, VestedOptions, VestingDate, ExpiryDate
- [ ] `EmployeeExerciseForm` — ExerciseID, ExerciseNumber, TokenNumber, Approval, ExerciseDate, MarketPrice, PerquisiteTax, ExerciseAmount, ...
- [ ] `ExerciseHistory` — ExerciseID, SchemeID, OptionsOpted, ExercisePrice, PerquisiteValue, ...
- [ ] `DematAccountDetails` + `DematAccountMappings` — Full demat account with approval workflow
- [ ] `FMVDetails` — Date-wise FMV with Opening/Closing prices
- [ ] `LotMaster` + `LotMapping` — Exercise lot management
- [ ] `ExerciseChequePaymentLog` + `ExerciseOnlinePaymentLog` — Payment records
- [ ] `TaxGroup` — Employee tax group → tax rate mapping

### 18.2 APIs to Implement

**Employee-facing:**
- [ ] `GET_ESOP_STATUS` — Vested/exercisable options per grant
- [ ] `GET_TAX_SIMULATION` — Pre-exercise tax estimate
- [ ] `CALCULATE_TAX_SIMULATION` — Full calculation with other income
- [ ] `GET_ANALYSIS_DETAIL` — Per-option gain calculation with FMV
- [ ] `GET_ANALYSIS_DETAIL_NEW` — Updated gain calculation with new tax SP
- [ ] `SAVE_EXERCISE_FORM` — Draft exercise submission
- [ ] `SUBMIT_EXERCISE_FORM` — Final exercise submission
- [ ] `GET_EXERCISE_SUMMARY` — Exercise history
- [ ] `INITIATE_PAYMENT` — Online payment initiation (payment gateway)
- [ ] `GET_EXERCISE_CERTIFICATE` — Certificate details
- [ ] `DOWNLOAD_APPLICATION_FORM` — Exercise PDF form
- [ ] `CHECK_DEMAT_STATUS` — Demat account validity

**Trust-facing:**
- [ ] `GET_PAYMENT_LIST` — All pending exercises for review
- [ ] `SUBMIT_PAYMENT_STATUS` — Approve/reject/acknowledge exercise
- [ ] `CREATE_LOT` — Group exercises into lots
- [ ] `GET_LOT_DETAILS` — Lot-level exercise breakdown
- [ ] `CLOSE_LOT` — Finalize lot
- [ ] `GET_PAY_IN_LIST` — Physical cheque payment list

**Admin:**
- [ ] `INSERT_FMV` — Daily FMV entry
- [ ] `GET_PENDING_SAP_TAX` — List pending SAP uploads
- [ ] `SUBMIT_SAP_TAX` — Push perquisite data to SAP

### 18.3 Financial Logic to Implement

- [ ] FMV resolution (DB entry → market data → fallback)
- [ ] Last working day detection for FMV
- [ ] `PerquisiteValue = Round(FMV × OptionsOpted - ExercisePrice × OptionsOpted, 0, AwayFromZero)`
- [ ] `PerquisiteTax = Round(PerquisiteValue × taxrate / 100, 0, AwayFromZero)`
- [ ] `NetProfit = Round(FMV × OptionsOpted - ExerciseAmount - PerquisiteTax, 0, AwayFromZero)`
- [ ] Tax rate floor: always minimum 31.2%
- [ ] Tax rate from DB SP (regime-aware: Old vs New)
- [ ] Multi-scheme tax aggregation before rate computation
- [ ] SAP payload formatting: 2 decimal places (`{0:0.00}`)

### 18.4 Tax Simulation to Implement

- [ ] Employee regime selection (New/Old tax regime)
- [ ] Taxable income + ESOP addition
- [ ] Tax on ESOP = full tax − tax without ESOP
- [ ] TDS-to-date deduction
- [ ] Balance tax = Tax payable − TDS so far
- [ ] Per-month installment = Balance tax ÷ remaining months in FY
- [ ] Rate change detection and notification to employee

### 18.5 Payment Gateway to Implement

- [ ] Payment gateway hash/signature generation per gateway specification
- [ ] Transaction ID generation tied to exercise number
- [ ] Transaction recording in DB before redirect to payment URL
- [ ] Success/failure callback URL handling
- [ ] Post-payment confirmation recording (`usp_AddPGDetails`)
- [ ] Bank details submission after online payment
- [ ] Trust review of online payment details

### 18.6 Notifications to Implement

- [ ] DB notification on FMV insert (all users)
- [ ] Notification to Trust when employee submits offline payment
- [ ] Email to employee on: Acknowledge / Reject / Approve / Discrepancy
- [ ] Alert system templates: ShareTransferE, R, O, A, CovidTransferDelay

### 18.7 Security Requirements

- [ ] HTTP Basic Auth on all exercise endpoints
- [ ] Role-based authorization per endpoint
- [ ] `UserName` header validation against request `TokenNumber`
- [ ] Trust user validation via `usp_checkUserTrust` or equivalent
- [ ] Input validation: `^([A-Za-z0-9 .,@:*'!_-]+)$` on all string inputs
- [ ] ModelState validation on every API action

### 18.8 Key Assumptions to Document

1. Exercise price is **fixed at scheme level** (`SchemeMasters.ExercisePrice`) — not negotiable
2. FMV is set **daily by admin** — employees cannot set their own FMV
3. Options are consumed **FIFO** by vesting date
4. Tax rate floor is **31.2%** regardless of actual income bracket (conservative)
5. Only one exercise per exercise window (controlled by `usp_CreateExerciseTransaction`)
6. Both exercise payment and perquisite tax can have **independent payment methods**
7. Lot closure must happen **before** SAP tax push
8. Share transfer date and SAP push are **manual trust actions** (not automated)

---

*End of Document*

**Prepared by:** GitHub Copilot — automated reverse engineering from legacy codebase  
**Source:** `mesopWebAPI-CAMSPayVAPT_UAT_PROD_3rdMarch2025\ESOP`  
**Controllers analyzed:** ExerciseController (3837 lines), EsopStatusController (1424 lines), AnalysisController (747 lines), EmployeeController (5486 lines), FMVController (200 lines), PaymentGatewayController (389 lines)  
**Total codebase analyzed:** ~12,000+ lines of C# across 6 controllers + models
