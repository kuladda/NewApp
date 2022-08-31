using System;
using System.Web;
using System.Web.Security;

namespace NA.Services.Account
{
    public partial class FormsAuthenticationService : IAuthenticationService
    {
        //private readonly IHttpContextBaseWrapper _httpContext;
        private readonly ICustomerService _customerService;
        private NA.Data.Models.AppUser _cachedCustomer;
        private readonly TimeSpan _expirationTimeSpan;
        



        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="httpContext">HTTP context</param>
        /// <param name="customerService">Customer service</param>
        /// <param name="customerSettings">Customer settings</param>
        public FormsAuthenticationService(
            ICustomerService customerService)
        {
            //this._httpContext = httpContext;
            this._customerService = customerService;
            this._expirationTimeSpan = FormsAuthentication.Timeout;
        }

        public virtual void SignIn(NA.Data.Models.AppUser customer, bool createPersistentCookie)
        {

            var now =getIndianDateTime(DateTime.Now);

            var ticket = new FormsAuthenticationTicket(
                1 /*version*/,
                customer.Username,
                now,
                now.Add(_expirationTimeSpan),
                createPersistentCookie,
               customer.Username,
                FormsAuthentication.FormsCookiePath);

            var encryptedTicket = FormsAuthentication.Encrypt(ticket);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            cookie.HttpOnly = true;
            if (ticket.IsPersistent)
            {
                cookie.Expires = ticket.Expiration;
            }
            cookie.Secure = FormsAuthentication.RequireSSL;
            cookie.Path = FormsAuthentication.FormsCookiePath;
            if (FormsAuthentication.CookieDomain != null)
            {
                cookie.Domain = FormsAuthentication.CookieDomain;
            }

            HttpContext.Current.Response.Cookies.Add(cookie);
            _cachedCustomer = customer;


        }


        public DateTime getIndianDateTime(DateTime dt)
        {
          
            dt = DateTime.SpecifyKind(dt, DateTimeKind.Unspecified);

            return TimeZoneInfo.ConvertTime(dt, TimeZoneInfo.Local, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
        }

        public virtual void SignOut()
        {
            try
            {
                _cachedCustomer = null;
                FormsAuthentication.SignOut();
            }
            catch { }
        }

        public virtual NA.Data.Models.AppUser GetAuthenticatedCustomer()
        {
            if (_cachedCustomer != null)
                return _cachedCustomer;

            if (HttpContext.Current == null ||
                HttpContext.Current.Request == null ||
                !HttpContext.Current.Request.IsAuthenticated ||
                !(HttpContext.Current.User.Identity is FormsIdentity))
            {
                return null;
            }

            var formsIdentity = (FormsIdentity)HttpContext.Current.User.Identity;
            var customer = GetAuthenticatedCustomerFromTicket(formsIdentity.Ticket);
            if (customer != null && customer.Active && !customer.Deleted)
                _cachedCustomer = customer;
            return _cachedCustomer;
        }

        public virtual NA.Data.Models.AppUser GetAuthenticatedCustomerFromTicket(FormsAuthenticationTicket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException("ticket");

            var usernameOrEmail = ticket.UserData;

            if (String.IsNullOrWhiteSpace(usernameOrEmail))
                return null;
            var customer = _customerService.GetCustomerByUsername(usernameOrEmail);

            return customer;
        }


    }
}
