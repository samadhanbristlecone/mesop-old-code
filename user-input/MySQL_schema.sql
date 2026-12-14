-- =============================================================================
-- MySQL 8.x Schema
-- Converted from SQL Server [esopdb-prod]
-- =============================================================================

SET NAMES utf8mb4;
SET CHARACTER SET utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

CREATE DATABASE IF NOT EXISTS `esopdb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `esopdb`;

-- =============================================================================
-- TABLES
-- =============================================================================

CREATE TABLE `APIRoleMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `RoleID` INT NULL,
  `APIName` VARCHAR(200) NULL,
  `Module` VARCHAR(200) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountData` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `CompanyCode` VARCHAR(50) NULL,
  `DocumentType` VARCHAR(50) NULL,
  `DocumentDate` DATETIME(6) NULL,
  `PostingDate` VARCHAR(50) NULL,
  `CurrencyCode` VARCHAR(50) NULL,
  `DocumentHeaderText` VARCHAR(50) NULL,
  `ReferenceKey` VARCHAR(50) NULL,
  `DebitCredit_Indicator` VARCHAR(50) NULL,
  `GeneralLedger_Account` VARCHAR(50) NULL,
  `AssignmentField` VARCHAR(50) NULL,
  `ItemText` VARCHAR(50) NULL,
  `ProfitCenter` VARCHAR(50) NULL,
  `Amount_in_currency` VARCHAR(50) NULL,
  `CostCenter` VARCHAR(50) NULL,
  `Username` VARCHAR(50) NULL,
  `TransactionCode` VARCHAR(50) NULL,
  `Entry_Type` VARCHAR(200) NULL,
  `CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `Indicator` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountDematAccounts` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ClientId` VARCHAR(50) NULL,
  `DPMasterId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `IsActive` TINYINT(1) NULL,
  `DematAccountType` VARCHAR(50) NULL,
  `PricePerShare` FLOAT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountDematBalanceYearMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CapturedYear` VARCHAR(10) NULL,
  `FYId` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountDematBalances` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `BalanceYearId` INT NULL,
  `AccountDematId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `ExercisedShares` BIGINT NULL,
  `SecPremium` FLOAT NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountOverallLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `BalanceYearId` INT NULL,
  `OpeningBalance` BIGINT NULL,
  `OpeningCost` DECIMAL(19,4) NULL,
  `ExercisedShares` BIGINT NULL,
  `ExercisedCost` DECIMAL(19,4) NULL,
  `BonusShares` BIGINT NULL,
  `BonusCost` DECIMAL(19,4) NULL,
  `ClosingBalance` BIGINT NULL,
  `ClosingCost` DECIMAL(19,4) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `Vested` BIGINT NULL,
  `Unvested` BIGINT NULL,
  `NonCurrGrant` BIGINT NULL,
  `NonCurrNonGrant` BIGINT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountTypeMaster` (
  `AccountID` INT NOT NULL AUTO_INCREMENT,
  `AccountType` VARCHAR(100) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`AccountID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountingEntriesFrom` (
  `FYId` INT NULL,
  `Month` INT NULL,
  `StartDate` DATE NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountsStatusMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Status` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FinancialYearMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FinancialYear` VARCHAR(10) NULL,
  `FinancialYearCode` VARCHAR(10) NULL,
  `StartDate` DATE NULL,
  `EndDate` DATE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLEntryTypeMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EntryName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `QuarterMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `QuarterNo` INT NULL,
  `StartMonth` INT NULL,
  `EndMonth` INT NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountingEntryLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLEntryId` INT NULL,
  `Month` INT NULL,
  `Year` INT NULL,
  `FinancialYearId` INT NULL,
  `QuarterId` INT NULL,
  `RefDateFrom` DATE NULL,
  `RefDateTo` DATE NULL,
  `Amount` DOUBLE NULL,
  `SchemeId` INT NULL,
  `Vesting` INT NULL,
  `Status` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `SAPTrigger` DATETIME(6) NULL,
  `ApprovedDate` DATETIME(6) NULL,
  `ApprovedBy` VARCHAR(20) NULL,
  `RejectedDate` DATETIME(6) NULL,
  `RejectedBy` VARCHAR(20) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountsSharesTransferLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountId` INT NULL,
  `Shares` INT NULL,
  `TransferredDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `Action` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AccountsSharesWithTrust` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `PerShareIssuePrice` DOUBLE NULL,
  `PerShareIssuePricePostBonus` DOUBLE NULL,
  `FaceValue` DOUBLE NULL,
  `PremiumBonus` DOUBLE NULL,
  `PremiumBonusPostBonus` DOUBLE NULL,
  `SecPrem` DOUBLE NULL,
  `SecPremPostBonus` DOUBLE NULL,
  `Balance` DOUBLE NULL,
  `BalancePostBonus` DOUBLE NULL,
  `NoOfShares` BIGINT NULL,
  `NoOfSharesPostBonus` BIGINT NULL,
  `Bonus` BIGINT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AlertsLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Token` VARCHAR(50) NULL,
  `Type` VARCHAR(10) NULL,
  `MobileNo` VARCHAR(50) NULL,
  `Email` VARCHAR(100) NULL,
  `Content` LONGTEXT NULL,
  `IsSent` TINYINT(1) NULL,
  `ResponseMessage` VARCHAR(200) NULL,
  `SentDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AnnexureDoc` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SchemeID` INT NULL,
  `AnnexureYear` VARCHAR(20) NULL,
  `GrantDate` DATE NULL,
  `AnnualReport` LONGBLOB NULL,
  `DisclosureDoc` LONGBLOB NULL,
  `FAQ` LONGBLOB NULL,
  `UnauditedReport` LONGBLOB NULL,
  `UploadDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AnnexureExerciseMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AnnexureId` INT NULL,
  `ExerciseId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AnnexureExerciseMappingDeleted` (
  `Id` INT NOT NULL,
  `AnnexureId` INT NULL,
  `ExerciseId` INT NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AnnexureMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AnnexureCode` VARCHAR(50) NULL,
  `Attached` TINYINT(1) NULL DEFAULT 0,
  `Type` VARCHAR(10) NULL,
  `Status` VARCHAR(10) NULL DEFAULT 'O',
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `SlipSrNo` VARCHAR(10) NULL,
  `SourceClientName` VARCHAR(50) NULL,
  `SourceDPID` VARCHAR(20) NULL,
  `SourceClientID` VARCHAR(20) NULL,
  `ExecutionDate` DATETIME(6) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `CreatedBy` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AnnualReport` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `FYYear` VARCHAR(50) NULL,
  `ReportPath` LONGTEXT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ApprovalStatusMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ApprovalStatusCode` VARCHAR(2) NOT NULL,
  `ApprovalDesc` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AuditReport` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `CodeoftheFrom` DATETIME(6) NULL,
  `CodeoftheTo` DATETIME(6) NULL,
  `TrdewindowCloseFrom` DATETIME(6) NULL,
  `TrdewindowCloseTo` DATETIME(6) NULL,
  `TrdewindowCloseOn` LONGTEXT NULL,
  `TrdewindowisCloseFrom` DATETIME(6) NULL,
  `TrdewindowisCloseTo` DATETIME(6) NULL,
  `FinancialResultFor` LONGTEXT NULL,
  `FinancialQuarterend` LONGTEXT NULL,
  `WindowClosurePeriodFrom` DATETIME(6) NULL,
  `WindowClosurePeriodTo` DATETIME(6) NULL,
  `Signature` LONGTEXT NULL,
  `Name` LONGTEXT NULL,
  `Designation` LONGTEXT NULL,
  `Date` DATETIME(6) NULL,
  `WindowClosurePeriodAnnexureFrom` DATETIME(6) NULL,
  `WindowClosurePeriodAnnexureTo` DATETIME(6) NULL,
  `RegulationviolationPeriodFrom` DATETIME(6) NULL,
  `RegulationviolationPeriodTo` DATETIME(6) NULL,
  `CreatedBy` LONGTEXT NULL,
  `ReportName` LONGTEXT NULL,
  `CreatedOn` DATETIME(6) NULL,
  `WindowClosurePeriodFrom_B` DATETIME(6) NULL,
  `WindowClosurePeriodTo_B` DATETIME(6) NULL,
  `TrdewindowCloseFor` LONGTEXT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AuditReportAnnexureDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DesignatedPerson` LONGTEXT NULL,
  `ImmideateRelative` LONGTEXT NULL,
  `PanDp` LONGTEXT NULL,
  `ImmediatePanDp` LONGTEXT NULL,
  `DesignationDP` LONGTEXT NULL,
  `FunctionalRoleDP` LONGTEXT NULL,
  `CXOlevelPosition` LONGTEXT NULL,
  `TransactionDet` LONGTEXT NULL,
  `NameOfscrip` LONGTEXT NULL,
  `NoOfsharesTraded` LONGTEXT NULL,
  `TenLacCalenderQuarter` LONGTEXT NULL,
  `InfoDirectorTrade` LONGTEXT NULL,
  `InfoCompanyStock` LONGTEXT NULL,
  `DetailSEBI` LONGTEXT NULL,
  `ActionCompany` LONGTEXT NULL,
  `ReasonRecorded` LONGTEXT NULL,
  `DetailViolation` LONGTEXT NULL,
  `CreatedBy` LONGTEXT NULL,
  `ReportID` INT NULL,
  `CreatedOn` DATETIME(6) NULL,
  `Other` LONGTEXT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AuditReportAnnexureDetail_B` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DesignatedPerson` LONGTEXT NULL,
  `ImmideateRelative` LONGTEXT NULL,
  `PanDp` LONGTEXT NULL,
  `ImmediatePanDp` LONGTEXT NULL,
  `DesignationDP` LONGTEXT NULL,
  `FunctionalRoleDP` LONGTEXT NULL,
  `CXOlevelPosition` LONGTEXT NULL,
  `TransactionDet` LONGTEXT NULL,
  `NameOfscrip` LONGTEXT NULL,
  `NoOfsharesTraded` LONGTEXT NULL,
  `TenLacCalenderQuarter` LONGTEXT NULL,
  `InfoDirectorTrade` LONGTEXT NULL,
  `InfoCompanyStock` LONGTEXT NULL,
  `DetailSEBI` LONGTEXT NULL,
  `ActionCompany` LONGTEXT NULL,
  `ReasonRecorded` LONGTEXT NULL,
  `DetailViolation` LONGTEXT NULL,
  `Other` LONGTEXT NULL,
  `CreatedBy` LONGTEXT NULL,
  `ReportID` INT NULL,
  `CreatedOn` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AuditReportNonComplainceDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `NameOFDesignation` LONGTEXT NULL,
  `Remark` LONGTEXT NULL,
  `CreatedBy` LONGTEXT NULL,
  `ReportID` INT NULL,
  `CreatedOn` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `AuditReportNonComplainceDetail_B` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `NameOFDesignation` LONGTEXT NULL,
  `Remark` LONGTEXT NULL,
  `CreatedBy` LONGTEXT NULL,
  `ReportID` INT NULL,
  `CreatedOn` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `BackendExercise` (
  `ExNo` VARCHAR(50) NULL,
  `ExId` VARCHAR(50) NULL,
  `Token` VARCHAR(50) NULL,
  `Scheme` VARCHAR(50) NULL,
  `ExOptions` INT NULL,
  `ExAmount` DOUBLE NULL,
  `ExDate` DATETIME(6) NULL,
  `FMV` DOUBLE NULL,
  `PerqV` DOUBLE NULL,
  `PerqTax` DOUBLE NULL,
  `TaxPercent` DOUBLE NULL,
  `Ledger` INT NULL,
  `PaymentMode` VARCHAR(1) NULL,
  `ExChequeNo` VARCHAR(50) NULL,
  `ExChequeDate` DATETIME(6) NULL,
  `ExChequeBank` VARCHAR(50) NULL,
  `ExChequeBankType` VARCHAR(50) NULL,
  `ExChequeBankAdd` VARCHAR(100) NULL,
  `ExChequeBankAccNo` VARCHAR(50) NULL,
  `PerqChequeNo` VARCHAR(50) NULL,
  `PerqChequeDate` DATETIME(6) NULL,
  `PerqChequeBank` VARCHAR(50) NULL,
  `PerqChequeBankType` VARCHAR(50) NULL,
  `PerqChequeBankAdd` VARCHAR(100) NULL,
  `PerqChequeBankAccNo` VARCHAR(50) NULL,
  `ExDDNo` VARCHAR(1) NULL,
  `ExDDDate` VARCHAR(1) NULL,
  `ExDDBank` VARCHAR(1) NULL,
  `PerqDDNo` VARCHAR(1) NULL,
  `PerqDDDate` VARCHAR(1) NULL,
  `PerqDDBank` VARCHAR(1) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EvomId` INT NULL,
  `HasOptions` TINYINT(1) NULL,
  `SchemeId` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DematAccountDetails` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DematAccountType` VARCHAR(50) NULL,
  `AccountNo` VARCHAR(50) NULL,
  `ClientID` VARCHAR(50) NULL,
  `DepositoryID` INT NULL,
  `DepositoryParticipantsName` VARCHAR(50) NULL,
  `DPIDNo` VARCHAR(50) NULL,
  `ConfirmationStatus` INT NULL,
  `ConfirmationDate` DATETIME(6) NULL,
  `UploadFile` LONGTEXT NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ISINno` VARCHAR(50) NULL,
  `NoOfOptions` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `BeneficiaryDematDet` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Dematid` INT NOT NULL,
  `FirstHolderPAN` VARCHAR(100) NULL,
  `FirstHolderDPName` VARCHAR(200) NULL,
  `SecondHolderPAN` VARCHAR(100) NULL,
  `SecondHolderDPName` VARCHAR(200) NULL,
  `ThirdHolderPAN` VARCHAR(100) NULL,
  `ThirdHolderDPName` VARCHAR(200) NULL,
  `isFill` TINYINT(1) NULL,
  `CMLDoc` LONGTEXT NULL,
  `CMLDocDate` VARCHAR(100) NULL,
  `RejectReason` VARCHAR(400) NULL,
  `ConfirmationStatus` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `isActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CancellationHistory` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmployeeVestingOptionId` INT NULL,
  `CancelledOptions` INT NULL,
  `CancelledDate` DATETIME(6) NULL,
  `ModeOfSeperation` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CancellationProcData` (
  `SchemeName` VARCHAR(50) NULL,
  `EmpID` VARCHAR(50) NULL,
  `EmployeeName` VARCHAR(50) NULL,
  `GrantRegistrationId` VARCHAR(50) NULL,
  `GrantOptionId` VARCHAR(50) NULL,
  `GrantDate` DATE NULL,
  `Status` VARCHAR(50) NULL,
  `VestingDate` DATE NULL,
  `ExpiryDate` DATE NULL,
  `CancellationDate` DATE NULL,
  `OptionsCancelled` INT NULL,
  `ReasonForCancellation` VARCHAR(50) NULL,
  `OptionsCancelledAsVestedUnVested` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CancellationReport` (
  `SchemeTitle` VARCHAR(50) NOT NULL,
  `EmployeeID` VARCHAR(50) NOT NULL,
  `EmployeeName` VARCHAR(50) NOT NULL,
  `GrantRegistrationId` VARCHAR(50) NOT NULL,
  `GrantOptionId` VARCHAR(50) NOT NULL,
  `GrantDate` DATETIME(6) NOT NULL,
  `Status` VARCHAR(50) NOT NULL,
  `VestedUnVested` VARCHAR(50) NOT NULL,
  `ExercisePrice` DOUBLE NOT NULL,
  `VestingDate` DATETIME(6) NOT NULL,
  `ExpiryDate` DATETIME(6) NOT NULL,
  `CancelledDate` DATETIME(6) NOT NULL,
  `CancellationReason` VARCHAR(50) NULL,
  `CancelledQuantity` VARCHAR(50) NOT NULL,
  `scheme_id` INT NULL,
  `scheme_vesting_id` INT NULL,
  `employee_vesting_id` INT NULL,
  `Grant_legId` INT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Chats` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Sender` VARCHAR(50) NULL,
  `Recipient` VARCHAR(50) NULL,
  `SessionID` VARCHAR(100) NULL,
  `Message` VARCHAR(1000) NULL,
  `Timestamp` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ChequeImages` (
  `ID` INT NOT NULL,
  `ExerciseChequePaymentLogId` INT NULL,
  `ChequeImage` LONGTEXT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ConfirmationStatusMaster` (
  `ConfirmationID` INT NOT NULL AUTO_INCREMENT,
  `ConfirmationCode` VARCHAR(50) NULL,
  `ConfirmationStatus` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ConfirmationID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CostCenterHRAndAccount` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CostCenter` VARCHAR(20) NULL,
  `NoOfOptions` BIGINT NULL,
  `HoldingMonth` VARCHAR(50) NULL,
  `LapsedDate` DATETIME(6) NULL,
  `SchemeID` INT NULL,
  `SchemeName` VARCHAR(100) NULL,
  `GrantDate` DATETIME(6) NULL,
  `CostCenterId` INT NULL,
  `SectorId` INT NULL,
  `SectorFIId` INT NULL,
  `SectorORGroupId` INT NULL,
  `SectorByHR` VARCHAR(100) NULL,
  `SectorByAcc` VARCHAR(100) NULL,
  `SectorORGroup` VARCHAR(100) NULL,
  `Amount` DECIMAL(12,2) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` VARCHAR(20) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `IsHRConfirmed` TINYINT(1) NULL,
  `HRConfirmedBy` VARCHAR(20) NULL,
  `HRConfirmedDate` DATETIME(6) NULL,
  `IsAccountConfirmed` TINYINT(1) NULL,
  `AccountConfirmedBy` VARCHAR(20) NULL,
  `AccountConfirmedDate` DATETIME(6) NULL,
  `IsAmountApproved` TINYINT(1) NULL,
  `AmountApprovedBy` VARCHAR(20) NULL,
  `AmountApprovedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(20) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `FYId` INT NOT NULL,
  `MonthId` INT NOT NULL,
  `IsGroupComp` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CostCenterMaster` (
  `CostCenterID` INT NOT NULL AUTO_INCREMENT,
  `CostCenterCode` VARCHAR(50) NULL,
  `CostCenterName` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`CostCenterID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CostCenterMasterSAP` (
  `Id` INT NOT NULL,
  `CostCenter` VARCHAR(200) NULL,
  `CompanyCode` VARCHAR(200) NULL,
  `ProfitCenter` VARCHAR(200) NULL,
  `Name` VARCHAR(200) NULL,
  `Description` VARCHAR(200) NULL,
  `ShortText` VARCHAR(200) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CostcenterFIMaster` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `CostCenter` VARCHAR(20) NULL,
  `Createdby` VARCHAR(20) NULL,
  `Createddate` DATE NULL,
  `modified` DATE NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CostcenterSectorFIMapping` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `Costid` BIGINT NULL,
  `Sectorid` BIGINT NULL,
  `sectorFiid` BIGINT NULL,
  `Createdby` VARCHAR(20) NULL,
  `Createddate` DATE NULL,
  `modified` DATE NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `CountryMaster` (
  `CountryID` INT NOT NULL AUTO_INCREMENT,
  `CountryCode` VARCHAR(50) NULL,
  `CountryName` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`CountryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DISlipISINMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ISINId` INT NULL,
  `DISlipId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DIslip` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TFIdNo` VARCHAR(50) NULL,
  `SerialNo` VARCHAR(50) NULL,
  `DPMasterID` VARCHAR(50) NULL,
  `DepositoryId` INT NULL,
  `DISlipDate` DATE NULL,
  `DISlipFormURL` VARCHAR(200) NULL,
  `CounterDPId` VARCHAR(50) NULL,
  `CounterClientId` VARCHAR(50) NULL,
  `AnnexureAttach` TINYINT(1) NULL,
  `AnnexureId` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `DP_MasterID` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `UploadFile` LONGTEXT NULL,
  `AllocationDate` DATETIME(6) NULL,
  `DISlip_RequestNo` VARCHAR(10) NULL,
  `Instruction` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DPMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DepositoryID` VARCHAR(50) NULL,
  `DPName` VARCHAR(50) NULL,
  `DepositoryName` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  `NameAsPerDPRecord` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DefaultLoginUsers` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Password` VARCHAR(100) NULL DEFAULT 'pass@123',
  `LoginID` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DematAccountMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DematID` INT NULL,
  `TokenID` VARCHAR(50) NULL,
  `Status` TINYINT(1) NULL,
  `Remarks` VARCHAR(100) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DematExtraDeleteDate` (
  `LastCheckDate` DATETIME(6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DematMISDump` (
  `Employee_Id` VARCHAR(50) NULL,
  `Employee_Name` VARCHAR(50) NULL,
  `Depository_Participant_Name` VARCHAR(50) NULL,
  `Depository_Name` VARCHAR(50) NULL,
  `DP_ID_No` VARCHAR(50) NULL,
  `Client_ID` VARCHAR(50) NULL,
  `Demat_Account_Type` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DematShareMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DematAccountNumber` VARCHAR(50) NULL,
  `Cost` DECIMAL(18,0) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DepartmentMaster` (
  `DepartmentID` INT NOT NULL AUTO_INCREMENT,
  `DepartmentName` VARCHAR(50) NULL,
  `DepartmentCode` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `PlantID` INT NULL,
  PRIMARY KEY (`DepartmentID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DepositoryMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DepositoryCode` VARCHAR(50) NULL,
  `AccountTypeValue` VARCHAR(50) NULL,
  `DepositoryName` VARCHAR(100) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DesignatedESOP` (
  `EmpID` VARCHAR(50) NOT NULL,
  `LoginID` VARCHAR(50) NOT NULL,
  `FirstName` VARCHAR(50) NOT NULL,
  `LastName` VARCHAR(50) NOT NULL,
  `IsActive` TINYINT(1) NOT NULL,
  `PANno` VARCHAR(50) NOT NULL,
  `OfficialEmailID` VARCHAR(50) NOT NULL,
  `IsDefaultLogin` TINYINT(1) NOT NULL,
  `Designated` TINYINT(1) NOT NULL,
  `EnableSMSEmail` TINYINT(1) NOT NULL,
  `Password` VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DesignatedEmployeeList` (
  `Sr__No_` INT NOT NULL,
  `Token_No1` VARCHAR(50) NULL,
  `Name` VARCHAR(50) NOT NULL,
  `Designation` VARCHAR(50) NULL,
  `Level` VARCHAR(100) NULL,
  `Emp__Status` VARCHAR(50) NOT NULL,
  `Department` VARCHAR(50) NULL,
  `Location` VARCHAR(50) NULL,
  `PAN_NO1` VARCHAR(50) NULL,
  `Email_ID1` VARCHAR(50) NULL,
  `Personal_Area` VARCHAR(50) NULL,
  `Mobile_No1` VARCHAR(50) NULL,
  `Remark` VARCHAR(1) NULL,
  `Token_no2` INT NULL,
  `Name_of_the_Secretary` VARCHAR(50) NULL,
  `Designation1` VARCHAR(50) NULL,
  `Wether_included_in_DP_list1` VARCHAR(50) NULL,
  `PAN_no2` VARCHAR(50) NULL,
  `Email_id2` VARCHAR(50) NULL,
  `Mobile_no2` VARCHAR(50) NULL,
  `Token_no3` VARCHAR(50) NULL,
  `Name_of_the_Secretary_2` VARCHAR(50) NULL,
  `Designation2` VARCHAR(50) NULL,
  `Wether_included_in_DP_list2` VARCHAR(50) NULL,
  `Token_no4` INT NULL,
  `Name_of_the_EA_1` VARCHAR(50) NULL,
  `Designation3` VARCHAR(100) NULL,
  `Wether_included_in_DP_list_3` VARCHAR(50) NULL,
  `PAN_no4` VARCHAR(50) NULL,
  `Token_no5` INT NULL,
  `Name_of_the_EA_2` VARCHAR(50) NULL,
  `Designation4` VARCHAR(50) NULL,
  `Wether_included_in_DP_list4` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DesignatedNonESOP` (
  `EmpID` VARCHAR(50) NOT NULL,
  `LoginID` VARCHAR(50) NOT NULL,
  `FirstName` VARCHAR(50) NOT NULL,
  `LastName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NOT NULL,
  `PANno` VARCHAR(50) NULL,
  `OfficialEmailID` VARCHAR(100) NULL,
  `IsDefaultLogin` TINYINT(1) NOT NULL,
  `Designated` TINYINT(1) NOT NULL,
  `EnableSMSEmail` TINYINT(1) NOT NULL,
  `Password` VARCHAR(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DesignatedUpload` (
  `Id` INT NULL,
  `Token` VARCHAR(50) NULL,
  `Name` VARCHAR(50) NULL,
  `Email` VARCHAR(50) NULL,
  `PAN` VARCHAR(50) NULL,
  `Mobile` VARCHAR(50) NULL,
  `Department` VARCHAR(50) NULL,
  `Address` LONGTEXT NULL,
  `IRName` VARCHAR(50) NULL,
  `IRPAN` VARCHAR(50) NULL,
  `IRMobile` VARCHAR(50) NULL,
  `IRAddress` LONGTEXT NULL,
  `MM` TINYINT(1) NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `DocumentMaster` (
  `DocTypeID` INT NOT NULL AUTO_INCREMENT,
  `DocType` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`DocTypeID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeDematAccount` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmployeeID` VARCHAR(50) NULL,
  `DematNo` VARCHAR(50) NULL,
  `SecurityName` VARCHAR(50) NULL,
  `IsApproved` TINYINT(1) NULL,
  `DematBankDocument` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeExerciseForm` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `SchemeID` INT NULL,
  `TokenNumber` VARCHAR(50) NULL,
  `OptionsOpted` INT NULL,
  `MarketPrice` DECIMAL(18,3) NULL,
  `PerquisiteTax` DECIMAL(18,3) NULL,
  `isPerquisiteTaxPaid` TINYINT(1) NULL,
  `isOfferedPricePaid` TINYINT(1) NULL,
  `InternetPaymentCharges` DECIMAL(18,3) NULL,
  `ExercisePaymentMethod` VARCHAR(50) NULL,
  `ExerciseDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `ExerciseNumber` VARCHAR(50) NOT NULL,
  `OfferedPrice` DECIMAL(18,2) NULL,
  `PerquesitePaymentMethod` VARCHAR(50) NULL,
  `Approval` CHAR(3) NULL,
  `Remarks` LONGTEXT NULL,
  `GrantOptionId` VARCHAR(50) NULL,
  `ApprovedBy` VARCHAR(50) NULL,
  `ApprovedDate` DATETIME(6) NULL,
  `ApplicationFormMode` TINYINT(1) NOT NULL DEFAULT 1,
  `PerquisiteTaxPercent` DECIMAL(5,2) NULL,
  `ExerciseAmount` DECIMAL(18,2) NULL,
  `Rectify` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `RoleMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `RoleCode` VARCHAR(50) NULL,
  `RoleName` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EntityMaster` (
  `EntityID` INT NOT NULL AUTO_INCREMENT,
  `TrustID` INT NULL,
  `EntityCode` VARCHAR(50) NULL,
  `EntityName` VARCHAR(200) NULL,
  `BankName` VARCHAR(50) NULL,
  `BankBranch` VARCHAR(100) NULL,
  `BankAccountNo` VARCHAR(50) NULL,
  `IFSC` VARCHAR(50) NULL,
  `ISIN` VARCHAR(50) NULL,
  `SecurityType` VARCHAR(50) NULL,
  `SecurityName` VARCHAR(50) NULL,
  `CorporateActionTypeBonusRatio` VARCHAR(50) NULL,
  `CorporateActionTypeBonusDate` DATETIME(6) NULL,
  `CorporateActionTypeSplitRatio` VARCHAR(50) NULL,
  `CorporateActionTypeSplitDate` DATETIME(6) NULL,
  `BSECode` VARCHAR(50) NULL,
  `NSECode` VARCHAR(50) NULL,
  `KarvyBSECode` VARCHAR(50) NULL,
  `KarvyNSECode` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`EntityID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GradeMaster` (
  `GradeID` INT NOT NULL AUTO_INCREMENT,
  `GradeCode` VARCHAR(50) NULL,
  `GradeDesc` VARCHAR(50) NULL,
  `Level` VARCHAR(50) NULL,
  `SubGrade` VARCHAR(50) NULL,
  `CreatedDate` INT NULL,
  `CreatedBy` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`GradeID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LocationMaster` (
  `LocationID` INT NOT NULL AUTO_INCREMENT,
  `LocationCode` VARCHAR(50) NULL,
  `LocationName` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`LocationID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ResidentialStatusMaster` (
  `ResidentialID` INT NOT NULL AUTO_INCREMENT,
  `ResidentialCode` VARCHAR(50) NULL,
  `ResidentialStatusValue` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ResidentialID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SBUMaster` (
  `SBUID` INT NOT NULL AUTO_INCREMENT,
  `SBUCode` VARCHAR(50) NULL,
  `SBUDesc` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`SBUID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `StatusMaster` (
  `StatusID` INT NOT NULL AUTO_INCREMENT,
  `StatusCode` VARCHAR(50) NULL,
  `StatusDesc` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`StatusID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `Password` VARCHAR(100) NULL,
  `LoginID` VARCHAR(50) NULL,
  `FirstName` VARCHAR(50) NULL,
  `MiddleName` VARCHAR(50) NULL,
  `LastName` VARCHAR(50) NULL,
  `EmpName` VARCHAR(100) NULL,
  `FatherName` VARCHAR(100) NULL,
  `MaritalStatus` TINYINT(1) NULL,
  `Designation` VARCHAR(100) NULL,
  `OfficialEmailID` VARCHAR(100) NULL,
  `EmailID` VARCHAR(100) NULL,
  `DOB` DATE NULL,
  `DOJ` DATE NULL,
  `Grade` INT NULL,
  `Country` INT NULL,
  `Location` INT NULL,
  `Status` INT NULL,
  `MOSeperation` INT NULL,
  `DOSeperation` DATE NULL,
  `ExecutionDate` DATETIME(6) NULL,
  `ResidentialStatus` INT NULL,
  `PersonnelSubarea` VARCHAR(50) NULL,
  `ReasonOfTerminate` LONGTEXT NULL,
  `SBU` INT NULL,
  `Entity` INT NULL,
  `FinancialInstID` INT NULL,
  `BankAccTypeID` INT NULL,
  `AccountNo` VARCHAR(50) NULL,
  `AccountType` INT NULL,
  `Department` INT NULL,
  `PANno` VARCHAR(50) NULL DEFAULT 1,
  `AadharNo` VARCHAR(50) NULL,
  `DepositoryParticipantName` VARCHAR(50) NULL,
  `DepositoryID` INT NULL,
  `DPIDNo` VARCHAR(50) NULL,
  `ClientID` VARCHAR(50) NULL,
  `CommunicationPincode` INT NULL,
  `CommunicationAddress` VARCHAR(2000) NULL,
  `CommunicationFlag` TINYINT(1) NULL,
  `PermanentPincode` INT NULL,
  `PermanentAddress` VARCHAR(100) NULL,
  `PhoneNo` VARCHAR(50) NULL,
  `InsiderEmp` TINYINT(1) NULL,
  `DematAccountType` VARCHAR(50) NULL,
  `CostCenter` INT NULL,
  `OnProject` TINYINT(1) NULL,
  `Designated` TINYINT(1) NULL,
  `ReportingManager` VARCHAR(50) NULL,
  `ReportingManagerEmailID` VARCHAR(50) NULL,
  `BackoutterminationFlag` TINYINT(1) NULL,
  `BackoutterminationNo` VARCHAR(50) NULL,
  `ConfirmationStatus` INT NULL,
  `ConfirmationDate` DATETIME(6) NULL,
  `SpouseName` VARCHAR(50) NULL,
  `SpousePAN` VARCHAR(50) NULL,
  `SpouseMobileNo` VARCHAR(50) NULL,
  `AltMobile` VARCHAR(50) NULL,
  `SpouseEmail` VARCHAR(50) NULL,
  `Nationality` INT NULL,
  `SpouseForeignZipCode` INT NULL,
  `SpouseForeignAddress` VARCHAR(50) NULL,
  `CountryDeputedTo` INT NULL,
  `SpouseCountry` INT NULL,
  `NameDPRecord` VARCHAR(50) NULL,
  `LWD` DATETIME(6) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `ProfilePicture` VARCHAR(100) NULL,
  `Approval` CHAR(2) NOT NULL DEFAULT 1,
  `ConfStatus` VARCHAR(50) NULL,
  `LastWorkingDay` DATETIME(6) NULL,
  `WardNo` VARCHAR(50) NULL,
  `IsM&MEmployee` TINYINT(1) NULL DEFAULT 0,
  `Income` VARCHAR(50) NULL,
  `EmpIncome` DECIMAL(18,0) NULL,
  `LoginToken` VARCHAR(255) NULL,
  `LastSignIn` DATETIME(6) NULL,
  `Pin` VARCHAR(4) NULL,
  `LastUpdatedRole` INT NULL,
  `TaxGroup` INT NULL DEFAULT 1,
  `AttemptCount` INT NULL,
  `IsLocked` INT NULL,
  `IsSeperatedByHR` TINYINT(1) NULL DEFAULT 0,
  `SeperationExecutionDate` DATETIME(6) NULL,
  `IsDefaultLogin` TINYINT(1) NULL DEFAULT 1,
  `EnableSMSEmail` TINYINT(1) NULL DEFAULT 0,
  `AgeGroup` VARCHAR(10) NULL,
  `TaxableIncome` DOUBLE NULL,
  `TaxRegime` VARCHAR(10) NULL,
  `SessionID` VARCHAR(200) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `RelationWithEmployeeMaster` (
  `RelationID` INT NOT NULL AUTO_INCREMENT,
  `Relation` VARCHAR(50) NULL,
  `OtherRelation` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `sequence_id` INT NULL,
  PRIMARY KEY (`RelationID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeNominationDetails` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmployeeID` VARCHAR(50) NULL,
  `NomineeName` VARCHAR(80) NULL,
  `NomineeRelation` INT NULL,
  `NomineePAN` VARCHAR(50) NULL,
  `NomineeAccountNumber` VARCHAR(50) NULL,
  `NomineeEmailID` VARCHAR(50) NULL,
  `NomineeMobileNo` VARCHAR(50) NULL,
  `NomineeAddress` VARCHAR(500) NULL,
  `NomineeNationality` INT NULL,
  `NomineeCountry` INT NULL,
  `NomineeDOB` DATE NULL,
  `PercentageOfShare` DECIMAL(18,0) NULL,
  `GuardianName` VARCHAR(50) NULL,
  `GuardianPAN` VARCHAR(50) NULL,
  `GuardianAadhar` VARCHAR(50) NULL,
  `MinorFlag` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBY` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `IsPrimary` VARCHAR(20) NOT NULL DEFAULT 'False',
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeTransfer` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `OldTokenNo` VARCHAR(50) NULL,
  `NewTokenNo` VARCHAR(50) NULL,
  `NewCompany` VARCHAR(100) NULL,
  `CostCenter` INT NULL,
  `Entity` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeVersion` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `Password` VARCHAR(100) NULL,
  `LoginID` VARCHAR(50) NULL,
  `FirstName` VARCHAR(50) NULL,
  `MiddleName` VARCHAR(50) NULL,
  `LastName` VARCHAR(50) NULL,
  `EmpName` VARCHAR(100) NULL,
  `FatherName` VARCHAR(100) NULL,
  `MaritalStatus` TINYINT(1) NULL,
  `Designation` VARCHAR(100) NULL,
  `OfficialEmailID` VARCHAR(100) NULL,
  `EmailID` VARCHAR(100) NULL,
  `DOB` DATE NULL,
  `DOJ` DATE NULL,
  `Grade` INT NULL,
  `Country` INT NULL,
  `Location` INT NULL,
  `Status` INT NULL,
  `MOSeperation` VARCHAR(50) NULL,
  `DOSeperation` DATE NULL,
  `ResidentialStatus` INT NULL,
  `PersonnelSubarea` VARCHAR(50) NULL,
  `ReasonOfTerminate` LONGTEXT NULL,
  `SBU` INT NULL,
  `Entity` INT NULL,
  `FinancialInstID` INT NULL,
  `BankAccTypeID` INT NULL,
  `AccountNo` VARCHAR(50) NULL,
  `AccountType` INT NULL,
  `Department` INT NULL,
  `PANno` VARCHAR(50) NULL DEFAULT 1,
  `AadharNo` VARCHAR(50) NULL,
  `DepositoryParticipantName` VARCHAR(50) NULL,
  `DepositoryID` INT NULL,
  `DPIDNo` VARCHAR(50) NULL,
  `ClientID` VARCHAR(50) NULL,
  `CommunicationAddress` VARCHAR(2000) NULL,
  `CommunicationPincode` INT NULL,
  `CommunicationFlag` TINYINT(1) NULL,
  `PermanentAddress` VARCHAR(100) NULL,
  `PermanentPincode` INT NULL,
  `PhoneNo` VARCHAR(50) NULL,
  `InsiderEmp` TINYINT(1) NULL,
  `DematAccountType` VARCHAR(50) NULL,
  `CostCenter` INT NULL,
  `Designated` TINYINT(1) NULL,
  `ReportingManager` VARCHAR(50) NULL,
  `ReportingManagerEmailID` VARCHAR(50) NULL,
  `BackoutterminationFlag` TINYINT(1) NULL,
  `BackoutterminationNo` VARCHAR(50) NULL,
  `ConfirmationStatus` INT NULL,
  `ConfirmationDate` DATETIME(6) NULL,
  `SpouseName` VARCHAR(50) NULL,
  `SpousePAN` VARCHAR(50) NULL,
  `SpouseMobileNo` VARCHAR(50) NULL,
  `AltMobile` VARCHAR(50) NULL,
  `SpouseEmail` VARCHAR(50) NULL,
  `Nationality` INT NULL,
  `SpouseForeignAddress` VARCHAR(50) NULL,
  `SpouseForeignZipCode` INT NULL,
  `CountryDeputedTo` INT NULL,
  `SpouseCountry` INT NULL,
  `NameDPRecord` VARCHAR(50) NULL,
  `LWD` DATETIME(6) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  `ProfilePicture` VARCHAR(100) NULL,
  `Approval` CHAR(2) NOT NULL DEFAULT 1,
  `ConfStatus` VARCHAR(50) NULL,
  `LastWorkingDay` DATETIME(6) NULL,
  `WardNo` VARCHAR(50) NULL,
  `VersionNo` INT NOT NULL DEFAULT 0,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeVestingExercise` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmployeeVestingOptionsId` INT NULL,
  `ExercisedOptions` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeVestingExerciseDeleted` (
  `Id` INT NOT NULL,
  `EmployeeVestingOptionsId` INT NULL,
  `ExercisedOptions` INT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EmployeeVestingOptionsMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SchemeVestingId` INT NULL,
  `TokenNumber` VARCHAR(50) NULL,
  `VestingOptions` INT NULL,
  `GrantLedger` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `scheme_id` INT NULL,
  `BonusBalanceOptions` DECIMAL(18,2) NULL,
  `VP` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `EntityEmployee` (
  `Token` VARCHAR(50) NOT NULL,
  `Entity` INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExercisableHistory` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `scheme_id` INT NULL,
  `TokenNumber` VARCHAR(50) NULL,
  `ExercisableOptions` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Exercise` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `Country` VARCHAR(50) NULL,
  `SchemeName` VARCHAR(50) NULL,
  `GrantRegistrationID` VARCHAR(50) NULL,
  `GrantOptionID` VARCHAR(50) NULL,
  `GrantDate` DATETIME(6) NULL,
  `OptionsExercised` VARCHAR(50) NULL,
  `SharesAlloted` VARCHAR(50) NULL,
  `ExercisedDate` DATETIME(6) NULL,
  `ExercisePrice` VARCHAR(50) NULL,
  `ExerciseAmountPaid` VARCHAR(50) NULL,
  `DateOfAllotment` VARCHAR(50) NULL,
  `FMVPrice` VARCHAR(50) NULL,
  `PerquisiteValue` VARCHAR(50) NULL,
  `PerquisiteTaxRate` VARCHAR(50) NULL,
  `PerquisiteTaxPaid` VARCHAR(50) NULL,
  `ModeOfPayment` VARCHAR(50) NULL,
  `VestingDate` DATETIME(6) NULL,
  `VestingPeriodID` VARCHAR(50) NULL,
  `ExerciseNo` VARCHAR(50) NULL,
  `ExerciseID` VARCHAR(50) NULL,
  `AccountNo` VARCHAR(50) NULL,
  `ConfirmationStatus` VARCHAR(50) NULL,
  `DOJ` DATETIME(6) NULL,
  `DOTermination` DATETIME(6) NULL,
  `Department` VARCHAR(50) NULL,
  `EmpDesignation` VARCHAR(50) NULL,
  `Entity` VARCHAR(50) NULL,
  `Grade` VARCHAR(50) NULL,
  `Insider` VARCHAR(50) NULL,
  `SeparationReason` VARCHAR(50) NULL,
  `SBU` VARCHAR(50) NULL,
  `ResidentialStatus` VARCHAR(50) NULL,
  `WardNo` VARCHAR(50) NULL,
  `DepositoryName` VARCHAR(50) NULL,
  `DepositoryParticipatoryName` VARCHAR(50) NULL,
  `Confirmationdate` DATETIME(6) NULL,
  `NameInDPRecord` VARCHAR(50) NULL,
  `Address` VARCHAR(50) NULL,
  `EmailID` VARCHAR(50) NULL,
  `Phone` VARCHAR(50) NULL,
  `PANorGIRNo` VARCHAR(50) NULL,
  `DematType` VARCHAR(50) NULL,
  `DPIDNo` VARCHAR(50) NULL,
  `ClientIDNo` VARCHAR(50) NULL,
  `Location` VARCHAR(50) NULL,
  `LotNo` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `SchemeID` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseChequePaymentLog` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ExerciseID` INT NULL,
  `IFSCCode` VARCHAR(50) NULL,
  `InstrumentNumber` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `ChequeDate` DATETIME(6) NULL,
  `isUTR` TINYINT(1) NULL DEFAULT 0,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `BankName` VARCHAR(50) NULL,
  `AccountNo` VARCHAR(50) NULL,
  `Branch` LONGTEXT NULL,
  `TypeAcc` VARCHAR(50) NULL,
  `Mode` VARCHAR(50) NULL,
  `ChequeImage` LONGTEXT NULL,
  `InstrumentType` VARCHAR(30) NULL,
  `Amount` VARCHAR(50) NULL,
  `AmountInWords` VARCHAR(200) NULL,
  `IsHDFC` TINYINT(1) NOT NULL DEFAULT 0,
  `isPaymentReceived` TINYINT(1) NULL,
  `Remarks` VARCHAR(500) NULL,
  `SplitId` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseChequePaymentLogDeleted` (
  `ID` INT NOT NULL,
  `ExerciseID` INT NULL,
  `IFSCCode` VARCHAR(50) NULL,
  `InstrumentNumber` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `ChequeDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `BankName` VARCHAR(50) NULL,
  `AccountNo` VARCHAR(50) NULL,
  `Branch` LONGTEXT NULL,
  `TypeAcc` VARCHAR(50) NULL,
  `Mode` VARCHAR(50) NULL,
  `ChequeImage` LONGTEXT NULL,
  `InstrumentType` VARCHAR(30) NULL,
  `Amount` VARCHAR(50) NULL,
  `AmountInWords` VARCHAR(200) NULL,
  `IsHDFC` TINYINT(1) NOT NULL,
  `isPaymentReceived` TINYINT(1) NULL,
  `Remarks` VARCHAR(100) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseDateCorrection` (
  `EN` VARCHAR(50) NULL,
  `D` DATE NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseEntries` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `GrantId` INT NULL,
  `NoOfOptions` BIGINT NULL,
  `Tranche` INT NULL,
  `Amount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `Quarter` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseFormMapping` (
  `ExerciseFormMappingID` BIGINT NOT NULL AUTO_INCREMENT,
  `FormID` INT NULL,
  `ExerciseID` INT NULL,
  `FileName` LONGTEXT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ExerciseFormMappingID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseHistory` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExerciseItemId` BIGINT NULL,
  `EmployeeVestingOptionsId` INT NULL,
  `ExerciseDate` DATETIME(6) NULL,
  `ExerciseId` VARCHAR(50) NULL,
  `ExerciseOptions` BIGINT NULL,
  `PerquisiteTax` DECIMAL(18,2) NULL,
  `ExerciseAmount` DECIMAL(18,2) NULL,
  `ExercisePrice` DECIMAL(18,2) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 0,
  `PerquisiteTaxPayable` DECIMAL(18,2) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseHistoryDeleted` (
  `Id` INT NOT NULL,
  `ExerciseItemId` BIGINT NULL,
  `EmployeeVestingOptionsId` INT NULL,
  `ExerciseDate` DATETIME(6) NULL,
  `ExerciseId` VARCHAR(50) NULL,
  `ExerciseOptions` BIGINT NULL,
  `PerquisiteTax` DECIMAL(18,2) NULL,
  `ExerciseAmount` DECIMAL(18,2) NULL,
  `ExercisePrice` DECIMAL(18,2) NULL,
  `IsActive` TINYINT(1) NULL,
  `PerquisiteTaxPayable` DECIMAL(18,2) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseOnlinePaymentLog` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ExerciseID` INT NULL,
  `BankName` VARCHAR(50) NULL,
  `TransactionRefNumber` VARCHAR(50) NULL,
  `StatusMessage` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `StatusDate` DATETIME(6) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  `Mode` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseReport` (
  `SchemeTitle` VARCHAR(50) NOT NULL,
  `EmployeeID` VARCHAR(50) NOT NULL,
  `EmployeeName` VARCHAR(50) NOT NULL,
  `GrantDate` DATETIME(6) NOT NULL,
  `GrantoptionId` VARCHAR(50) NOT NULL,
  `ExerciseNo` VARCHAR(50) NULL,
  `ExercisedId` VARCHAR(50) NOT NULL,
  `VestingDate` DATETIME(6) NOT NULL,
  `ExercisedDate` DATETIME(6) NOT NULL,
  `AllottmentDate` DATETIME(6) NOT NULL,
  `GrantLegId` INT NOT NULL,
  `PaymentMode` VARCHAR(50) NOT NULL,
  `ExercisePrice` VARCHAR(50) NOT NULL,
  `FMVPrice` DOUBLE NOT NULL,
  `PerqTaxRate` DOUBLE NULL,
  `ExercisedQuantity` DECIMAL(18,10) NULL,
  `SharesAlloted` VARCHAR(50) NULL,
  `PerqstValue` VARCHAR(50) NULL,
  `PerqstPayable` VARCHAR(50) NULL,
  `Exercise_Amount` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ExerciseReversalLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExerciseNumber` VARCHAR(50) NULL,
  `ReversedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Exerciseable_Report` (
  `Scheme_Name` VARCHAR(50) NULL,
  `Grant_Registration_Id` VARCHAR(50) NULL,
  `Employee_Id` INT NULL,
  `Employee_Name` VARCHAR(50) NULL,
  `Grant_Option_Id` VARCHAR(50) NULL,
  `Grant_Date` DATE NULL,
  `Exercise_Price` DECIMAL(18,10) NULL,
  `Status` VARCHAR(50) NULL,
  `Options_Granted` DOUBLE NULL,
  `Options_Vested` INT NULL,
  `Options_UnVested` INT NULL,
  `Options_Exercised` INT NULL,
  `Options_Cancelled` INT NULL,
  `Options_Lapsed` INT NULL,
  `scheme_id` INT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FAQCategory` (
  `CategoryID` INT NOT NULL AUTO_INCREMENT,
  `CategoryName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`CategoryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FAQMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `RoleID` INT NULL,
  `FAQID` INT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FAQMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `CategoryID` INT NULL,
  `Question` LONGTEXT NULL,
  `Answer` LONGTEXT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FMVDetails` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `OpeningPrice` DECIMAL(18,2) NULL,
  `ClosingPrice` DECIMAL(18,2) NULL,
  `FMV` DECIMAL(18,2) NULL,
  `Type` VARCHAR(3) NULL,
  `FMVDate` DATE NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FMVStatic` (
  `FMV` DECIMAL(18,2) NOT NULL,
  `IsActive` TINYINT(1) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FYEndWindowClosure` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `StartDate` DATETIME(6) NULL,
  `EndDate` DATETIME(6) NULL,
  `MEssage` LONGTEXT NULL,
  `isActive` TINYINT(1) NULL,
  `IsClosable` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FeedbackLog` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NULL,
  `Rating` INT NULL,
  `RatingInWords` VARCHAR(50) NULL,
  `Comment` LONGTEXT NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `Browser` VARCHAR(100) NULL,
  `Device` VARCHAR(100) NULL,
  `Screen` VARCHAR(100) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FinancialInstMaster` (
  `FinancialInstID` INT NOT NULL AUTO_INCREMENT,
  `FinancialInstitutionName` VARCHAR(100) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`FinancialInstID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FinancialMonthOrder` (
  `Sr` INT NOT NULL AUTO_INCREMENT,
  `Month` INT NULL,
  PRIMARY KEY (`Sr`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SchemeMaster` (
  `SchemeID` INT NOT NULL AUTO_INCREMENT,
  `SchemeCode` VARCHAR(100) NULL,
  `SchemeName` VARCHAR(50) NULL,
  `VestingMonths` DECIMAL(18,0) NULL,
  `ExercisePrice` DECIMAL(18,2) NULL,
  `BonusPercent` DECIMAL(18,0) NULL,
  `SchemeValidFrom` CHAR(1) NULL,
  `FieldForDOSeparation` VARCHAR(3) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `GrantDate` DATE NULL,
  `BonusDate` DATE NULL,
  `ResidueOptionAdjustment` VARCHAR(1) NULL,
  `NoOfRSU` INT NULL,
  `BonusType` VARCHAR(10) NULL,
  `MinimumOptions` INT NULL,
  `GrantType` VARCHAR(10) NULL,
  `isDiscard` TINYINT(1) NULL DEFAULT 0,
  `SchemeVestingDate` DATETIME(6) NULL,
  `BonusRatio1` INT NULL,
  `BonusRatio2` INT NULL,
  `IsOldScheme` TINYINT(1) NULL DEFAULT 1,
  `FairValue` DOUBLE NULL,
  PRIMARY KEY (`SchemeID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FinancialYearwiseForfeiture` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `FinancialYearId` INT NULL,
  `Tranche` INT NULL,
  `SchemeId` INT NULL,
  `Discount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SchemeVestingMapping` (
  `SchemeVestingID` INT NOT NULL AUTO_INCREMENT,
  `SchemeID` INT NULL,
  `Months` DECIMAL(18,0) NULL,
  `VestingDate` DATETIME(6) NULL,
  `LapseDate` DATETIME(6) NULL,
  `Percentage` DECIMAL(18,2) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`SchemeVestingID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FinancialYearwiseGrantDiscount` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `FinancialYearId` INT NULL,
  `SchemeVestingId` INT NULL,
  `Discount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FmvMailer` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Email` VARCHAR(150) NULL,
  `IsSent` TINYINT(1) NULL,
  `ResponseMessage` VARCHAR(200) NULL,
  `SentDate` VARCHAR(50) NULL,
  `NSEResponse` LONGTEXT NULL,
  `BSEResponse` LONGTEXT NULL,
  `TYPE` VARCHAR(100) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAEducation` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `InstName` VARCHAR(400) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAEducationEmploymentDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `InstName` VARCHAR(400) NULL,
  `PastEmpName` VARCHAR(400) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAEmploymentDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `PastEmpName` VARCHAR(400) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAHeader` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TokenId` VARCHAR(50) NULL,
  `FormCCreatedDate` DATETIME(6) NULL,
  `FormCSubmittedDate` DATETIME(6) NULL,
  `FormCLastDesignatedDate` DATETIME(6) NULL,
  `FormExpiryDate` DATETIME(6) NULL,
  `IsActive` INT NULL DEFAULT 0,
  `IsMailSend` TINYINT(1) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifyBy` VARCHAR(50) NULL,
  `ModifyDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAImmediateRelativeDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(400) NULL,
  `MobNo` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `Relationship` VARCHAR(200) NULL,
  `TypeOfSecurity` VARCHAR(200) NULL,
  `DPOrCLID` VARCHAR(200) NULL,
  `SecPhy` VARCHAR(200) NULL,
  `SecDemat` VARCHAR(200) NULL,
  `SecTotal` VARCHAR(200) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormAReport` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmpName` VARCHAR(400) NULL,
  `Email` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `EmpDOB` DATETIME(6) NULL,
  `DIN` VARCHAR(200) NULL,
  `Designation` VARCHAR(200) NULL,
  `EmpCode` VARCHAR(200) NULL,
  `CompName` VARCHAR(400) NULL,
  `MobNo` VARCHAR(20) NULL,
  `Address` VARCHAR(400) NULL,
  `Signature` LONGTEXT NULL,
  `CreatedBy` VARCHAR(200) NULL,
  `ReportName` VARCHAR(400) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `FormAId` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormASecurityDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TypeOfSecurity` VARCHAR(400) NULL,
  `DPOrCLID` VARCHAR(200) NULL,
  `SecPhy` VARCHAR(200) NULL,
  `SecDemat` VARCHAR(200) NULL,
  `SecTotal` VARCHAR(200) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormATrustedRelativeDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(400) NULL,
  `MobNo` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `Relationship` VARCHAR(200) NULL,
  `TypeOfSecurity` VARCHAR(200) NULL,
  `DPOrCLID` VARCHAR(200) NULL,
  `SecPhy` VARCHAR(200) NULL,
  `SecDemat` VARCHAR(200) NULL,
  `SecTotal` VARCHAR(200) NULL,
  `ReportID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormEEmailLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Token` VARCHAR(50) NULL,
  `EmailId` VARCHAR(500) NULL,
  `FormEid` VARCHAR(50) NULL,
  `Description` LONGTEXT NULL,
  `Createddate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormEHeader` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(200) NULL,
  `FormECreatedDate` DATETIME(6) NULL,
  `FormESubmitedDate` DATETIME(6) NULL,
  `FormEExpiryDate` DATETIME(6) NULL,
  `Isactive` INT NULL,
  `IsMailSend` TINYINT(1) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifyBy` VARCHAR(100) NULL,
  `ModifyDate` DATETIME(6) NULL,
  `uniqueno` INT NULL,
  `ReminderMail` INT NULL,
  `ReminderDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormEImmediateRelativeDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(400) NULL,
  `MobNo` VARCHAR(50) NULL,
  `Relationship` VARCHAR(200) NULL,
  `SecApril` VARCHAR(50) NULL,
  `SecMarchBought` VARCHAR(50) NULL,
  `SecMarchSold` VARCHAR(50) NULL,
  `SecMarch` VARCHAR(50) NULL,
  `DPOrCLID` VARCHAR(200) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `ReportID` INT NULL,
  `FormEID` VARCHAR(20) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormEReport` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmpName` VARCHAR(400) NULL,
  `Email` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `DIN` VARCHAR(200) NULL,
  `Designation` VARCHAR(200) NULL,
  `EmpCode` VARCHAR(200) NULL,
  `CompName` VARCHAR(400) NULL,
  `Address` VARCHAR(400) NULL,
  `Signature` LONGTEXT NULL,
  `CreatedBy` VARCHAR(200) NULL,
  `ReportName` VARCHAR(400) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `RegulatoryDeclaration` TINYINT(1) NULL,
  `ContraTradeDeclaration` TINYINT(1) NULL,
  `DiscloseDeclaration` TINYINT(1) NULL,
  `Remarks` LONGTEXT NULL,
  `FormEID` VARCHAR(20) NULL,
  `uniqueno` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormETrustedRelativeDetail` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(400) NULL,
  `MobNo` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `Relationship` VARCHAR(200) NULL,
  `TypeOfSecurity` VARCHAR(200) NULL,
  `DPOrCLID` VARCHAR(200) NULL,
  `SecPhy` VARCHAR(200) NULL,
  `SecDemat` VARCHAR(200) NULL,
  `SecTotal` VARCHAR(200) NULL,
  `ReportID` INT NULL,
  `FormEID` VARCHAR(20) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `FormsMaster` (
  `FormID` INT NOT NULL AUTO_INCREMENT,
  `FormName` VARCHAR(100) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`FormID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLCode` VARCHAR(50) NULL,
  `GLAccount` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLEntryMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLId` INT NOT NULL,
  `GLEntryTypeId` INT NOT NULL,
  `Type` VARCHAR(10) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLStatusMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLStatus` VARCHAR(20) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLEntries` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLEntryMapId` INT NULL,
  `GLStatusId` INT NULL,
  `Amount` DECIMAL(18,2) NULL,
  `IsPushedToSAP` TINYINT(1) NULL DEFAULT 0,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(10) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(10) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GLEntriesLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GLEntryId` INT NULL,
  `StatusChangedTo` INT NULL,
  `CreatedBy` VARCHAR(10) NULL,
  `CreatedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantAdditionalMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `GrantID` INT NULL,
  `AdditionalAmount` DECIMAL(18,0) NULL,
  `Reason` VARCHAR(100) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantConsolidatedReport` (
  `Scheme_Name` VARCHAR(50) NOT NULL,
  `Grant_Registration_Id` VARCHAR(50) NOT NULL,
  `Grant_Date` DATETIME(6) NOT NULL,
  `Exercise_Price` DOUBLE NOT NULL,
  `Options_Granted` VARCHAR(50) NOT NULL,
  `Options_Vested` VARCHAR(50) NOT NULL,
  `Options_UnVested` VARCHAR(50) NOT NULL,
  `Options_Exercised` VARCHAR(50) NOT NULL,
  `Options_Cancelled` VARCHAR(50) NOT NULL,
  `Options_Lapsed` VARCHAR(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantDiscountDump` (
  `S` DATE NULL,
  `v1` DOUBLE NULL,
  `v2` DOUBLE NULL,
  `v3` DOUBLE NULL,
  `v4` DOUBLE NULL,
  `v5` DOUBLE NULL,
  `fv1` DOUBLE NULL,
  `fv2` DOUBLE NULL,
  `fv3` DOUBLE NULL,
  `fv4` DOUBLE NULL,
  `fv5` DOUBLE NULL,
  `op1` BIGINT NULL,
  `op2` BIGINT NULL,
  `op3` BIGINT NULL,
  `op4` BIGINT NULL,
  `op5` BIGINT NULL,
  `fy1` VARCHAR(50) NULL,
  `fy2` VARCHAR(50) NULL,
  `fy3` VARCHAR(50) NULL,
  `fy4` VARCHAR(50) NULL,
  `fy5` VARCHAR(50) NULL,
  `fy6` VARCHAR(50) NULL,
  `fy7` VARCHAR(50) NULL,
  `fy1v1` DOUBLE NULL,
  `fy2v1` DOUBLE NULL,
  `fy3v1` DOUBLE NULL,
  `fy4v1` DOUBLE NULL,
  `fy5v1` DOUBLE NULL,
  `fy6v1` DOUBLE NULL,
  `fy7v1` DOUBLE NULL,
  `fy1v2` DOUBLE NULL,
  `fy2v2` DOUBLE NULL,
  `fy3v2` DOUBLE NULL,
  `fy4v2` DOUBLE NULL,
  `fy5v2` DOUBLE NULL,
  `fy6v2` DOUBLE NULL,
  `fy7v2` DOUBLE NULL,
  `fy1v3` DOUBLE NULL,
  `fy2v3` DOUBLE NULL,
  `fy3v3` DOUBLE NULL,
  `fy4v3` DOUBLE NULL,
  `fy5v3` DOUBLE NULL,
  `fy6v3` DOUBLE NULL,
  `fy7v3` DOUBLE NULL,
  `fy1v4` DOUBLE NULL,
  `fy2v4` DOUBLE NULL,
  `fy3v4` DOUBLE NULL,
  `fy4v4` DOUBLE NULL,
  `fy5v4` DOUBLE NULL,
  `fy6v4` DOUBLE NULL,
  `fy7v4` DOUBLE NULL,
  `fy1v5` DOUBLE NULL,
  `fy2v5` DOUBLE NULL,
  `fy3v5` DOUBLE NULL,
  `fy4v5` DOUBLE NULL,
  `fy5v5` DOUBLE NULL,
  `fy6v5` DOUBLE NULL,
  `fy7v5` DOUBLE NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantLetters` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Token` VARCHAR(20) NULL,
  `GrantYear` VARCHAR(10) NULL,
  `Path` LONGTEXT NULL,
  `UploadDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantMaster` (
  `GrantID` INT NOT NULL AUTO_INCREMENT,
  `GrantCode` VARCHAR(50) NULL,
  `GrantName` VARCHAR(50) NULL,
  `TotalGrantAmount` DECIMAL(18,0) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`GrantID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `GrantSummaryReport` (
  `Scheme Name` VARCHAR(50) NULL,
  `Grant Registration Id` VARCHAR(50) NULL,
  `Employee Id` VARCHAR(50) NULL,
  `Employee Name` VARCHAR(50) NULL,
  `Grant Option Id` VARCHAR(50) NULL,
  `Grant Date` DATETIME(6) NULL,
  `Exercise Price` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `Options Granted` VARCHAR(50) NULL,
  `Options Vested` VARCHAR(50) NULL,
  `Options UnVested` VARCHAR(50) NULL,
  `Options Exercised` VARCHAR(50) NULL,
  `Options Cancelled` VARCHAR(50) NULL,
  `Options Lapsed` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `HelosmsAPIResponse` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `PhoneNo` VARCHAR(20) NULL,
  `TemplateID` VARCHAR(30) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `Response` VARCHAR(1000) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Helosmslogs` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `PhoneNo` VARCHAR(20) NULL,
  `Sender` VARCHAR(20) NULL,
  `TemplateID` VARCHAR(30) NULL,
  `Unicode` TINYINT(1) NULL,
  `msg_type` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `isSent` TINYINT(1) NULL,
  `Message` VARCHAR(2000) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ISIN` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ISIN` VARCHAR(50) NULL,
  `SecurityName` VARCHAR(50) NULL,
  `Quantity` INT NULL,
  `QuantityInWords` VARCHAR(200) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ITAgeCategoryMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AgeCode` VARCHAR(50) NULL,
  `AgeName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ITCalculation` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `RegimeId` INT NULL,
  `AgeCatId` INT NULL,
  `TypeId` INT NULL,
  `FromAmount` DOUBLE NULL,
  `ToAmount` DOUBLE NULL,
  `SlabRatePercent` DOUBLE NULL,
  `PreviousSlabAmount` DOUBLE NULL,
  `PreviousSlabTax` DOUBLE NULL,
  `PreviousSlabSurcharge` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ITCalculationTypeMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CalculationFor` VARCHAR(50) NULL,
  `CalculationCode` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ITRegimeMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Regime` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ImmediateRelative` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmployeeToken` VARCHAR(50) NULL,
  `RelativeName` VARCHAR(50) NULL,
  `RelativeEmail` VARCHAR(50) NULL,
  `RelativePAN` VARCHAR(50) NULL,
  `RelationID` INT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `isMinor` TINYINT(1) NULL DEFAULT 0,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ViolationStatus` (
  `ViolationStatusID` INT NOT NULL AUTO_INCREMENT,
  `ViolationStatusName` VARCHAR(50) NULL,
  PRIMARY KEY (`ViolationStatusID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `KarvyAskForDeclaration` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DPID` VARCHAR(50) NULL,
  `CLID` VARCHAR(50) NULL,
  `Name` VARCHAR(50) NULL,
  `JT1` VARCHAR(50) NULL,
  `JT2` VARCHAR(50) NULL,
  `MCode` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  `TransactionDate` DATETIME(6) NULL,
  `TransactionAmount` VARCHAR(50) NULL,
  `TransactionEndDate` DATETIME(6) NULL,
  `Bought` VARCHAR(50) NULL,
  `Sold` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `Remark` LONGTEXT NULL,
  `ViolationType` VARCHAR(50) NULL,
  `ViolationStatusID` INT NULL,
  `RID` INT NULL,
  `EmpID` VARCHAR(50) NULL,
  `RelID` VARCHAR(50) NULL,
  `RelPAN` VARCHAR(50) NULL,
  `RelName` VARCHAR(100) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `KarvyComparisionReport` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `DPID` VARCHAR(50) NULL,
  `CLID` VARCHAR(50) NULL,
  `Name` VARCHAR(50) NULL,
  `JT1` VARCHAR(50) NULL,
  `JT2` VARCHAR(50) NULL,
  `MCode` VARCHAR(50) NULL,
  `PAN_No` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `KarvyTransaction` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ComarisionID` INT NULL,
  `TransactionDate` DATETIME(6) NULL,
  `TransactionAmount` VARCHAR(50) NULL,
  `Bought` VARCHAR(50) NULL,
  `Sold` VARCHAR(50) NULL,
  `TransactionEndDate` DATETIME(6) NULL,
  `TransactionEndAmount` VARCHAR(50) NULL,
  `Holding` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `L_ALERTLOG` (
  `PKID` BIGINT NOT NULL AUTO_INCREMENT,
  `ALERTDATE` DATE NOT NULL,
  `ALTERTTIMESTAMP` DATETIME(6) NOT NULL,
  `ALERTTYPE` VARCHAR(10) NOT NULL,
  `FUNCTIONMODULE` VARCHAR(20) NOT NULL,
  `STATUS` VARCHAR(10) NOT NULL,
  `PROCESSUSER` CHAR(10) NOT NULL,
  `TOKEN` VARCHAR(20) NOT NULL,
  `MESSAGE` VARCHAR(500) NULL,
  `EF1` VARCHAR(100) NULL,
  `SYSTEMIP` VARCHAR(15) NULL,
  `SYSTEMNAME` VARCHAR(100) NULL,
  PRIMARY KEY (`PKID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Lapse` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `GrantDate` DATETIME(6) NULL,
  `GrantRegistration` VARCHAR(50) NULL,
  `GrantOptionID` VARCHAR(50) NULL,
  `ExpiryDate` DATETIME(6) NULL,
  `OptionsLapsed` VARCHAR(50) NULL,
  `GrandTotal` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LapseReport` (
  `Scheme_Title` VARCHAR(50) NOT NULL,
  `Employee_Id` VARCHAR(50) NOT NULL,
  `Employee_Name` VARCHAR(50) NOT NULL,
  `Status` VARCHAR(50) NOT NULL,
  `Grant_Registration` VARCHAR(50) NOT NULL,
  `Grant_Op_Id` VARCHAR(50) NOT NULL,
  `Grant_Date` DATETIME(6) NOT NULL,
  `Expiry_Date` DATETIME(6) NOT NULL,
  `Exercise_Price` DOUBLE NOT NULL,
  `Options_Lapsed` VARCHAR(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LapsedEntries` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `GrantId` INT NULL,
  `NoOfOptions` BIGINT NULL,
  `Tranche` INT NULL,
  `Amount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LapsedReport` (
  `Scheme Title` VARCHAR(50) NULL,
  `Employee Id` VARCHAR(50) NULL,
  `Employee Name` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `Grant Registration` VARCHAR(50) NULL,
  `Grant Op Id` VARCHAR(50) NULL,
  `Grant Date` DATETIME(6) NULL,
  `Expiry Date` DATETIME(6) NULL,
  `Exercise Price` DECIMAL(28,0) NULL,
  `Options Lapsed` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Login` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(50) NULL,
  `Password` VARCHAR(50) NULL,
  `LastLogin` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LoginHistory` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` LONGTEXT NULL,
  `AuthToken` LONGTEXT NULL,
  `MESOPAppVersion` VARCHAR(50) NULL,
  `Platform` LONGTEXT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `SessionExpire` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `Manufacturer` VARCHAR(50) NULL,
  `Model` VARCHAR(50) NULL,
  `OS` VARCHAR(50) NULL,
  `OSVersion` VARCHAR(50) NULL,
  `Browser` VARCHAR(50) NULL,
  `BrowserVersion` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LotMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `LotId` INT NULL,
  `ExerciseId` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LotMappingDeleted` (
  `Id` INT NOT NULL,
  `LotId` INT NULL,
  `ExerciseId` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `LotMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `LotName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedOn` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL DEFAULT 'Open',
  `FromDate` DATE NULL,
  `ToDate` DATE NULL,
  `IsPayInGenerated` TINYINT(1) NULL DEFAULT 0,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Maintenance` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StartDate` DATETIME(6) NOT NULL,
  `EndDate` DATETIME(6) NOT NULL,
  `IsClosable` TINYINT(1) NOT NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Message` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Subject` VARCHAR(50) NULL,
  `Message` LONGTEXT NULL,
  `SenderID` VARCHAR(50) NOT NULL,
  `FileAttachment` VARCHAR(50) NULL,
  `ParentMessageID` INT NULL,
  `RootMessageID` INT NULL,
  `SessionID` VARCHAR(100) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `Status` CHAR(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MessageReceiver` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `MessageID` INT NULL,
  `ReceiverID` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MessageTracker` (
  `MsgID` INT NOT NULL,
  `UniqueID` VARCHAR(50) NOT NULL,
  `Status` CHAR(1) NULL,
  PRIMARY KEY (`UniqueID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MnMStocks` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Date` DATE NULL,
  `OpenPrice` DECIMAL(18,2) NULL,
  `HighPrice` DECIMAL(18,2) NULL,
  `LowPrice` DECIMAL(18,2) NULL,
  `CurrentClosePrice` DECIMAL(18,2) NULL,
  `Volume` BIGINT NULL,
  `ScripCode` INT NULL,
  `BidPrice` DECIMAL(18,2) NULL,
  `OfferPrice` DECIMAL(18,2) NULL,
  `BidQty` INT NULL,
  `OfferQty` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ModeOfSeperation` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(200) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ModuleHitCount` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ModuleID` INT NULL,
  `TokenNumber` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `SessionID` LONGTEXT NULL,
  `IsActive` TINYINT(1) NULL,
  `StartTime` DATETIME(6) NULL,
  `EndTime` DATETIME(6) NULL,
  `ScreenID` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ModuleMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ModuleName` VARCHAR(200) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MriseAPILog` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `Body` LONGTEXT NULL,
  `RespStatus` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MriseNotifications` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Activity` VARCHAR(50) NULL,
  `Identifier` VARCHAR(50) NULL,
  `IsActionable` TINYINT(1) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `Content` LONGTEXT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MrisePaymentPending` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NULL,
  `ExerciseNumber` VARCHAR(50) NULL,
  `Identifier` VARCHAR(50) NULL,
  `SentDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `MuhuratTrading` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `NSEOpening` DECIMAL(18,2) NULL,
  `NSEClosing` DECIMAL(18,2) NULL,
  `NSEVolume` BIGINT NULL,
  `BSEOpening` DECIMAL(18,2) NULL,
  `BSEClosing` DECIMAL(18,2) NULL,
  `FMV` DECIMAL(18,2) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `NSE` (
  `Date` DATE NULL,
  `Open` DECIMAL(18,2) NULL,
  `High` DECIMAL(18,2) NULL,
  `Low` DECIMAL(18,2) NULL,
  `Close` DECIMAL(18,2) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `NSEHolidays` (
  `Date` DATE NULL,
  `Day` VARCHAR(50) NULL,
  `Description` VARCHAR(100) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Nationality` (
  `CountryID` INT NOT NULL AUTO_INCREMENT,
  `CountryCode` VARCHAR(50) NULL,
  `CountryName` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`CountryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `NominationSchemeMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `RSUGrantId` INT NULL,
  `NomineeId` INT NULL,
  `Percent` DOUBLE NULL,
  `Status` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `NonAcknowledgedDocumentsMailer` (
  `NA_Doc_ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NOT NULL,
  `Mailer_Type` INT NOT NULL,
  `Mailer_SenderDate` DATE NOT NULL,
  `DocID` INT NOT NULL,
  `DocTypeID` INT NOT NULL,
  `DocName` VARCHAR(50) NOT NULL,
  `isActive` TINYINT(1) NOT NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `CreatedBy` VARCHAR(50) NULL DEFAULT 'System',
  `ModifiedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `isMailSent` TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`NA_Doc_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Notification` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Notification` VARCHAR(100) NULL,
  `Type` VARCHAR(50) NULL,
  `ForSpecficDate` DATETIME(6) NULL,
  `ForUser` INT NULL,
  `ForRole` INT NULL,
  `ForAll` TINYINT(1) NULL,
  `IsViewed` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PagePopupMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Page` VARCHAR(50) NULL,
  `PopupId` INT NULL,
  `ValidFrom` DATE NULL,
  `ValidTo` DATE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUBankMaster` (
  `BankName` VARCHAR(100) NULL,
  `BankCode` VARCHAR(50) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUErrors` (
  `ErrorCode` VARCHAR(50) NULL,
  `Error` VARCHAR(50) NULL,
  `ErrorDescription` VARCHAR(1000) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  `DisplayError` VARCHAR(1000) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUJobLog` (
  `Id` INT NULL,
  `JobName` VARCHAR(150) NULL,
  `LastRunDate` DATETIME(6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUMerchantsMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EntityId` INT NULL,
  `PayUMerchantId` INT NULL,
  `AccountHolderName` VARCHAR(150) NULL,
  `BankName` VARCHAR(250) NULL,
  `AccountNumber` VARCHAR(50) NULL,
  `IFSCCode` VARCHAR(25) NULL,
  `MICRCode` CHAR(25) NULL,
  `PaymentType` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUModeMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ModeCode` VARCHAR(50) NULL,
  `ModeName` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUResponsePageError` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TransactionId` VARCHAR(50) NULL,
  `Error` VARCHAR(2000) NULL,
  `Timestamp` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUSplitTransactions` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `PTId` INT NULL,
  `MerchantMapId` INT NULL,
  `SubTransactionId` VARCHAR(30) NULL,
  `SubPaymentId` VARCHAR(30) NULL,
  `Amount` DOUBLE NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `IsDeposited` TINYINT(1) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `ReleasedSuccess` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayUStatusMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `PayUCode` VARCHAR(50) NULL,
  `PayUStatus` VARCHAR(250) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PaymentGatewayMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EntityID` INT NULL,
  `GatewayName` VARCHAR(50) NULL,
  `WorkingKey` VARCHAR(50) NULL,
  `PaymentGatewayURL` VARCHAR(50) NULL,
  `InternetPaymentCharges` DECIMAL(18,0) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PaymentTransactionDetails` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `PTId` INT NOT NULL,
  `TransactionInitiatedDate` DATETIME(6) NULL,
  `TransactionCompleteDate` DATETIME(6) NULL,
  `bankcode` VARCHAR(50) NULL,
  `PG_TYPE` VARCHAR(50) NULL,
  `bank_ref_num` VARCHAR(50) NULL,
  `unmappedstatus` VARCHAR(50) NULL,
  `mode` VARCHAR(50) NULL,
  `RequestHash` LONGTEXT NULL,
  `ResponseHash` LONGTEXT NULL,
  `Mihpayid` VARCHAR(50) NULL,
  `MercValue` LONGTEXT NULL,
  `ResponseAmount` DOUBLE NULL,
  `Error` VARCHAR(500) NULL,
  `ResponseError` LONGTEXT NULL,
  `CardNo` VARCHAR(50) NULL,
  `ExpectedResponsehashStr` LONGTEXT NULL,
  `ResponseRaw` LONGTEXT NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PaymentTransactionMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExerciseNumber` VARCHAR(50) NULL,
  `PaymentType` VARCHAR(10) NULL,
  `TransactionId` VARCHAR(50) NULL,
  `Amount` DOUBLE NULL,
  `AdditionalCharges` DOUBLE NULL,
  `IsConfirmed` TINYINT(1) NULL,
  `ConfirmedDate` DATETIME(6) NULL,
  `IsSplit` TINYINT(1) NULL,
  `SplitDate` DATETIME(6) NULL,
  `IsReleased` TINYINT(1) NULL,
  `ReleasedDate` DATETIME(6) NULL,
  `PayUTransactionStatus` VARCHAR(2) NULL,
  `Status` VARCHAR(50) NULL,
  `PaymentId` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `SplitReq` VARCHAR(2000) NULL,
  `SplitResp` VARCHAR(2000) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PayrollMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GroupCo` VARCHAR(50) NULL,
  `DE` VARCHAR(50) NULL,
  `SrNo` VARCHAR(50) NULL,
  `ApplicationFormNo` VARCHAR(50) NULL,
  `ExerciseNo` VARCHAR(50) NULL,
  `ExerciseID` VARCHAR(50) NULL,
  `EmpID` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `LotNo` VARCHAR(50) NULL,
  `EmpAddress` VARCHAR(50) NULL,
  `EmpPAN` VARCHAR(50) NULL,
  `ResidentialStatus` VARCHAR(50) NULL,
  `SchemeTitle` VARCHAR(50) NULL,
  `GrantOptionID` VARCHAR(50) NULL,
  `VestingDate` DATETIME(6) NULL,
  `ExerciseDate` DATETIME(6) NULL,
  `ExerciseDOR` DATETIME(6) NULL,
  `FMV` VARCHAR(50) NULL,
  `ExercisedOptions` VARCHAR(50) NULL,
  `ExercisePrice` VARCHAR(50) NULL,
  `ExerciseAmountPayable` VARCHAR(50) NULL,
  `ExerciseAmountPaid` VARCHAR(50) NULL,
  `ExerciseChequeNo` VARCHAR(50) NULL,
  `ExerciseChequeDate` DATETIME(6) NULL,
  `BankName` VARCHAR(50) NULL,
  `BankBranch` VARCHAR(50) NULL,
  `EmpAccountNo` VARCHAR(50) NULL,
  `ExerciseDOCreditReceived` DATETIME(6) NULL,
  `PerquisiteTaxPayable` VARCHAR(50) NULL,
  `PerquisiteTaxPaid` VARCHAR(50) NULL,
  `PerquisiteTaxChequeNo` VARCHAR(50) NULL,
  `PerquisiteTaxChequeDate` VARCHAR(50) NULL,
  `PerquisiteTaxDOCreditReceived` DATETIME(6) NULL,
  `DepositoryName` VARCHAR(50) NULL,
  `DPName` VARCHAR(50) NULL,
  `DepositoryID` VARCHAR(50) NULL,
  `ClientID` VARCHAR(50) NULL,
  `Remark` LONGTEXT NULL,
  `FirstVesting` VARCHAR(50) NULL,
  `SecVesting` VARCHAR(50) NULL,
  `ThirdVesting` VARCHAR(50) NULL,
  `FourVesting` VARCHAR(50) NULL,
  `FiveVesting` VARCHAR(50) NULL,
  `GrantVestPeriodID` VARCHAR(50) NULL,
  `ContactNo` VARCHAR(50) NULL,
  `EmailID` VARCHAR(50) NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `isActive` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PopupButtonClicked` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TokenNo` VARCHAR(50) NULL,
  `PopupId` INT NULL,
  `ButtonId` INT NULL,
  `Page` INT NULL,
  `Timestamp` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PopupButtons` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Button` VARCHAR(50) NULL,
  `PopupId` INT NULL,
  `Action` VARCHAR(10) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PopupMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(50) NULL,
  `Message` VARCHAR(1000) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PreClearance` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `UserId` VARCHAR(50) NULL,
  `NoOfShares` INT NULL,
  `Status` CHAR(10) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ApprovalDate` DATETIME(6) NULL,
  `ApprovalBy` VARCHAR(50) NULL,
  `PermanentAddress` VARCHAR(500) NULL,
  `DepositoryName` VARCHAR(200) NULL,
  `DPIDNo` INT NULL,
  `DepositoryParticipantsName` VARCHAR(200) NULL,
  `ClientID` INT NULL,
  `SharedAlloted` VARCHAR(500) NULL,
  `PendingShares` VARCHAR(500) NULL,
  `SharesCleared` VARCHAR(500) NULL,
  `BalanceNotApproved` VARCHAR(500) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Proc_CancellationReport` (
  `SchemeName` VARCHAR(50) NULL,
  `EmpID` VARCHAR(50) NULL,
  `EmployeeName` VARCHAR(50) NULL,
  `GrantRegistrationId` VARCHAR(50) NULL,
  `GrantOptionId` VARCHAR(50) NULL,
  `empvestingid` INT NULL,
  `GrantDate` DATE NULL,
  `Status` VARCHAR(50) NULL,
  `VestingDate` DATE NULL,
  `ExpiryDate` DATE NULL,
  `CancellationDate` DATE NULL,
  `OptionsCancelled` INT NULL,
  `ReasonForCancellation` VARCHAR(50) NULL,
  `OptionsCancelledAsVestedUnVested` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Proc_GrantSummaryData` (
  `SchemeID` TINYINT NULL,
  `SchemeName` VARCHAR(50) NULL,
  `GrantRegistrationId` VARCHAR(50) NULL,
  `EmpID` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `GrantOptionId` VARCHAR(50) NULL,
  `GrantDate` DATE NULL,
  `BonusPercent` VARCHAR(50) NULL,
  `ExercisePrice` DECIMAL(18,10) NULL,
  `Status` VARCHAR(50) NULL,
  `OptionsGranted` INT NULL,
  `OptionsVested` INT NULL,
  `OptionsUnVested` INT NULL,
  `OptionsExercised` INT NULL,
  `OptionsCancelled` INT NULL,
  `OptionsLapsed` INT NULL,
  `SBU` VARCHAR(50) NULL,
  `Entity` VARCHAR(50) NULL,
  `AccountNo` VARCHAR(50) NULL,
  `ClientID` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ProfileFieldDesc` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ProfileFields` VARCHAR(50) NULL,
  `Description` VARCHAR(100) NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `PushNotification` (
  `PushNotificationId` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(2000) NOT NULL,
  `body` VARCHAR(2000) NOT NULL,
  `NotificationSendUserID` INT NULL,
  `NotificationSendToUserID` INT NOT NULL,
  `Description` VARCHAR(2000) NULL,
  `IsRead` TINYINT(1) NOT NULL,
  `CreatedDate` DATETIME(6) NOT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `isInApp` TINYINT(1) NULL,
  `isPush` TINYINT(1) NULL,
  `isPushed` TINYINT(1) NULL,
  `isViewed` TINYINT(1) NULL,
  `isEmail` TINYINT(1) NULL,
  `DeviceNumber` VARCHAR(50) NULL,
  PRIMARY KEY (`PushNotificationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `RSUGrantMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NULL,
  `SchemeID` INT NULL,
  `OptionsGranted` DECIMAL(18,2) NULL,
  `OfferedPrice` DECIMAL(18,2) NULL,
  `BonusShareAllocation` INT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `AllocationDate` DATE NULL,
  `GrantOptionId` VARCHAR(50) NOT NULL,
  `CancelledOptions` INT NULL,
  `OnHold` VARCHAR(50) NULL DEFAULT '0',
  `CancelledOptionsUnVested` INT NULL,
  `CancelledOptionsExerciseable` INT NULL,
  `BonusBalanceOption` DECIMAL(18,2) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ReportUIMapping` (
  `ReportMapID` INT NOT NULL,
  `Role` CHAR(15) NOT NULL,
  `ReportName` CHAR(50) NULL,
  `URL` CHAR(100) NULL,
  `Category` VARCHAR(50) NULL,
  `CategoryName` VARCHAR(50) NULL,
  `Order` INT NULL,
  `IsActive` TINYINT(1) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `RoleMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `RoleID` INT NULL,
  `EmpID` INT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SAPESOPEMP` (
  `Token_No` VARCHAR(50) NOT NULL,
  `Tax_slab` DOUBLE NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SAPEmpMasterUpdateLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Date` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SAPTaxDeducted` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmpId` VARCHAR(50) NOT NULL,
  `FY` VARCHAR(20) NULL,
  `WageType` VARCHAR(50) NULL,
  `Amount` DOUBLE NULL,
  `CreatedOn` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `LatestMonth` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SAPTaxUpdation` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ExerciseNumber` VARCHAR(50) NULL,
  `IsPushed` TINYINT(1) NULL DEFAULT 1,
  `Response` VARCHAR(2000) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SAPTaxUpdationStart` (
  `StartDate` DATETIME(6) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SEBIReport` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `NameofCompany` VARCHAR(300) NULL,
  `ListedComapny` TINYINT(1) NULL,
  `Intermediary` TINYINT(1) NULL,
  `Fiduciary` TINYINT(1) NULL,
  `DesignatedPerson` VARCHAR(200) NULL,
  `PanDP` VARCHAR(200) NULL,
  `DesignationDP` VARCHAR(200) NULL,
  `FunctionalRoleDP` VARCHAR(200) NULL,
  `CXOlevel` VARCHAR(200) NULL,
  `TransactionDetail` VARCHAR(200) NULL,
  `CalenderQuarter` DATETIME(6) NULL,
  `ViolationSEBI` VARCHAR(200) NULL,
  `ActionTakenBy` VARCHAR(200) NULL,
  `ReasonRecord` VARCHAR(200) NULL,
  `FinancialYear` VARCHAR(50) NULL,
  `RelevantInfo` VARCHAR(200) NULL,
  `Date` DATETIME(6) NULL,
  `Place` VARCHAR(200) NULL,
  `Pan` VARCHAR(50) NULL,
  `Email` VARCHAR(100) NULL,
  `MobileNo` VARCHAR(50) NULL,
  `ReportingCapacity` VARCHAR(200) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `ReportName` VARCHAR(200) NULL,
  `CreatedOn` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SMSEmailAlerts` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Type` VARCHAR(50) NULL,
  `SendSMS` TINYINT(1) NULL DEFAULT 0,
  `SendEmail` TINYINT(1) NULL DEFAULT 1,
  `SMSContent` VARCHAR(400) NULL,
  `EmailContent` LONGTEXT NULL,
  `EmailSubject` VARCHAR(500) NULL,
  `Attachment` VARCHAR(100) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SchemeBonusMapping` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SchemeId` INT NULL,
  `BonusSchemeId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SchemeEmailTemplate_Mapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `SchemeName` VARCHAR(50) NOT NULL,
  `TemplateType` VARCHAR(50) NULL,
  `TemplateID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SchemeLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `SchemeId` INT NULL,
  `ExercisePrice` DECIMAL(5,2) NULL,
  `Ratio` DECIMAL(10,2) NULL,
  `ModificationType` VARCHAR(10) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `BonusRatio1` INT NULL,
  `BonusRatio2` INT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `ScreenMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `ModuleID` INT NULL,
  `ScreenName` VARCHAR(200) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SecreterialCircular` (
  `CircularID` INT NOT NULL AUTO_INCREMENT,
  `DocID` INT NULL,
  `CircularName` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `Description` LONGTEXT NULL,
  `Status` TINYINT(1) NULL,
  `EmpToken` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `EmpEmail` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`CircularID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SecreterialDocuments` (
  `DocID` INT NOT NULL AUTO_INCREMENT,
  `DocTypeID` INT NULL,
  `DocName` VARCHAR(50) NULL,
  `DocDescription` LONGTEXT NULL,
  `LastUsed` DATETIME(6) NULL,
  `DocFile` LONGTEXT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `status` INT NULL,
  `modifiedby` VARCHAR(100) NULL,
  `createdby` VARCHAR(100) NULL,
  `isackrequired` TINYINT(1) NULL,
  PRIMARY KEY (`DocID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SectorFIMaster` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `SectorFI` VARCHAR(50) NULL,
  `Createdby` VARCHAR(20) NULL,
  `Createddate` DATE NULL,
  `modified` DATE NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SectorMaster` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `Sector` VARCHAR(50) NULL,
  `Createdby` VARCHAR(20) NULL,
  `Createddate` DATE NULL,
  `modified` DATE NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `SignatoryMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `SignatoryName` VARCHAR(50) NULL,
  `SignatoryPAN` VARCHAR(50) NULL,
  `AppointmentDate` DATETIME(6) NULL,
  `CessionDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `TrustID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `StockData` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Date` DATETIME(6) NOT NULL,
  `Open` DECIMAL(10,3) NOT NULL,
  `Close` DECIMAL(10,3) NOT NULL,
  `Low` DECIMAL(10,3) NOT NULL,
  `High` DECIMAL(10,3) NOT NULL,
  `Last` DECIMAL(10,3) NOT NULL,
  `TotalTradedQuantity` DECIMAL(18,3) NOT NULL,
  `Turnover` DECIMAL(18,3) NOT NULL,
  `CreatedBy` INT NOT NULL,
  `ModifiedBy` INT NOT NULL,
  `CreatedDate` DATETIME(6) NOT NULL,
  `ModifiedDate` DATETIME(6) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `StockDataN` (
  `Date` DATETIME(6) NOT NULL,
  `Open` DECIMAL(10,3) NOT NULL,
  `High` DECIMAL(10,3) NOT NULL,
  `Low` DECIMAL(10,3) NOT NULL,
  `Close` DECIMAL(10,3) NOT NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `StockPrice` (
  `Date` DATE NULL,
  `NSEOpening` DECIMAL(18,2) NULL,
  `NSEClosing` DECIMAL(18,2) NULL,
  `NSEVolume` BIGINT NULL,
  `BSEOpening` DECIMAL(18,2) NULL,
  `BSEClosing` DECIMAL(18,2) NULL,
  `BSEVolume` BIGINT NULL,
  `FMV` DECIMAL(18,2) NULL,
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_DesignatedEmployee` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `Token` VARCHAR(50) NULL,
  `EffectiveStartDate` DATETIME(6) NULL,
  `LastModifiedDateTime` DATETIME(6) NULL,
  `Designated` VARCHAR(10) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_CATEGORY` (
  `CategoryID` INT NOT NULL AUTO_INCREMENT,
  `CategoryName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL,
  `InternalValidatorID` VARCHAR(100) NULL,
  PRIMARY KEY (`CategoryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_DEPARTMENT` (
  `DepartmentID` INT NOT NULL AUTO_INCREMENT,
  `DepartmentCode` VARCHAR(50) NULL,
  `DepartmentName` VARCHAR(50) NULL,
  `PlantID` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`DepartmentID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_DOCUMENT` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `IdeaID` INT NOT NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `DocumentPath` LONGTEXT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_EMPLOYEE` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `Password` VARCHAR(100) NULL,
  `EmpName` VARCHAR(50) NULL,
  `RoleID` INT NULL,
  `Designation` VARCHAR(100) NULL,
  `MobileNo` VARCHAR(15) NULL,
  `PlantID` INT NULL,
  `DepartmentID` VARCHAR(50) NULL,
  `TeamID` INT NULL,
  `EmailId` VARCHAR(100) NULL,
  `Address` VARCHAR(400) NULL,
  `PinCode` VARCHAR(10) NULL,
  `DOB` DATE NULL,
  `DOJ` DATE NULL,
  `PANno` VARCHAR(30) NULL DEFAULT 1,
  `AadharNo` VARCHAR(50) NULL,
  `Nationality` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `ProfilePicture` VARCHAR(100) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_PILLARS` (
  `PillarsID` INT NOT NULL AUTO_INCREMENT,
  `PillarsName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`PillarsID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_PLANT` (
  `PlantID` INT NOT NULL AUTO_INCREMENT,
  `PlantCode` VARCHAR(50) NULL,
  `PlantName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`PlantID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_ROLE` (
  `RoleID` INT NOT NULL AUTO_INCREMENT,
  `RoleName` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`RoleID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_STATUS` (
  `StatusID` INT NOT NULL AUTO_INCREMENT,
  `Status` VARCHAR(50) NOT NULL,
  `Acronym` VARCHAR(5) NOT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`StatusID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_SUBIDEACATEGORY` (
  `SubCategoryID` INT NOT NULL AUTO_INCREMENT,
  `SubCategoryName` VARCHAR(100) NULL,
  `CategoryID` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`SubCategoryID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_M_TEAM` (
  `TeamID` INT NOT NULL AUTO_INCREMENT,
  `TeamName` VARCHAR(50) NULL,
  `TeamCode` VARCHAR(50) NULL,
  `DepartmentID` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` INT NULL,
  PRIMARY KEY (`TeamID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_CancelRequestDate` (
  `StartDate` DATE NOT NULL,
  `NoOfDays` VARCHAR(3) NOT NULL,
  `Isactive` TINYINT(1) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_EmpMappingWithTeam` (
  `ID` BIGINT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NULL,
  `TeamID` INT NULL,
  `IsActive` TINYINT(1) NOT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_ExerciseCancellationEmailId` (
  `RowID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(100) NULL,
  `MailID` VARCHAR(50) NULL,
  `PhoneNo` VARCHAR(50) NULL,
  `EmpName` VARCHAR(50) NULL,
  `ExerciseRequestID` INT NULL,
  PRIMARY KEY (`RowID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_IDEA` (
  `IdeaID` BIGINT NOT NULL AUTO_INCREMENT,
  `IdeaType` VARCHAR(50) NULL,
  `IdeaDescription` VARCHAR(700) NULL,
  `StatusID` VARCHAR(3) NULL,
  `EmpTokenNo` VARCHAR(20) NULL,
  `TeamID` INT NULL,
  `PillarsID` INT NULL,
  `CategoryID` INT NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `Approver` VARCHAR(25) NULL,
  `WorkManStatus` VARCHAR(25) NULL,
  `TLStatus` VARCHAR(25) NULL,
  `InValidatorStatus` VARCHAR(25) NULL,
  `ExValidatorStatus` VARCHAR(25) NULL,
  `AssgndIntlValidatorID` VARCHAR(100) NULL,
  `AssgndExtValidatorID` VARCHAR(100) NULL,
  PRIMARY KEY (`IdeaID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_IDEA_APPROVAL_DETAILS` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `IdeaID` BIGINT NULL,
  `Comment` VARCHAR(250) NULL,
  `UpdatedBy` BIGINT NULL,
  `UpdatedOn` CHAR(10) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_T_SmsEmailHistory` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNo` VARCHAR(50) NULL,
  `To` VARCHAR(50) NULL,
  `Message` VARCHAR(400) NULL,
  `Type` VARCHAR(20) NULL,
  `CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TBL_WorkMenEmpID` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TaxGroupBk` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `T` VARCHAR(50) NULL,
  `Tax` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TaxGroups` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `GroupName` VARCHAR(50) NULL,
  `TaxRate` DOUBLE NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TblCustomiseNotification` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(50) NULL,
  `DailyFMV` TINYINT(1) NULL,
  `MonthlyExercisable` TINYINT(1) NULL,
  `VestingPeriod` TINYINT(1) NULL,
  `Expiryin60Days` TINYINT(1) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Tbl_M_SMSnEmail` (
  `AlertID` INT NOT NULL AUTO_INCREMENT,
  `Type` VARCHAR(10) NULL,
  `Col_1` VARCHAR(200) NULL,
  `Col_2` VARCHAR(200) NULL,
  `Col_3` VARCHAR(200) NULL,
  `Col_4` VARCHAR(200) NULL,
  `Col_5` VARCHAR(200) NULL,
  `Col_6` VARCHAR(200) NULL,
  `Col_7` VARCHAR(200) NULL,
  `Col_8` VARCHAR(200) NULL,
  PRIMARY KEY (`AlertID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Tbl_OTPGenerate` (
  `OTP_ID` BIGINT NOT NULL AUTO_INCREMENT,
  `OTP` VARCHAR(10) NULL,
  `UserName` VARCHAR(50) NULL,
  `MobileNo` VARCHAR(15) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`OTP_ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TempFinancialYearwiseGrantDiscount` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TempId` INT NULL,
  `FinancialYearId` INT NULL,
  `SchemeVestingId` INT NULL,
  `Discount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TempGrantDiscountMain` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `GrantId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TempVestwiseGrantDiscount` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TempId` INT NULL,
  `Tranche` INT NULL,
  `SchemeVestingId` INT NULL,
  `NoOfOptions` BIGINT NULL,
  `FairValue` DOUBLE NULL,
  `Discount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Trade_Process` (
  `Trade_Id` INT NOT NULL AUTO_INCREMENT,
  `TokenNumber` VARCHAR(100) NULL,
  `NoOfSharesTraded` BIGINT NOT NULL,
  `Trade_Transactiondate` DATE NULL,
  `TransactionValue` BIGINT NOT NULL,
  `Doctype` VARCHAR(100) NULL,
  `DocName` VARCHAR(100) NULL,
  `status` INT NULL,
  `isactive` TINYINT(1) NULL,
  `FromDate` DATE NULL,
  `ToDate` DATE NULL,
  `SecreterialRemarks` VARCHAR(100) NULL,
  `Createddate` DATE NULL,
  `CreatedBy` VARCHAR(100) NULL,
  `ModifiedBy` VARCHAR(100) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `appliedfor` VARCHAR(100) NULL,
  `GiftReceiverName` VARCHAR(100) NULL,
  `GiftReceiverRelationShip` VARCHAR(100) NULL,
  `AtoATransfer_ClientID` VARCHAR(100) NULL,
  `AtoATransfer_DPID` VARCHAR(100) NULL,
  `PanCard` VARCHAR(100) NULL,
  PRIMARY KEY (`Trade_Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TradingError` (
  `T` VARCHAR(50) NULL,
  `E` VARCHAR(100) NULL,
  `N` VARCHAR(200) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TradingErrorSMS` (
  `M` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TradingWindowClosure` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `StartDate` DATETIME(6) NULL,
  `EndDate` DATETIME(6) NULL,
  `Message` LONGTEXT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TradingWindowMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `FromDate` DATETIME(6) NULL,
  `ToDate` DATETIME(6) NULL,
  `Reason` LONGTEXT NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TransferEntries` (
  `Id` INT NOT NULL,
  `AccountingEntryId` INT NULL,
  `GrantId` INT NULL,
  `FromSectorId` INT NULL,
  `ToSectorId` INT NULL,
  `OptionsTransferred` INT NULL,
  `TotalCostTillMonth` DOUBLE NULL,
  `TotalOptions` INT NULL,
  `CostToTransfer` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TransferLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TokenNo` VARCHAR(50) NULL,
  `OldEntity` INT NULL,
  `OldCostCenter` INT NULL,
  `TransferDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedOn` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
  `CreatedBy` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDematAccountCreditLog` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TrustDematId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `Price` FLOAT NULL,
  `Balance` BIGINT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDematAccounts` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ClientId` VARCHAR(50) NULL,
  `DPMasterId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `DematAccountType` VARCHAR(50) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDematAccountLog` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TrustDematId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `Type` VARCHAR(10) NULL,
  `AnnexureId` INT NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `PersharePrice` FLOAT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDematBalanceDateMaster` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `CapturedDate` DATE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDematBalances` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `TrustDematId` INT NULL,
  `BalanceDateId` INT NULL,
  `NoOfShares` BIGINT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrustDetails` (
  `TrustID` INT NOT NULL AUTO_INCREMENT,
  `TrustAsEmployee` VARCHAR(50) NULL,
  `TrustName` VARCHAR(100) NULL,
  `DateOfIncorporation` DATETIME(6) NULL,
  `PAN` VARCHAR(20) NULL,
  `TAN` VARCHAR(20) NULL,
  `RegisteredAddress` VARCHAR(100) NULL,
  `CorrespondenceAddress` VARCHAR(100) NULL,
  `ContactPerson1Name` VARCHAR(50) NULL,
  `CP1Email` VARCHAR(50) NULL,
  `CP1Phone` VARCHAR(50) NULL,
  `ContactPerson2Name` VARCHAR(50) NULL,
  `CP2Email` VARCHAR(50) NULL,
  `CP2Phone` VARCHAR(50) NULL,
  `BankName` VARCHAR(50) NULL,
  `BankBranch` VARCHAR(100) NULL,
  `BankAcType` VARCHAR(50) NULL,
  `BankAcNo` VARCHAR(50) NULL,
  `BankIFSCCode` VARCHAR(50) NULL,
  `BankMICRCode` VARCHAR(50) NULL,
  `SWIFTCode` VARCHAR(50) NULL,
  `BankModeOfOperation` VARCHAR(50) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `RegPinCode` VARCHAR(15) NULL,
  `CorresAddrPinCode` VARCHAR(15) NULL,
  PRIMARY KEY (`TrustID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `TrusteeMaster` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `TrusteeName` VARCHAR(50) NULL,
  `TrusteePAN` VARCHAR(20) NULL,
  `AppointmentDate` DATETIME(6) NULL,
  `CessionDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `TrustID` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UpdateViolationStatus` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` VARCHAR(50) NULL,
  `Remark` LONGTEXT NULL,
  `ViolationStatusID` INT NULL,
  `RID` INT NULL,
  `EmpID` VARCHAR(50) NULL,
  `DocumentFileName` LONGTEXT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UploadDPList` (
  `T` VARCHAR(50) NOT NULL,
  `FN` VARCHAR(100) NULL,
  `MN` VARCHAR(100) NULL,
  `LN` VARCHAR(100) NULL,
  `PAN` VARCHAR(100) NULL,
  `R` VARCHAR(100) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserBrowserList` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(50) NULL,
  `DeviceNumber` VARCHAR(50) NULL,
  `DeviceName` VARCHAR(50) NULL,
  `DevicePushID` VARCHAR(50) NULL,
  `PIN` VARCHAR(50) NULL,
  `FirstTimeLogin` TINYINT(1) NULL,
  `IsLoggedIn` TINYINT(1) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserDeviceList` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(50) NULL,
  `DeviceNumber` VARCHAR(50) NULL,
  `DeviceName` VARCHAR(50) NULL,
  `DevicePushID` VARCHAR(50) NULL,
  `IsMobile` TINYINT(1) NULL,
  `FirstTimeLogin` TINYINT(1) NULL,
  `IsLoggedIn` TINYINT(1) NULL,
  `PIN` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserMOSMapping` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NULL,
  `MOSId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `ModifiedDate` DATETIME(6) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserMobileList` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `UserName` VARCHAR(50) NULL,
  `DeviceNumber` VARCHAR(50) NULL,
  `DeviceName` VARCHAR(50) NULL,
  `DevicePushID` VARCHAR(50) NULL,
  `FirstTimeLogin` TINYINT(1) NULL,
  `IsLoggedIn` TINYINT(1) NULL,
  `PIN` VARCHAR(50) NULL,
  `CreatedDate` DATETIME(6) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `CreatedBy` INT NULL,
  `ModifiedBy` INT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `UserRoleSession` (
  `ID` INT NOT NULL AUTO_INCREMENT,
  `EmpID` VARCHAR(100) NULL,
  `RoleID` INT NULL,
  `SessionID` LONGTEXT NULL,
  `CreatedDate` DATETIME(6) NULL,
  `Captcha` LONGTEXT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestingDetailsReports` (
  `Scheme_dt_` VARCHAR(50) NOT NULL,
  `VestingStartDate` DATETIME(6) NOT NULL,
  `VestingEndDate` DATETIME(6) NOT NULL,
  `Duration` INT NOT NULL,
  `TaxPercent` INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestingDetailsReportsAll` (
  `SchemeNames` VARCHAR(50) NOT NULL,
  `VestingDt` DATETIME(6) NOT NULL,
  `OptionsExpiryDt` DATETIME(6) NOT NULL,
  `Percentage` DOUBLE NOT NULL,
  `BonusAdditionalDates` INT NULL,
  `LedgerID` INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestingNotificationEmail` (
  `DaysPrior` INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestingWiseExerciseReport` (
  `Scheme_Name` VARCHAR(50) NULL,
  `Employee_Id` INT NULL,
  `Employee_Name` VARCHAR(50) NULL,
  `Status` VARCHAR(50) NULL,
  `Grant_Date` DATE NULL,
  `Grant_Leg_Id` TINYINT NULL,
  `Grant_Registration_Id` VARCHAR(50) NULL,
  `Grant_Option_Id` DATETIME(6) NULL,
  `Granted_Options` INT NULL,
  `Vesting_Type` VARCHAR(50) NULL,
  `Vesting_Date` DATE NULL,
  `Expiry_Date` DATE NULL,
  `Exercise_Price` INT NULL,
  `Vested_Options` INT NULL,
  `Pending_for_Approval` INT NULL,
  `Unvested_Options` INT NULL,
  `Exercised_Options` INT NULL,
  `Cancelled_Options` INT NULL,
  `Lapsed_Options` INT NULL,
  `Unvested_Cancelled` INT NULL,
  `Vested_Cancelled` INT NULL,
  `ReportSchemeId` INT NULL,
  `ReportSchemeVestingId` INT NULL,
  `employeevestingOptionId` INT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestwiseForfeiture` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `Tranche` INT NULL,
  `NoOfOptions` BIGINT NULL,
  `FairValue` DOUBLE NULL,
  `Discount` DOUBLE NULL,
  `SchemeId` INT NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestwiseGrant` (
  `Scheme_Name` VARCHAR(50) NOT NULL,
  `Employee_Id` VARCHAR(50) NOT NULL,
  `Grant_Leg_Id` INT NOT NULL,
  `Grant_Registration_Id` VARCHAR(50) NOT NULL,
  `Granted_Options` INT NOT NULL,
  `Vesting_Date` DATETIME(6) NOT NULL,
  `Expiry_Date` DATETIME(6) NOT NULL,
  `SchemeId` INT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestwiseGrantDiscount` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `AccountingEntryId` INT NULL,
  `Tranche` INT NULL,
  `SchemeVestingId` INT NULL,
  `NoOfOptions` BIGINT NULL,
  `FairValue` DOUBLE NULL,
  `Discount` DOUBLE NULL,
  `IsActive` TINYINT(1) NULL DEFAULT 1,
  `CreatedBy` VARCHAR(50) NULL,
  `CreatedOn` DATETIME(6) NULL,
  `ModifiedBy` VARCHAR(50) NULL,
  `ModifiedOn` DATETIME(6) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VestwiseReport` (
  `Scheme_Name` VARCHAR(50) NOT NULL,
  `Employee_Id` VARCHAR(50) NOT NULL,
  `Employee_Name` VARCHAR(50) NOT NULL,
  `Status` VARCHAR(50) NOT NULL,
  `Grant_Date` DATETIME(6) NOT NULL,
  `Grant_Leg_Id` VARCHAR(50) NOT NULL,
  `Grant_Registration_Id` VARCHAR(50) NOT NULL,
  `Grant_Option_Id` VARCHAR(50) NOT NULL,
  `Vesting_Type` VARCHAR(50) NOT NULL,
  `Vesting_Date` DATETIME(6) NOT NULL,
  `Expiry_Date` DATETIME(6) NOT NULL,
  `Exercise_Price` DOUBLE NOT NULL,
  `Options_Granted` VARCHAR(50) NOT NULL,
  `Options_Vested` VARCHAR(50) NOT NULL,
  `Pending_For_Approval` DOUBLE NOT NULL,
  `Options_UnVested` VARCHAR(50) NOT NULL,
  `Options_Exercised` VARCHAR(50) NOT NULL,
  `Options_Cancelled` VARCHAR(50) NOT NULL,
  `Options_Lapsed` DOUBLE NOT NULL,
  `Unvested_Cancelled` VARCHAR(50) NOT NULL,
  `Vested_Cancelled` DOUBLE NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `VideoTraining` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `VideoName` VARCHAR(50) NULL,
  `VideoPath` LONGTEXT NULL,
  `IsActive` TINYINT(1) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `dematmailer` (
  `Empid` VARCHAR(50) NULL,
  `OfficialEmailID` VARCHAR(200) NULL,
  `PhoneNo` VARCHAR(50) NULL,
  `Pin` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `helosmstemplates` (
  `TemplateID` VARCHAR(30) NULL,
  `TemplateName` VARCHAR(100) NULL,
  `TemplateType` VARCHAR(100) NULL,
  `TemplateContent` LONGTEXT NULL,
  `Sender` VARCHAR(70) NULL,
  `ID` INT NOT NULL AUTO_INCREMENT,
  `unicode` TINYINT(1) NULL,
  `msg_type` INT NULL,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `reportLog` (
  `reportname` VARCHAR(100) NULL,
  `query` LONGTEXT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `roledesignated` (
  `EmpID` INT NOT NULL,
  `RoleID` INT NOT NULL,
  `IsActive` TINYINT(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `secreterial_batchmaster` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `batchno` VARCHAR(500) NOT NULL,
  `fromdate` DATETIME(6) NULL,
  `todate` DATETIME(6) NULL,
  `tokennumber` VARCHAR(500) NULL,
  `createddate` DATETIME(6) NULL,
  `updatedby` VARCHAR(500) NULL,
  `modifieddate` DATETIME(6) NULL,
  `status` INT NULL,
  `isactive` TINYINT(1) NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `secreterial_batchno` (
  `batchno` INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `secreterial_preclearance` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `transactionid` INT NULL,
  `tokennumber` VARCHAR(100) NULL,
  `transactiondate` DATE NULL,
  `DocName` VARCHAR(100) NULL,
  `updatedby` VARCHAR(100) NULL,
  `status` INT NULL,
  `isactive` TINYINT(1) NULL,
  `type` VARCHAR(100) NULL,
  `FormCType` VARCHAR(50) NULL,
  `FromDate` DATE NULL,
  `ToDate` DATE NULL,
  `SchemeID` INT NULL,
  `MaxOptionsAllowed` INT NULL,
  `CreatedBy` VARCHAR(100) NULL,
  `ModifiedDate` DATETIME(6) NULL,
  `SecreterialRemarks` VARCHAR(100) NULL,
  `appliedfor` VARCHAR(100) NULL,
  `relName` VARCHAR(100) NULL,
  `relPan` VARCHAR(100) NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `secreterial_preclearance_statusmaster` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `status` INT NULL,
  `statusdesc` VARCHAR(100) NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `secreterial_statusmaster` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `status` VARCHAR(100) NULL,
  `statusdesc` VARCHAR(100) NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `sysdiagrams` (
  `name` VARCHAR(128) NOT NULL,
  `principal_id` INT NOT NULL,
  `diagram_id` INT NOT NULL AUTO_INCREMENT,
  `version` INT NULL,
  `definition` LONGBLOB NULL,
  PRIMARY KEY (`diagram_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================================================
-- INDEXES
-- =============================================================================

CREATE INDEX `AnnexureExerciseMapping_ExerciseId` ON `AnnexureExerciseMapping` (`ExerciseId`);
CREATE INDEX `Emp_SchemeID_Vested` ON `CancellationReport` (`EmployeeID`, `GrantRegistrationId`, `VestedUnVested`);
CREATE INDEX `index_DAM_EID_Status_Active` ON `DematAccountMapping` (`TokenID`, `Status`, `IsActive`);
CREATE INDEX `ExNo_NC` ON `EmployeeExerciseForm` (`ExerciseNumber`);
CREATE INDEX `index_EEF` ON `EmployeeExerciseForm` (`ExerciseNumber`);
CREATE INDEX `index_EEF_ED_R` ON `EmployeeExerciseForm` (`ExerciseDate`, `Rectify`, `TokenNumber`, `MarketPrice`, `ExerciseNumber`, `Approval`, `PerquisiteTaxPercent`);
CREATE INDEX `index_EEF_EID_R` ON `EmployeeExerciseForm` (`TokenNumber`, `Rectify`);
CREATE INDEX `IX_EmployeeExerciseForm_ExerciseNumber_TokenNumber_Rectify_A7098` ON `EmployeeExerciseForm` (`ExerciseNumber`, `TokenNumber`, `Rectify`, `Approval`, `ID`);
CREATE INDEX `Scheme_Token` ON `EmployeeExerciseForm` (`SchemeID`, `TokenNumber`);
CREATE INDEX `token` ON `EmployeeExerciseForm` (`TokenNumber`);
CREATE INDEX `EmployeeMaster_LOGINID_ISACTIVE` ON `EmployeeMaster` (`LoginID`, `IsActive`);
CREATE INDEX `I_EMPMST` ON `EmployeeMaster` (`EmpID`, `SBU`);
-- Removed index_EM_EID_D because it exceeds MySQL's 16-column index limit
CREATE INDEX `IX_EmployeeMaster_EmpID_TaxGroup` ON `EmployeeMaster` (`EmpID`, `TaxGroup`);
CREATE INDEX `EVOM_I2` ON `EmployeeVestingOptionsMapping` (`SchemeVestingId`, `TokenNumber`, `GrantLedger`);
CREATE INDEX `EVOM_I3` ON `EmployeeVestingOptionsMapping` (`SchemeVestingId`, `TokenNumber`, `VestingOptions`, `GrantLedger`);
CREATE INDEX `EVOM_I4` ON `EmployeeVestingOptionsMapping` (`SchemeVestingId`, `TokenNumber`, `VestingOptions`);
CREATE INDEX `EVOMID` ON `EmployeeVestingOptionsMapping` (`Id`);
CREATE INDEX `hrtr1` ON `EmployeeVestingOptionsMapping` (`TokenNumber`, `IsActive`);
CREATE INDEX `Index_EVOM_TOKEN` ON `EmployeeVestingOptionsMapping` (`TokenNumber`);
CREATE INDEX `IX_EmployeeVestingOptionsMapping_Id_SchemeVestingId` ON `EmployeeVestingOptionsMapping` (`Id`, `SchemeVestingId`);
CREATE INDEX `SVId_NC` ON `EmployeeVestingOptionsMapping` (`SchemeVestingId`);
CREATE INDEX `ExPayLogCI` ON `ExerciseChequePaymentLog` (`ExerciseID`, `Mode`);
CREATE INDEX `index_EXPL_EID_Mode` ON `ExerciseChequePaymentLog` (`ExerciseID`, `Mode`);
CREATE INDEX `EVOMIDActive` ON `ExerciseHistory` (`EmployeeVestingOptionsId`, `IsActive`);
CREATE INDEX `ExerciseHistory_IsActive` ON `ExerciseHistory` (`IsActive`, `EmployeeVestingOptionsId`, `ExerciseOptions`);
CREATE INDEX `ExId_NC` ON `ExerciseHistory` (`ExerciseId`);
CREATE INDEX `IX_ExerciseHistory_ExerciseId_EmployeeVestingOptionsId_IsActive` ON `ExerciseHistory` (`ExerciseId`, `EmployeeVestingOptionsId`, `IsActive`);
CREATE INDEX `IX_L_ALERTLOG_DATE` ON `L_ALERTLOG` (`ALERTDATE`);
CREATE INDEX `IX_L_ALERTLOG_FUNMOD` ON `L_ALERTLOG` (`FUNCTIONMODULE`);
CREATE INDEX `IX_L_ALERTLOG_STATUS` ON `L_ALERTLOG` (`STATUS`);
CREATE INDEX `IX_L_ALERTLOG_TYPE` ON `L_ALERTLOG` (`ALERTTYPE`);
CREATE INDEX `PaymentTransactionMapping_ExerciseNumber` ON `PaymentTransactionMapping` (`ExerciseNumber`);
CREATE INDEX `Index_RSU_Token` ON `RSUGrantMapping` (`TokenNumber`);
CREATE INDEX `index_ScheemIdandTKN` ON `RSUGrantMapping` (`SchemeID`, `TokenNumber`);
CREATE INDEX `IX_RSUGrantMapping_SchemeID_TokenNumber` ON `RSUGrantMapping` (`SchemeID`, `TokenNumber`);
CREATE INDEX `RSU_I1` ON `RSUGrantMapping` (`SchemeID`, `IsActive`, `OptionsGranted`);
CREATE INDEX `Token` ON `RSUGrantMapping` (`TokenNumber`);
CREATE INDEX `IX_SBUMaster_SBUDesc` ON `SBUMaster` (`SBUDesc`);
CREATE INDEX `IX_SchemeMaster_SchemeID` ON `SchemeMaster` (`SchemeID`);
CREATE INDEX `IX_SchemeVestingMapping_SchemeVestingID_SchemeID` ON `SchemeVestingMapping` (`SchemeVestingID`, `SchemeID`);
CREATE INDEX `IX_TaxGroups_ID` ON `TaxGroups` (`ID`);

-- =============================================================================
-- FOREIGN KEYS
-- =============================================================================

ALTER TABLE `AccountingEntryLog` ADD CONSTRAINT `FK_AccountingEntryLog_AccountsStatusMaster` FOREIGN KEY (`Status`) REFERENCES `AccountsStatusMaster` (`Id`);
ALTER TABLE `AccountingEntryLog` ADD CONSTRAINT `FK_AccountingEntryLog_FinancialYearMaster` FOREIGN KEY (`FinancialYearId`) REFERENCES `FinancialYearMaster` (`Id`);
ALTER TABLE `AccountingEntryLog` ADD CONSTRAINT `FK_AccountingEntryLog_GLEntryTypeMaster` FOREIGN KEY (`GLEntryId`) REFERENCES `GLEntryTypeMaster` (`Id`);
ALTER TABLE `AccountingEntryLog` ADD CONSTRAINT `FK_AccountingEntryLog_QuarterMaster` FOREIGN KEY (`QuarterId`) REFERENCES `QuarterMaster` (`Id`);
ALTER TABLE `BeneficiaryDematDet` ADD CONSTRAINT `FK_BeneficiaryDematDet_Dematid` FOREIGN KEY (`Dematid`) REFERENCES `DematAccountDetails` (`ID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK__EmployeeM__LastU__01892CED` FOREIGN KEY (`LastUpdatedRole`) REFERENCES `RoleMaster` (`ID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_ConfirmationStatusMaster` FOREIGN KEY (`ConfirmationStatus`) REFERENCES `ConfirmationStatusMaster` (`ConfirmationID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_CostCenterMaster` FOREIGN KEY (`CostCenter`) REFERENCES `CostCenterMaster` (`CostCenterID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_CountryMaster` FOREIGN KEY (`Country`) REFERENCES `CountryMaster` (`CountryID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_CountryMaster1` FOREIGN KEY (`CountryDeputedTo`) REFERENCES `CountryMaster` (`CountryID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_DepartmentMaster` FOREIGN KEY (`Department`) REFERENCES `DepartmentMaster` (`DepartmentID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_DepositoryMaster` FOREIGN KEY (`DepositoryID`) REFERENCES `DPMaster` (`ID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_EntityMaster` FOREIGN KEY (`Entity`) REFERENCES `EntityMaster` (`EntityID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_GradeMaster` FOREIGN KEY (`Grade`) REFERENCES `GradeMaster` (`GradeID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_LocationMaster` FOREIGN KEY (`Location`) REFERENCES `LocationMaster` (`LocationID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_ResidentialStatusMaster` FOREIGN KEY (`ResidentialStatus`) REFERENCES `ResidentialStatusMaster` (`ResidentialID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_SBUMaster` FOREIGN KEY (`SBU`) REFERENCES `SBUMaster` (`SBUID`);
ALTER TABLE `EmployeeMaster` ADD CONSTRAINT `FK_EmployeeMaster_StatusMaster` FOREIGN KEY (`Status`) REFERENCES `StatusMaster` (`StatusID`);
ALTER TABLE `EmployeeNominationDetails` ADD CONSTRAINT `FK_EmployeeNominationDetails_RelationWithEmployeeMaster` FOREIGN KEY (`NomineeRelation`) REFERENCES `RelationWithEmployeeMaster` (`RelationID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_ConfirmationStatusMaster` FOREIGN KEY (`ConfirmationStatus`) REFERENCES `ConfirmationStatusMaster` (`ConfirmationID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_CountryMaster` FOREIGN KEY (`Country`) REFERENCES `CountryMaster` (`CountryID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_DepartmentMaster` FOREIGN KEY (`Department`) REFERENCES `DepartmentMaster` (`DepartmentID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_DepositoryMaster` FOREIGN KEY (`DepositoryID`) REFERENCES `DPMaster` (`ID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_EntityMaster` FOREIGN KEY (`Entity`) REFERENCES `EntityMaster` (`EntityID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_GradeMaster` FOREIGN KEY (`Grade`) REFERENCES `GradeMaster` (`GradeID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_LocationMaster` FOREIGN KEY (`Location`) REFERENCES `LocationMaster` (`LocationID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_ResidentialStatusMaster` FOREIGN KEY (`ResidentialStatus`) REFERENCES `ResidentialStatusMaster` (`ResidentialID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_SBUMaster` FOREIGN KEY (`SBU`) REFERENCES `SBUMaster` (`SBUID`);
ALTER TABLE `EmployeeVersion` ADD CONSTRAINT `FK_EmployeeVersion_StatusMaster` FOREIGN KEY (`Status`) REFERENCES `StatusMaster` (`StatusID`);
ALTER TABLE `ExerciseEntries` ADD CONSTRAINT `FK_ExerciseEntries_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `FinancialYearwiseForfeiture` ADD CONSTRAINT `FK_FinancialYearwiseForfeiture_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `FinancialYearwiseForfeiture` ADD CONSTRAINT `FK_FinancialYearwiseForfeiture_FinancialYearMaster` FOREIGN KEY (`FinancialYearId`) REFERENCES `FinancialYearMaster` (`Id`);
ALTER TABLE `FinancialYearwiseForfeiture` ADD CONSTRAINT `FK_FinancialYearwiseForfeiture_SchemeVestingMapping` FOREIGN KEY (`SchemeId`) REFERENCES `SchemeMaster` (`SchemeID`);
ALTER TABLE `FinancialYearwiseGrantDiscount` ADD CONSTRAINT `FK_FinancialYearwiseGrantDiscount_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `FinancialYearwiseGrantDiscount` ADD CONSTRAINT `FK_FinancialYearwiseGrantDiscount_FinancialYearMaster` FOREIGN KEY (`FinancialYearId`) REFERENCES `FinancialYearMaster` (`Id`);
ALTER TABLE `FinancialYearwiseGrantDiscount` ADD CONSTRAINT `FK_FinancialYearwiseGrantDiscount_SchemeVestingMapping` FOREIGN KEY (`SchemeVestingId`) REFERENCES `SchemeVestingMapping` (`SchemeVestingID`);
ALTER TABLE `GLEntries` ADD CONSTRAINT `FK_GLEntries_GLEntryMapping` FOREIGN KEY (`GLEntryMapId`) REFERENCES `GLEntryMapping` (`Id`);
ALTER TABLE `GLEntries` ADD CONSTRAINT `FK_GLEntries_GLStatusMaster` FOREIGN KEY (`GLStatusId`) REFERENCES `GLStatusMaster` (`Id`);
ALTER TABLE `GLEntriesLog` ADD CONSTRAINT `FK_GLEntriesLog_GLEntries` FOREIGN KEY (`GLEntryId`) REFERENCES `GLEntries` (`Id`);
ALTER TABLE `GLEntriesLog` ADD CONSTRAINT `FK_GLEntriesLog_GLStatusMaster` FOREIGN KEY (`StatusChangedTo`) REFERENCES `GLStatusMaster` (`Id`);
ALTER TABLE `GLEntryMapping` ADD CONSTRAINT `FK_GLEntryMapping_GLEntryTypeMaster` FOREIGN KEY (`GLEntryTypeId`) REFERENCES `GLEntryTypeMaster` (`Id`);
ALTER TABLE `GLEntryMapping` ADD CONSTRAINT `FK_GLEntryMapping_GLMaster` FOREIGN KEY (`GLId`) REFERENCES `GLMaster` (`Id`);
ALTER TABLE `KarvyAskForDeclaration` ADD CONSTRAINT `FK_ViolationStatus_KarvyAskForDeclaration` FOREIGN KEY (`ViolationStatusID`) REFERENCES `ViolationStatus` (`ViolationStatusID`);
ALTER TABLE `LapsedEntries` ADD CONSTRAINT `FK_LapsedEntries_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `ScreenMaster` ADD CONSTRAINT `FK_ScreenMaster_ModuleID` FOREIGN KEY (`ModuleID`) REFERENCES `ModuleMaster` (`ID`);
ALTER TABLE `TBL_T_IDEA_APPROVAL_DETAILS` ADD CONSTRAINT `FK_TBL_T_IDEA_APPROVAL_DETAILS_TBL_M_EMPLOYEE` FOREIGN KEY (`UpdatedBy`) REFERENCES `TBL_M_EMPLOYEE` (`ID`);
ALTER TABLE `TBL_T_IDEA_APPROVAL_DETAILS` ADD CONSTRAINT `FK_TBL_T_IDEA_APPROVAL_DETAILS_TBL_T_IDEA` FOREIGN KEY (`IdeaID`) REFERENCES `TBL_T_IDEA` (`IdeaID`);
ALTER TABLE `TrustDematAccountLog` ADD CONSTRAINT `FK_TrustDematAccountLog_AnnexureMaster` FOREIGN KEY (`AnnexureId`) REFERENCES `AnnexureMaster` (`Id`);
ALTER TABLE `TrustDematAccountLog` ADD CONSTRAINT `FK_TrustDematAccountLog_TrustDematAccounts` FOREIGN KEY (`TrustDematId`) REFERENCES `TrustDematAccounts` (`Id`);
ALTER TABLE `TrustDematBalances` ADD CONSTRAINT `FK_TrustDematBalances_TrustDematAccounts` FOREIGN KEY (`TrustDematId`) REFERENCES `TrustDematAccounts` (`Id`);
ALTER TABLE `TrustDematBalances` ADD CONSTRAINT `FK_TrustDematBalances_TrustDematBalanceDateMaster` FOREIGN KEY (`BalanceDateId`) REFERENCES `TrustDematBalanceDateMaster` (`Id`);
ALTER TABLE `VestwiseForfeiture` ADD CONSTRAINT `FK_VestwiseForfeiture_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `VestwiseForfeiture` ADD CONSTRAINT `FK_VestwiseForfeiture_SchemeMaster` FOREIGN KEY (`SchemeId`) REFERENCES `SchemeMaster` (`SchemeID`);
ALTER TABLE `VestwiseGrantDiscount` ADD CONSTRAINT `FK_VestwiseGrantDiscount_AccountingEntryLog` FOREIGN KEY (`AccountingEntryId`) REFERENCES `AccountingEntryLog` (`Id`);
ALTER TABLE `VestwiseGrantDiscount` ADD CONSTRAINT `FK_VestwiseGrantDiscount_SchemeVestingMapping` FOREIGN KEY (`SchemeVestingId`) REFERENCES `SchemeVestingMapping` (`SchemeVestingID`);

-- =============================================================================
-- USER-DEFINED FUNCTIONS
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_AnnexureStatus
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_AnnexureStatus` (  p_AnnexureId INT)
-- RETURNS VARCHAR(30)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_BankersRound
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_BankersRound` (  p_Val DECIMAL(18,0),
--   p_Digits INT)
-- RETURNS DOUBLE
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_CalculateTax
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Table-valued function not supported in MySQL.
-- Recommend converting to a stored procedure or application logic.
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_CalculateTaxRate
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Table-valued function not supported in MySQL.
-- Recommend converting to a stored procedure or application logic.
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_CancelledByVestedUnvested
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_CancelledByVestedUnvested` (  p_SchemeId VARCHAR(20),
--   p_EmployeeID VARCHAR(20),
--   p_VestedUnVested VARCHAR(20))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_CancelledReportByVestedUnvested
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_CancelledReportByVestedUnvested` (  p_SchemeId VARCHAR(20),
--   p_TokenNumber VARCHAR(20),
--   p_VestedUnVested VARCHAR(20))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_CheckNegativeValue
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_CheckNegativeValue` (  p_Value DECIMAL(18,0))
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_diagramobjects
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEPART -> DAYOFWEEK/MONTH/YEAR in MySQL
--   - DATEADD -> DATE_ADD() in MySQL
--   - CONVERT -> CAST() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_diagramobjects` ()
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetESOP_New
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetESOP_New` (  p_GrantOptionId VARCHAR,
--   p_SchemeId INT,
--   p_OptionsGranted INT,
--   p_case VARCHAR(100),
--   p_BonusPercent DECIMAL(18,0),
--   p_CancelledOptions DECIMAL(18,0),
--   p_LapseDate DATE,
--   p_OptionGranted INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisableOptions
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisableOptions` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisableOptions_ForExpiryMailer
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisableOptions_ForExpiryMailer` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisableOptionsFinal
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - CONVERT -> CAST() in MySQL
--   - GETUTCDATE() -> UTC_TIMESTAMP() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisableOptionsFinal` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisableOptionsFinalBVF
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - CONVERT -> CAST() in MySQL
--   - GETUTCDATE() -> UTC_TIMESTAMP() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisableOptionsFinalBVF` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisableOptionsFinalWBVF
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - CONVERT -> CAST() in MySQL
--   - GETUTCDATE() -> UTC_TIMESTAMP() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisableOptionsFinalWBVF` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetExercisedOptionsNew
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetExercisedOptionsNew` (  p_EmployeeVestingOptionsId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetMonthsInFY
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEPART -> DAYOFWEEK/MONTH/YEAR in MySQL
--   - CONVERT -> CAST() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetMonthsInFY` (  p_FYId INT,
--   p_StartDate DATE,
--   p_EndDate DATE)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetOptionsCancelledBySchemeId
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetOptionsCancelledBySchemeId` (  p_SchemeId INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetTotalVestingSchemeBySchemeId
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetTotalVestingSchemeBySchemeId` (  p_GrantOptionId VARCHAR,
--   p_SchemeId INT,
--   p_OptionsGranted INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_GetTotalVestingSchemeBySchemeId_new
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_GetTotalVestingSchemeBySchemeId_new` (  p_GrantOptionId VARCHAR,
--   p_CancelledOptions INT,
--   p_BonusPercent INT,
--   p_SchemeId INT,
--   p_OptionsGranted INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionCancelledByScheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionCancelledByScheme` (  p_schemeid INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercised
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercised` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedAsBonus
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedAsBonus` (  p_SchemeId INT,
--   p_BonusPercent INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedByScheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedByScheme` (  p_SchemeId INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedByUser
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedByUser` (  p_SchemeId INT,
--   p_TokenNumber VARCHAR(50))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedByUser_BDate
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedByUser_BDate` (  p_SchemeId INT,
--   p_TokenNumber VARCHAR(50))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedByUser_Vesting
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedByUser_Vesting` (  p_SchemeId INT,
--   p_TokenNumber VARCHAR(50),
--   p_VestingDate DATETIME(6),
--   p_LapseDate DATETIME(6))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExcercisedForScheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExcercisedForScheme` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExercisable
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExercisable` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExercisablebyDate
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExercisablebyDate` (  p_SchemeId INT,
--   p_ExerciseDate DATETIME(6))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExercisablebyDateforscheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExercisablebyDateforscheme` (  p_SchemeId INT,
--   p_ExerciseDate DATETIME(6))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExercisableForscheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExercisableForscheme` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionExercisebyDate
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionExercisebyDate` (  p_SchemeId INT,
--   p_ExerciseDate DATETIME(6))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsed
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsed` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedBySchemeId
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedBySchemeId` (  p_SchemeId INT,
--   p_GrantOptionId VARCHAR,
--   p_OptionGranted INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedBySchemeId_new
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedBySchemeId_new` (  p_LapseDate DATE,
--   p_SchemeId INT,
--   p_GrantOptionId VARCHAR,
--   p_OptionGranted INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedBySchemeIdCalc
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedBySchemeIdCalc` (  p_SchemeId INT,
--   p_GrantOptionId VARCHAR,
--   p_OptionGranted INT,
--   p_ExercisedOptions INT)
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedByUser
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedByUser` (  p_SchemeID INT,
--   p_TokenNumber VARCHAR(30),
--   p_OptionsGranted DECIMAL(18,0),
--   p_Exercised DECIMAL(18,0),
--   p_LapseDate DATETIME(6),
--   p_BonusPercent DECIMAL(18,0))
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedByUser_Vesting
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedByUser_Vesting` (  p_SchemeID INT,
--   p_TokenNumber VARCHAR(30),
--   p_OptionsGranted DECIMAL(18,0),
--   p_Exercised DECIMAL(18,0),
--   p_LapseDate DATETIME(6),
--   p_BonusPercent DECIMAL(18,0),
--   p_VestingDate DATETIME(6))
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedByUser_VestingUnVesting
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedByUser_VestingUnVesting` (  p_SchemeID INT,
--   p_TokenNumber VARCHAR(30),
--   p_Exercised DECIMAL(18,0),
--   p_BonusPercent DECIMAL(18,0))
-- RETURNS DECIMAL(18,0)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionLapsedForScheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionLapsedForScheme` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionUnvetsed_bkup
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionUnvetsed_bkup` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionVested
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionVested` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionVestedByUser
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionVestedByUser` (  p_SchemeId INT,
--   p_OptionsGranted DECIMAL(18,0),
--   p_TokenNumber VARCHAR(50))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionVestedByUser_test
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionVestedByUser_test` (  p_SchemeId INT,
--   p_OptionsGranted DECIMAL(18,0),
--   p_OptionExcercisedByUser INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionVestedforScheme
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - DATEADD -> DATE_ADD() in MySQL
--   - GETDATE() -> NOW() in MySQL
--   - ISNULL() -> IFNULL() or COALESCE() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionVestedforScheme` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_OptionVestedPercentage
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - GETDATE() -> NOW() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_OptionVestedPercentage` (  p_SchemeId INT)
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_secreterial_getBatchNo
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - GETDATE() -> NOW() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_secreterial_getBatchNo` ()
-- RETURNS VARCHAR(100)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_TotalOptionTokenwise
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_TotalOptionTokenwise` (  p_AnnexureId INT,
--   p_TokenNumber VARCHAR(50))
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: fn_TotalOptionTokenwiseNew
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `fn_TotalOptionTokenwiseNew` ()
-- RETURNS INT
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: getPoints
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Table-valued function not supported in MySQL.
-- Recommend converting to a stored procedure or application logic.
-- =============================================================================

-- =============================================================================
-- FUNCTION: Num_ToWords
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
--   - CONVERT -> CAST() in MySQL
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `Num_ToWords` (  p_Number DECIMAL(18,0))
-- RETURNS VARCHAR(8000)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

-- =============================================================================
-- FUNCTION: UDF_TOWORDS
-- STATUS: REQUIRES APPLICATION-LAYER REWRITE
-- REASON: Contains SQL Server-specific syntax requiring manual conversion.
-- STUB:
-- DELIMITER //
-- CREATE FUNCTION `UDF_TOWORDS` (  p_Number AS)
-- RETURNS VARCHAR(1024)
-- DETERMINISTIC
-- BEGIN
--   -- TODO: Port business logic from SQL Server
--   RETURN NULL;
-- END //
-- DELIMITER ;
-- =============================================================================

SET FOREIGN_KEY_CHECKS = 1;
