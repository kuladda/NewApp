using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Libraries
{
    public class NewAppAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext == null || filterContext.HttpContext == null)
                return;

            HttpRequestBase request = filterContext.HttpContext.Request;
            if (request == null)
                return;

            string actionName = filterContext.ActionDescriptor.ActionName;
            if (String.IsNullOrEmpty(actionName))
                return;

            string controllerName = filterContext.Controller.ToString();
            if (String.IsNullOrEmpty(controllerName))
                return;

            //don't apply filter to child methods
            if (filterContext.IsChildAction)
                return;



            if (!request.IsAuthenticated)
            {

                filterContext.Result = new HttpUnauthorizedResult();

                return;
            }
            //else
            //{
            //    //var webHelper = EngineContext.Current.Resolve<IWebHelper>();
            //    //var loginPageUrl = webHelper.GetStoreLocation() + "login";
            //    //var loginPageUrl = new UrlHelper(filterContext.RequestContext).RouteUrl("login");
            //    //filterContext.Result = new RedirectResult(loginPageUrl);
            //    filterContext.Result = new HttpUnauthorizedResult();
            //}
        }
    }
}