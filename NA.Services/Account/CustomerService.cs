using NA.Data.Models;
using NA.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;



namespace NA.Services.Account
{
    public partial class CustomerService : ICustomerService
    {


        #region Fields


        private readonly NA.Data.Models.NewAppAccountDBEntities dbContext;
        private readonly IEncryptionService _encryptionService;

        private NA.Data.Models.AppUser _cachedCustomer;
        private readonly TimeSpan _expirationTimeSpan;

        #endregion

        #region Ctor

        public CustomerService()
        {
            this.dbContext = new Data.Models.NewAppAccountDBEntities();
            this._encryptionService = new Common.EncryptionService();
            this._expirationTimeSpan = FormsAuthentication.Timeout;
        }



        #endregion
        #region Methods

        #region Customers


        public virtual List<AppUser> GetAllCustomers()
        {
            var query = dbContext.AppUsers.Where(k => k.Deleted == false && k.Active);
            

            return query.ToList();
        }



        /// <summary>
        /// Delete a customer
        /// </summary>
        /// <param name="customer">Customer</param>
        public virtual void DeleteCustomer(AppUser customer)
        {
            if (customer == null)
                throw new ArgumentNullException("customer");

            customer.Deleted = true;
            customer.Active = false;
            dbContext.SaveChanges();
        }

        /// <summary>
        /// Gets a customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>A customer</returns>
        public virtual AppUser GetCustomerById(int customerId)
        {
            if (customerId == 0)
                return null;

            return dbContext.AppUsers.FirstOrDefault(k=>k.Id==customerId);


        }





        /// <summary>
        /// Gets a customer by GUID
        /// </summary>
        /// <param name="customerGuid">Customer GUID</param>
        /// <returns>A customer</returns>
        public virtual AppUser GetCustomerByGuid(Guid customerGuid)
        {
            if (customerGuid == Guid.Empty)
                return null;

            

            var query = from c in dbContext.AppUsers
                        where c.CustomerGuid == customerGuid
                        orderby c.Id
                        select c;
            return query.FirstOrDefault();

           

        }

        /// <summary>
        /// Get customer by email
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Customer</returns>
        public virtual AppUser GetCustomerByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var query = from c in dbContext.AppUsers
                        where c.Email == email
                        orderby c.Id
                        select c;
            return query.FirstOrDefault();

        }



