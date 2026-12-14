using System;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Caching;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ESOP.Helper
{

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class RateLimitAttribute : ActionFilterAttribute
    {
        private readonly int _requestsLimit;
        private readonly int _intervalInSeconds;

        public RateLimitAttribute(int requestsLimit, int intervalInSeconds)
        {
            _requestsLimit = requestsLimit;
            _intervalInSeconds = intervalInSeconds;
        }

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var ipAddress = GetClientIpAddress(actionContext.Request);
            var cacheKey = $"RateLimit:{ipAddress}:{actionContext.ActionDescriptor.ActionName}";

            var requestCount = (int?)HttpRuntime.Cache[cacheKey] ?? 0;
            if (requestCount >= _requestsLimit)
            {
                var response = actionContext.Request.CreateErrorResponse(
                    (HttpStatusCode)429, // Too Many Requests
                    "Rate limit exceeded. Please try again later."
                );
                actionContext.Response = response;
                return;
            }

            requestCount++;
            HttpRuntime.Cache.Insert(cacheKey, requestCount, null, DateTime.Now.AddSeconds(_intervalInSeconds), Cache.NoSlidingExpiration);

            base.OnActionExecuting(actionContext);
        }

        private string GetClientIpAddress(HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey("MS_HttpContext"))
            {
                var httpContext = (HttpContextWrapper)request.Properties["MS_HttpContext"];
                return httpContext.Request.UserHostAddress;
            }

            if (request.Properties.ContainsKey("System.ServiceModel.Channels.RemoteEndpointMessageProperty"))
            {
                var remoteEndpoint = (string)request.Properties["System.ServiceModel.Channels.RemoteEndpointMessageProperty"];
                return remoteEndpoint.Split(':')[0];
            }

            return null;
        }
    }


}