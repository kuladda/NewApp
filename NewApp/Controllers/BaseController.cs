
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Account;
using NewApp.Libraries;
using NA.Services.Logging;

namespace NewApp.Controllers
{
    public abstract class BaseController : Controller
    {

        /// <summary>
        /// Log exception
        /// </summary>
        /// <param name="exc">Exception</param>
        protected void LogException(Exception exc)
        {
            
            var _customerService = new NA.Services.Account.CustomerService();

            if (HttpContext != null && HttpContext.User != null)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

                var logger = new NA.Services.Logging.Logger();

                if (logger != null)
                    logger.Error(exc.Message, exc, user);

            }

        }
        /// <summary>
        /// Display success notification
        /// </summary>
        /// <param name="message">Message</param>
        /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request</param>
        protected virtual void SuccessNotification(string message, bool persistForTheNextRequest = true)
        {
            AddNotification(NotifyType.Success, message, persistForTheNextRequest);
        }
        /// <summary>
        /// Display error notification
        /// </summary>
        /// <param name="message">Message</param>
        /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request</param>
        protected virtual void ErrorNotification(string message, bool persistForTheNextRequest = true)
        {
            AddNotification(NotifyType.Error, message, persistForTheNextRequest);
        }
        /// <summary>
        /// Display error notification
        /// </summary>
        /// <param name="exception">Exception</param>
        /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request</param>
        /// <param name="logException">A value indicating whether exception should be logged</param>
        protected virtual void ErrorNotification(Exception exception, bool persistForTheNextRequest = true, bool logException = true)
        {
            if (logException)
                LogException(exception);
            AddNotification(NotifyType.Error, exception.Message, persistForTheNextRequest);
        }
        /// <summary>
        /// Display notification
        /// </summary>
        /// <param name="type">Notification type</param>
        /// <param name="message">Message</param>
        /// <param name="persistForTheNextRequest">A value indicating whether a message should be persisted for the next request</param>
        protected virtual void AddNotification(NotifyType type, string message, bool persistForTheNextRequest)
        {
            string dataKey = string.Format("SG.notifications.{0}", type);
            if (persistForTheNextRequest)
            {
                TempData[dataKey] = message;
            }
            else
            {
                ViewData[dataKey] = message;
            }
        }


        public virtual int CurrentProjectId
        {
            get
            {
                if (TempData["ProjectId"] == null)
                    return 0;

                return int.Parse(TempData["ProjectId"].ToString());
            }
            set
            {
                TempData["ProjectId"] = value;
            }
        }


    }
}