        /// <summary>
        /// Get customer by username
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns>Customer</returns>
        public virtual AppUser GetCustomerByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            var query = from c in dbContext.AppUsers
                        where c.Username == username
                        orderby c.Id
                        select c;
            return query.FirstOrDefault();


        }



        /// <summary>
        /// Insert a customer
        /// </summary>
        /// <param name="customer">Customer</param>
        public virtual void InsertCustomer(AppUser customer)
        {
            if (customer == null)
                throw new ArgumentNullException("customer");

            dbContext.AppUsers.Add(customer);

            dbContext.SaveChanges();



        }

        /// <summary>
        /// Updates the customer
        /// </summary>
        /// <param name="customer">Customer</param>
        public virtual void UpdateCustomer(AppUser customer)
        {
            if (customer == null)
                throw new ArgumentNullException("customer");

            dbContext.SaveChanges();


        }


        #endregion

        #region Customer roles

        /// <summary>
        /// Delete a customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        public virtual void DeleteCustomerRole(AppRole customerRole)
        {
            if (customerRole == null)
                throw new ArgumentNullException("customerRole");



            dbContext.AppRoles.Remove(customerRole);
            dbContext.SaveChanges();


        }

        /// <summary>
        /// Gets a customer role
        /// </summary>
        /// <param name="customerRoleId">Customer role identifier</param>
        /// <returns>Customer role</returns>
        public virtual AppRole GetCustomerRoleById(int customerRoleId)
        {
            if (customerRoleId == 0)
                return null;

            return dbContext.AppRoles.FirstOrDefault(k=>k.Id==customerRoleId);
        }



        /// <summary>
        /// Inserts a customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        public virtual void InsertCustomerRole(AppRole customerRole)
        {
            if (customerRole == null)
                throw new ArgumentNullException("customerRole");

            dbContext.AppRoles.Add(customerRole);
            dbContext.SaveChanges();



        }

        /// <summary>
        /// Updates the customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        public virtual void UpdateCustomerRole(AppRole customerRole)
        {
            if (customerRole == null)
                throw new ArgumentNullException("customerRole");

            dbContext.SaveChanges();


        }

        #endregion

        #endregion






        /// <summary>
        /// Gets all customer roles
        /// </summary>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <returns>Customer role collection</returns>
        public virtual List<AppRole> GetAllCustomerRoles(bool showHidden = false)
        {

            var query = from cr in dbContext.AppRoles
                        orderby cr.Name
                        where (showHidden || cr.Active)
                        select cr;
            var customerRoles = query.ToList();
            return customerRoles;

        }


        #region Methods

        /// <summary>
        /// Validate customer
        /// </summary>
        /// <param name="usernameOrEmail">Username or email</param>
        /// <param name="password">Password</param>
        /// <returns>Result</returns>
        public virtual CustomerLoginResults ValidateCustomer(string usernameOrEmail, string password)
        {
            AppUser customer = GetCustomerByUsername(usernameOrEmail);


            if (customer == null)
                return CustomerLoginResults.CustomerNotExist;

            if (customer.Deleted)
                return CustomerLoginResults.Deleted;

            if (!customer.Active)
                return CustomerLoginResults.NotActive;


            string pwd = _encryptionService.EncryptText(password);


            bool isValid = pwd == customer.Password;
            if (!isValid)
                return CustomerLoginResults.WrongPassword;

            //save last login date

            return CustomerLoginResults.Successful;
        }

        /// <summary>
        /// Register customer
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Result</returns>
        public virtual CustomerRegistrationResult RegisterCustomer(CustomerRegistrationRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            if (request.Customer == null)
                throw new ArgumentException("Can't load current customer");

            var result = new CustomerRegistrationResult();

            if (String.IsNullOrEmpty(request.Email))
            {
                result.AddError("EmailIs Not Provided");
                return result;
            }
            if (!CommonHelper.IsValidEmail(request.Email))
            {
                result.AddError("WrongEmail");
                return result;
            }
            if (String.IsNullOrWhiteSpace(request.Password))
            {
                result.AddError("PasswordIsNotProvided");
                return result;
            }

            if (String.IsNullOrEmpty(request.Username))
            {
                result.AddError("UsernameIsNotProvided");
                return result;
            }

            //validate unique user
            if (GetCustomerByEmail(request.Email) != null)
            {
                result.AddError("EmailAlreadyExists");
                return result;
            }

            if (GetCustomerByUsername(request.Username) != null)
            {
                result.AddError("UsernameAlreadyExists");
                return result;
            }



            request.Customer.Email = request.Email;



            request.Customer.Password = _encryptionService.EncryptText(request.Password);


            request.Customer.Active = request.IsApproved;

            //add to 'Registered' role
            var registeredRole = GetCustomerRoleById(1);
            if (registeredRole == null)
                throw new Exception("'Registered' role could not be loaded");

            request.Customer.AppRoles.Add(registeredRole);

            InsertCustomer(request.Customer);


            return result;
        }

        /// <summary>
        /// Change password
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Result</returns>
        public virtual PasswordChangeResult ChangePassword(ChangePasswordRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            var result = new PasswordChangeResult();
            if (String.IsNullOrWhiteSpace(request.Email))
            {
                result.AddError("EmailIsNotProvided");
                return result;
            }
            if (String.IsNullOrWhiteSpace(request.NewPassword))
            {
                result.AddError("PasswordIsNotProvided");
                return result;
            }

            var customer = GetCustomerByUsername(request.Email);
            if (customer == null)
            {
                result.AddError("EmailNotFound");
                return result;
            }


            var requestIsValid = false;
            if (request.ValidateRequest)
            {
                //password
                string oldPwd = _encryptionService.EncryptText(request.OldPassword);


                bool oldPasswordIsValid = oldPwd == customer.Password;
                if (!oldPasswordIsValid)
                    result.AddError("OldPasswordDoesntMatch");

                if (oldPasswordIsValid)
                    requestIsValid = true;
            }
            else
                requestIsValid = true;


            //at this point request is valid
            if (requestIsValid)
            {

                customer.Password = _encryptionService.EncryptText(request.NewPassword);

                UpdateCustomer(customer);
            }

            return result;
        }

        public PasswordChangeResult Resetpassword(AppUser user, string newpassword)
        {
            if (user == null)
                throw new ArgumentNullException("request");

            var result = new PasswordChangeResult();

            if (user == null)
            {
                result.AddError("EmailNotFound");
                return result;
            }




            user.Password = _encryptionService.EncryptText(newpassword);

            UpdateCustomer(user);

            return result;
        }

        public virtual void SignIn(NA.Data.Models.AppUser customer, bool createPersistentCookie)
        {

            var now = getIndianDateTime(DateTime.UtcNow);
            var nowexpir = now.AddDays(20);




            var ticket = new FormsAuthenticationTicket(
                1 /*version*/,
                customer.Username,
                now,
                nowexpir,
                true,
               customer.Username,
                FormsAuthentication.FormsCookiePath);

            var encryptedTicket = FormsAuthentication.Encrypt(ticket);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
            cookie.HttpOnly = true;
            //if (ticket.IsPersistent)
            //{
                cookie.Expires = ticket.Expiration;
           // }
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
            var tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime time2 = TimeZoneInfo.ConvertTimeFromUtc(dt, tz);
            return time2;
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
            var customer = GetCustomerByUsername(usernameOrEmail);

            return customer;
        }


        public void InsertProfileDetails(NA.Data.Models.Profile profile)
        {
            if(profile!=null)
            {
                dbContext.Profiles.Add(profile);

                dbContext.SaveChanges();
            }

        }
        public void UpdateProfileDetails(NA.Data.Models.Profile profile)
        {
            if(profile!=null)
            {
                dbContext.SaveChanges();
            }
        }
        public void DeleteProfileDetails(NA.Data.Models.Profile profile)
        {
            if (profile != null)
            {
                dbContext.Profiles.Remove(profile);

                dbContext.SaveChanges();
            }
        }


        #endregion
    }

    public enum CustomerLoginResults
    {
        /// <summary>
        /// Login successful
        /// </summary>
        Successful = 1,
        /// <summary>
        /// Customer dies not exist (email or username)
        /// </summary>
        CustomerNotExist = 2,
        /// <summary>
        /// Wrong password
        /// </summary>
        WrongPassword = 3,
        /// <summary>
        /// Account have not been activated
        /// </summary>
        NotActive = 4,
        /// <summary>
        /// Customer has been deleted 
        /// </summary>
        Deleted = 5,
        /// <summary>
        /// Customer not registered 
        /// </summary>
        NotRegistered = 6,
    }


}
