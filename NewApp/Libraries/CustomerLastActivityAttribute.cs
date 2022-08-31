using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Account;
using NA.Services.Common;

namespace NewApp.Libraries
{
    public class CustomerLastActivityAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            if (filterContext == null || filterContext.HttpContext == null || filterContext.HttpContext.Request == null)
                return;

            //don't apply filter to child methods
            if (filterContext.IsChildAction)
                return;

            //only GET requests
            if (!String.Equals(filterContext.HttpContext.Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
                return;



            var _customerService = new NA.Services.Account.CustomerService();


            if (HttpContext.Current != null && HttpContext.Current.User != null)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.Current.User.Identity.Name);
                if (user != null)
                {

                    var webHelper = new NA.Services.Common.WebHelper();

                    //update IP address
                    string currentIpAddress = webHelper.GetCurrentIpAddress();
                    if (!String.IsNullOrEmpty(currentIpAddress))
                    {
                        if (!currentIpAddress.Equals(user.LastIpAddress, StringComparison.InvariantCultureIgnoreCase))
                        {
                            user.LastIpAddress = currentIpAddress;
                        }
                    }


                    user.LastLoginDateUtc = DateTime.UtcNow;
                    _customerService.UpdateCustomer(user);

                }

            }
        }


    }


    public enum NotifyType
    {
        Success,
        Error
    }
}