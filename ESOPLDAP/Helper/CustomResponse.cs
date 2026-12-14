using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace ESOPLDAP.Helper
{
   
        public class CustomResult : IHttpActionResult
        {
            private readonly IHttpActionResult _decorated;
            private readonly Action<HttpResponseMessage> _response;
            private readonly string _AuthReponse;

            public CustomResult(IHttpActionResult decorated, Action<HttpResponseMessage> response,string AuthReponse)
            {
                _decorated = decorated;
                _response = response;
                _AuthReponse = AuthReponse;
            }

            public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
            {
                var response = await _decorated.ExecuteAsync(cancellationToken);
            response.Headers.Add("authtoken", _AuthReponse);
            _response(response);

                return response;
            }
        }
    //public class CustomOkResult<T> : OkNegotiatedContentResult<T>
    //{

        //    public CustomOkResult(T content, ApiController controller)
        //        : base(content, controller) { }

        //    public CustomOkResult(T content, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
        //        : base(content, contentNegotiator, request, formatters) { }

        //    public string ETagValue { get; set; }

        //    public override async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        //    {
        //        HttpResponseMessage response = await base.ExecuteAsync(cancellationToken);

        //        response.Headers.ETag = new EntityTagHeaderValue(this.ETagValue);

        //        return response;
        //    }
        //}
        //public class CustomResponse : IHttpActionResult
        //{
        //    string _value;
        //    HttpRequestMessage _request;

        //    public CustomResponse(string value, HttpRequestMessage request)
        //    {
        //        _value = value;
        //        _request = request;
        //    }
        //    public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        //    {
        //        var response = new HttpResponseMessage()
        //        {
        //            Content = new StringContent(_value),
        //            RequestMessage = _request
        //        };
        //        return Task.FromResult(response);
        //    }
        //}
    }