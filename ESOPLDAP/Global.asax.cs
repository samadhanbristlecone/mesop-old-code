using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ESOPLDAP
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {

           // AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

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
