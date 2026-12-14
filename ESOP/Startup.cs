using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(ESOP.Startup))]

namespace ESOP
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);

            app.Use(async (context, next) =>
            {
                context.Response.Headers.Add("Strict-Transport-Security", new[] { "max-age=<expire-time>" });
                context.Response.Headers.Add("Content-Security-Policy", new[] { "<policy-directive>; <policy-directive>" });
                context.Response.Headers.Add("X-Content-Type-Options", new[] { "nosniff" });
                context.Response.Headers.Add("X-XSS-Protection", new[] { "1; mode=block" });
              //  context.Response.Headers.Add("X-Frame-Options", new[] { "SAMEORIGIN" });

                await next.Invoke();
            });
        }
    }
}


/*
  using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(ESOP.Startup))]

namespace ESOP
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}*/
