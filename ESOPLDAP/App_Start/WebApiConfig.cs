
using System.Web.Http;
using System.Web.Http.Cors;
using ESOP.Helper;
using Microsoft.Owin.Security.OAuth;

namespace ESOPLDAP
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes
            //config.SuppressDefaultHostAuthentication();
            //config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));
            config.MapHttpAttributeRoutes();
            //var corsAttr = new EnableCorsAttribute("http://10.228.0.9,https://mesop-uat.m-devsecops.com,https://uat.mesop.in,https://www.mesop.in,https://mesop.in,http://localhost:8100,http://localhost:8080,http://localhost:4200,http://rq2mitcapcs.corp.mahindra.com:8001,http://localhost:55048", "*", "*", "authtoken");
            var corsAttr = new EnableCorsAttribute("http://10.231.0.118,https://mesop.m-devsecops.com,https://mesop-api.m-devsecops.com,https://mesopwwebapp.azurewebsites.net,https://apiprd.mesop.in,http://10.228.0.9,https://mesop-uat.m-devsecops.com,https://mazumesopwap.azurewebsites.net,https://uat.mesop.in,https://www.mesop.in,https://mesop.in,http://localhost:8100,http://localhost:8080,http://localhost:4200,http://rq2mitcapcs.corp.mahindra.com:8001,http://localhost:55048", "*", "*", "authtoken");
            //var corsAttr = new EnableCorsAttribute("*", "*", "*", "authtoken");
            config.EnableCors(corsAttr);

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            //config.Filters.Add(new SAPAuthorizationAttribute());

            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.Objects;
            config.Formatters.Remove(config.Formatters.XmlFormatter);


        }


    }
}
