using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json.Serialization;
using System.Web.Http.Cors;

namespace ESOP
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            // Configure Web API to use only bearer token authentication.
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            //var cors = new System.Web.Http.Cors.EnableCorsAttribute("http://10.175.16.92,http://10.175.16.93,http://localhost:8100,localhost:8080,localhost:4200,capacitor://localhost,ionic://localhost,http://localhost,http://104.211.76.95,http://mesop.in,https://mesop.in,http://www.mesop.in,https://www.mesop.in,http://uat.mesop.in,https://uat.mesop.in,http://www.uat.mesop.in,https://www.uat.mesop.in", "*", "*");
            //var cors = new System.Web.Http.Cors.EnableCorsAttribute("*", "*", "*");

            /*   EnableCorsAttribute cors = new EnableCorsAttribute("https://uat.mesop.in,https://www.mesop.in,https://mesop.in,http://localhost:8100,http://localhost:8080,http://localhost:4200,http://localhost:36217", "*", "*", "authtoken"); */ //test vapt

            var cors = new EnableCorsAttribute(
               //origins: "http://10.231.0.118,https://mesop.m-devsecops.com,http://10.228.0.9,https://mesop-uat.m-devsecops.com,https://uat.mesop.in,https://www.mesop.in,https://mesop.in,http://localhost:8100,http://localhost:8080,http://localhost:4200,http://localhost:36217",
               origins: "http://10.231.0.118,https://mesop.m-devsecops.com,https://mesop-api.m-devsecops.com,https://mesopwwebapp.azurewebsites.net,https://apiprd.mesop.in,http://10.228.0.9,https://mesop-uat.m-devsecops.com,https://uat.mesop.in,https://www.mesop.in,https://mesop.in,http://localhost:8100,http://localhost:8080,http://localhost:4200,http://localhost:36217",
               headers: "*",
               methods: "*",
               exposedHeaders: "authtoken"
            
           );

            //EnableCorsAttribute cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            config.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling
= Newtonsoft.Json.ReferenceLoopHandling.Ignore;

            
        }
    }
}
