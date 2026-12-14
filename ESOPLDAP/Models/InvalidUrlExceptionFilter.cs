using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Filters;

public class InvalidUrlExceptionFilter : ExceptionFilterAttribute
{
    public override void OnException(HttpActionExecutedContext actionExecutedContext)
    {
        if (actionExecutedContext.Exception is HttpResponseException)
            return;

        var response = actionExecutedContext.Request.CreateResponse(HttpStatusCode.NotFound,
            new
            {
                error = "The requested URL is not valid."
            });
        actionExecutedContext.Response = response;
    }
}
