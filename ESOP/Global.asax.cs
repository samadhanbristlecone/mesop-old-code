using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ESOP
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
#if debug
                        AreaRegistration.RegisterAllAreas();
#endif
            // AreaRegistration.RegisterAllAreas();
            //GlobalConfiguration.Configuration.IncludeErrorDetailPolicy =     IncludeErrorDetailPolicy.Always;
            MvcHandler.DisableMvcResponseHeader = true;
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        protected void Application_BeginRequest()
        {
            Response.AddHeader("X-Frame-Options", "SAMEORIGIN");
        }

        //protected void application_presendrequestheaders(object sender, eventargs e)
        //{
        //    httpcontext.current.response.headers.remove("x-powered-by");
        //    httpcontext.current.response.headers.remove("x-aspnet-version");
        //    httpcontext.current.response.headers.remove("x-aspnetmvc-version");
        //    httpcontext.current.response.headers.remove("server");

        //}
        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("x-powered-by");
            Response.Headers.Remove("x-aspnet-version");
            Response.Headers.Remove("x-aspnetmvc-version");
            Response.Headers.Remove("Server");
            //Response.Headers.Remove("Set-Cookie");
        }
    }
}
