using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentPendingNotification
{
    internal static class WhatsAppService
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        public static void Send(WhatsAppMessage message)
        {
            long id;
            try { id = WhatsAppRepository.Start(message); }
            catch (Exception ex) { Console.Error.WriteLine("WhatsApp log creation failed; message not sent: " + ex.Message); return; }
            var result = Attempt(id, message);
            try { WhatsAppRepository.Complete(id, result); }
            catch (Exception ex) { Console.Error.WriteLine("WhatsApp log update failed for Id " + id + ": " + ex.Message); }
            if (result.Status != "Accepted") Console.Error.WriteLine("WhatsApp " + result.Status + "; log Id " + id);
        }

        private static WhatsAppResult Attempt(long id, WhatsAppMessage message)
        {
            var result = new WhatsAppResult { Status = "Failed" };
            var timer = Stopwatch.StartNew();
            bool sending = false;
            try { PrepareAndSend(id, message, result, ref sending); }
            catch (Exception ex) { result.Status = sending ? "Unknown" : "Failed"; result.ErrorMessage = ex.ToString(); }
            result.DurationMs = timer.ElapsedMilliseconds;
            return result;
        }

        private static void PrepareAndSend(long id, WhatsAppMessage message, WhatsAppResult result, ref bool sending)
        {
            if (!string.IsNullOrEmpty(message.ValidationError)) throw new InvalidOperationException(message.ValidationError);
            var url = GetApiUrl();
            var apiKey = GetSetting("WhatsAppApiKey");
            result.RequestBody = GetRequestBody(message);
            WhatsAppRepository.SaveRequest(id, result.RequestBody);
            sending = true;
            Post(url, apiKey, result);
        }

        private static string GetRequestBody(WhatsAppMessage message)
        {
            var template = WhatsAppRepository.GetTemplate(message.TemplateName);
            if (template == null) throw new InvalidOperationException("WhatsApp template is missing or inactive.");
            return BuildRequest(message, template);
        }

        private static string BuildRequest(WhatsAppMessage message, WhatsAppTemplate template)
        {
            if (string.IsNullOrEmpty(template.ApprovedTemplateName) || !Regex.IsMatch(template.ApprovedTemplateName, @"\A[a-z0-9_]+\z"))
                throw new InvalidOperationException("Configure an approved lowercase Infobip template name for " + message.TemplateName + ".");
            var content = new { templateName = template.ApprovedTemplateName, language = template.LanguageCode,
                templateData = new { body = new { placeholders = GetPlaceholders(template, message.Values) } } };
            var item = new { from = NormalizePhone(GetSetting("WhatsAppSender")), to = NormalizePhone(message.PhoneNo), content };
            return JsonConvert.SerializeObject(new { messages = new[] { item } });
        }

        private static List<string> GetPlaceholders(WhatsAppTemplate template, IDictionary<string, string> values)
        {
            if (string.IsNullOrWhiteSpace(template.LanguageCode)) throw new InvalidOperationException("Template language is missing.");
            if (string.IsNullOrWhiteSpace(template.PlaceholderOrder)) return new List<string>();
            return template.PlaceholderOrder.Split(',').Select(key => GetValue(key.Trim(), values)).ToList();
        }

        private static string GetValue(string key, IDictionary<string, string> values)
        {
            string value;
            if (values == null || !values.TryGetValue(key, out value) || string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("Missing value for WhatsApp placeholder: " + key);
            return value;
        }

        internal static string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || !Regex.IsMatch(phone.Trim(), @"^\+?[0-9 ()-]+$"))
                throw new ArgumentException("Invalid Indian mobile number format.");
            string digits = Regex.Replace(phone, @"[ ()+\-]", "");
            if (digits.Length == 12 && digits.StartsWith("91", StringComparison.Ordinal)) digits = digits.Substring(2);
            else if (digits.Length == 11 && digits.StartsWith("0", StringComparison.Ordinal)) digits = digits.Substring(1);
            if (!Regex.IsMatch(digits, @"^[6-9][0-9]{9}$") || digits.All(c => c == digits[0]))
                throw new ArgumentException("Invalid Indian mobile number.");
            return "91" + digits;
        }

        private static Uri GetApiUrl()
        {
            Uri url;
            if (!Uri.TryCreate(GetSetting("WhatsAppApiUrl"), UriKind.Absolute, out url) || url.Scheme != Uri.UriSchemeHttps || url.Host == "example.invalid")
                throw new ConfigurationErrorsException("WhatsAppApiUrl must be a configured HTTPS endpoint.");
            return url;
        }

        private static string GetSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value) || value == "REPLACE_ME") throw new ConfigurationErrorsException(key + " is not configured.");
            return value.Trim();
        }

        private static void Post(Uri url, string apiKey, WhatsAppResult result)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("App", apiKey);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Content = new StringContent(result.RequestBody, Encoding.UTF8, "application/json");
                using (var response = Client.SendAsync(request).GetAwaiter().GetResult()) ReadResponse(response, result);
            }
        }

        private static void ReadResponse(HttpResponseMessage response, WhatsAppResult result)
        {
            result.HttpStatusCode = (int)response.StatusCode;
            result.ResponseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode) { result.Status = result.HttpStatusCode >= 500 || result.HttpStatusCode == 408 ? "Unknown" : "Failed"; return; }
            var body = JObject.Parse(result.ResponseBody);
            result.MessageId = (string)body.SelectToken("messages[0].messageId");
            result.ProviderStatus = (string)body.SelectToken("messages[0].status.groupName");
            result.Status = GetResponseStatus(result);
        }

        private static string GetResponseStatus(WhatsAppResult result)
        {
            if (string.IsNullOrWhiteSpace(result.MessageId) || string.IsNullOrWhiteSpace(result.ProviderStatus)) return "Unknown";
            if (result.ProviderStatus == "PENDING" || result.ProviderStatus == "DELIVERED") return "Accepted";
            if (result.ProviderStatus == "REJECTED" || result.ProviderStatus == "UNDELIVERABLE" || result.ProviderStatus == "EXPIRED") return "Failed";
            return "Unknown";
        }
    }
}
