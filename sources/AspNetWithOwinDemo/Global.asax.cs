using System;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace AspNetWithOwinDemo
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        // ----------------------------------------------------------------------------------------
        // Application
        // ----------------------------------------------------------------------------------------

        protected void Application_Start()
        {
            TraceHelper.TraceMethod();

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        // ----------------------------------------------------------------------------------------
        // User Session
        // ----------------------------------------------------------------------------------------

        protected void Session_Start(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Session_End(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        // ----------------------------------------------------------------------------------------
        // Request
        // ----------------------------------------------------------------------------------------

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }
    }
}
