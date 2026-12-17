-- Run against the database used by VestingExpiryJob after WhatsAppDatabase.sql.
-- Confirm names, language, placeholder order and wording with Infobip before activation.
INSERT dbo.WhatsAppTemplate (TemplateName, ApprovedTemplateName, LanguageCode, PlaceholderOrder, ApprovedTemplateText, IsActive)
SELECT Template.TemplateName, Template.ApprovedTemplateName, N'en', N'Name,Options,GrantDate,VestingDate,ExpiryDate', NULL, 0
FROM (VALUES (N'ExpiryJob', N'mesop_options_expiry_reminder'), (N'VestingJob', N'mesop_options_vesting_update')) AS Template (TemplateName, ApprovedTemplateName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.WhatsAppTemplate Existing WHERE Existing.TemplateName = Template.TemplateName);
