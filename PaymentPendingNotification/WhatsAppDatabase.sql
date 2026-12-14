-- Run in the target database after reviewing permissions and existing objects.
-- Template names and placeholder orders MUST be checked against the approved
-- Infobip templates before setting IsActive to 1.
IF OBJECT_ID(N'dbo.WhatsAppTemplate', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.WhatsAppTemplate
	(
		TemplateName nvarchar(200) NOT NULL CONSTRAINT PK_WhatsAppTemplate PRIMARY KEY,
		LanguageCode nvarchar(20) NOT NULL,
		PlaceholderOrder nvarchar(1000) NULL,
		ApprovedTemplateText nvarchar(max) NULL,
		IsActive bit NOT NULL CONSTRAINT DF_WhatsAppTemplate_IsActive DEFAULT (0)
	);
END;
GO

IF OBJECT_ID(N'dbo.WhatsAppLog', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.WhatsAppLog
	(
		Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_WhatsAppLog PRIMARY KEY,
		Source nvarchar(200) NULL,
		TemplateName nvarchar(200) NULL,
		TokenNumber nvarchar(200) NULL,
		ReferenceNumber nvarchar(200) NULL,
		PhoneNo nvarchar(max) NULL,
		Status nvarchar(30) NOT NULL,
		RequestBody nvarchar(max) NULL,
		HttpStatusCode int NULL,
		ResponseBody nvarchar(max) NULL,
		MessageId nvarchar(200) NULL,
		ProviderStatus nvarchar(100) NULL,
		ErrorMessage nvarchar(max) NULL,
		DurationMs bigint NULL,
		CreatedUtc datetime2 NOT NULL,
		CompletedUtc datetime2 NULL
	);
	CREATE INDEX IX_WhatsAppLog_TokenNumber_CreatedUtc ON dbo.WhatsAppLog (TokenNumber, CreatedUtc);
END;
GO

-- The text is for internal reference only; Infobip sends its own approved template.
DECLARE @ReminderText nvarchar(max) = N'Dear _EmployeeName_,

You have exercised _ExerciseOptions_ options (Exercise id _ExerciseNumber_) on _ExerciseDate_. The payment towards this exercise is pending.

Please make the payment within the next 14 days and complete the payment process in the M-ESOP portal to avoid reversal of these options.

Regards,
M-ESOP Team';
DECLARE @LapseText nvarchar(max) = N'Dear _EmployeeName_,

We have noticed for the exercise id _ExerciseNumber_ dated _ExerciseDate_, the payment has not been made. Request you to make the payment today in order to consider your application for transfer of shares.

If the payment is not made today, your exercised options will be lapsed.

Once the options are lapsed, they cannot be exercised anymore.

Regards,
M-ESOP Team';

INSERT dbo.WhatsAppTemplate (TemplateName, LanguageCode, PlaceholderOrder, ApprovedTemplateText, IsActive)
SELECT NewTemplate.TemplateName, N'en_GB', NewTemplate.PlaceholderOrder, NewTemplate.TemplateText, 0
FROM (VALUES
	(N'payment_pending_in_15', N'EmployeeName,ExerciseOptions,ExerciseNumber,ExerciseDate', @ReminderText),
	(N'payment_pending_in_21', N'EmployeeName,ExerciseOptions,ExerciseNumber,ExerciseDate', @ReminderText),
	(N'payment_pending_in_28', N'EmployeeName,ExerciseOptions,ExerciseNumber,ExerciseDate', @ReminderText),
	(N'payment_pending_lapse', N'EmployeeName,ExerciseNumber,ExerciseDate', @LapseText)
) AS NewTemplate (TemplateName, PlaceholderOrder, TemplateText)
WHERE NOT EXISTS (SELECT 1 FROM dbo.WhatsAppTemplate Existing WHERE Existing.TemplateName = NewTemplate.TemplateName);
GO

-- Templates are inserted inactive. Confirm each name and placeholder order with Infobip before activating.
