using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Http;
using System.Web.Routing;
using NA.Services.Logging;

namespace NewApp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            //Session.Timeout = 60;
        }

        protected void Application_Error(Object sender, EventArgs e)
        {
            var exception = Server.GetLastError();

            //log error
            LogException(exception);
            //process 404 HTTP errors
            var httpException = exception as HttpException;
            if (httpException != null && httpException.GetHttpCode() == 404)
            {
                var webHelper = new NA.Services.Common.WebHelper();
                if (!webHelper.IsStaticResource(this.Request))
                {
                    Response.Clear();
                    Server.ClearError();
                    Response.TrySkipIisCustomErrors = true;
                    Response.Redirect("~/Common/PageNotFound");
                }
            }
            else
            {
                Response.Redirect("~/Common/ErrorPage");
            }

        }



        protected void LogException(Exception exc)
        {
            if (exc == null)
                return;

            //ignore 404 HTTP errors
            var httpException = exc as HttpException;
            if (httpException != null && httpException.GetHttpCode() == 404)
                return;

            try
            {
                var _customerService = new NA.Services.Account.CustomerService();
                if (HttpContext.Current != null && HttpContext.Current.User != null)
                {
                    var user = _customerService.GetCustomerByUsername(HttpContext.Current.User.Identity.Name);
                    var logger = new NA.Services.Logging.Logger();
                    if (logger != null)
                        logger.Error(exc.Message, exc, user);
                }
            }
            catch (Exception ex)
            {
                //
            }
        }
    }
}
