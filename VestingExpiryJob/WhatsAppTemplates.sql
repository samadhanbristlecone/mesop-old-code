-- Run against the database used by VestingExpiryJob after WhatsAppDatabase.sql.
-- Confirm names, language, placeholder order and wording with Infobip before activation.
DECLARE @ExpiryText nvarchar(max) = N'Dear _NAME_,

Please note that _OPTIONS_ options which were granted to you on _GRANTDATE_ & vested to you on _VESTINGDATE_ will expire on _EXPIRYDATE_. These options will be lapsed after the expiry date, hence request you to exercise the options before the expiry date.';
DECLARE @VestingText nvarchar(max) = N'Dear _NAME_,

Please note that _OPTIONS_ options against grant date _GRANTDATE_ is vested to you on _VESTINGDATE_ and are exercisable upto _EXPIRYDATE_. Please exercise the options before the expiry date.';

INSERT dbo.WhatsAppTemplate (TemplateName, ApprovedTemplateName, LanguageCode, PlaceholderOrder, ApprovedTemplateText, IsActive)
SELECT Template.TemplateName, Template.ApprovedTemplateName, N'en_GB', N'Name,Options,GrantDate,VestingDate,ExpiryDate', Template.TemplateText, 0
FROM (VALUES (N'ExpiryJob', N'expiry_job', @ExpiryText), (N'VestingJob', N'vesting_job', @VestingText)) AS Template (TemplateName, ApprovedTemplateName, TemplateText)
WHERE NOT EXISTS (SELECT 1 FROM dbo.WhatsAppTemplate Existing WHERE Existing.TemplateName = Template.TemplateName);
