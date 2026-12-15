using System.Collections.Generic;

namespace PaymentPendingNotification
{
    internal class WhatsAppMessage
    {
        public string Source { get; set; }
        public string TemplateName { get; set; }
        public string TokenNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string PhoneNo { get; set; }
        public string ValidationError { get; set; }
        public IDictionary<string, string> Values { get; set; }
    }

    internal class WhatsAppTemplate
    {
        public string TemplateName { get; set; }
        public string ApprovedTemplateName { get; set; }
        public string LanguageCode { get; set; }
        public string PlaceholderOrder { get; set; }
    }

    internal class WhatsAppResult
    {
        public string Status { get; set; }
        public int? HttpStatusCode { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public string MessageId { get; set; }
        public string ProviderStatus { get; set; }
        public string ErrorMessage { get; set; }
        public long DurationMs { get; set; }
    }
}
