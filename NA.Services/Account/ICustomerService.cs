using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Account
{
    public partial interface ICustomerService
    {
        #region Customers


        List<NA.Data.Models.AppUser> GetAllCustomers(); //Int32.MaxValue

        /// <summary>
        /// Delete a customer
        /// </summary>
        /// <param name="customer">Customer</param>
        void DeleteCustomer(NA.Data.Models.AppUser customer);

        /// <summary>
        /// Gets a customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>A customer</returns>
        NA.Data.Models.AppUser GetCustomerById(int customerId);




        /// <summary>
        /// Gets a customer by GUID
        /// </summary>
        /// <param name="customerGuid">Customer GUID</param>
        /// <returns>A customer</returns>
        NA.Data.Models.AppUser GetCustomerByGuid(Guid customerGuid);

        /// <summary>
        /// Get customer by email
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>Customer</returns>
        NA.Data.Models.AppUser GetCustomerByEmail(string email);


        /// <summary>
        /// Get customer by username
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns>Customer</returns>
        NA.Data.Models.AppUser GetCustomerByUsername(string username);



        /// <summary>
        /// Insert a customer
        /// </summary>
        /// <param name="customer">Customer</param>
        void InsertCustomer(NA.Data.Models.AppUser customer);

        /// <summary>
        /// Updates the customer
        /// </summary>
        /// <param name="customer">Customer</param>
        void UpdateCustomer(NA.Data.Models.AppUser customer);


        #endregion

        #region Customer roles

        /// <summary>
        /// Delete a customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        void DeleteCustomerRole(NA.Data.Models.AppRole customerRole);

        /// <summary>
        /// Gets a customer role
        /// </summary>
        /// <param name="customerRoleId">Customer role identifier</param>
        /// <returns>Customer role</returns>
        NA.Data.Models.AppRole GetCustomerRoleById(int customerRoleId);



        /// <summary>
        /// Gets all customer roles
        /// </summary>
        /// <param name="showHidden">A value indicating whether to show hidden records</param>
        /// <returns>Customer role collection</returns>
        List<NA.Data.Models.AppRole> GetAllCustomerRoles(bool showHidden = false);

        /// <summary>
        /// Inserts a customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        void InsertCustomerRole(NA.Data.Models.AppRole role);

        /// <summary>
        /// Updates the customer role
        /// </summary>
        /// <param name="customerRole">Customer role</param>
        void UpdateCustomerRole(NA.Data.Models.AppRole customerRole);

        #endregion


        /// <summary>
        /// Validate customer
        /// </summary>
        /// <param name="usernameOrEmail">Username or email</param>
        /// <param name="password">Password</param>
        /// <returns>Result</returns>
        CustomerLoginResults ValidateCustomer(string usernameOrEmail, string password);

        /// <summary>
        /// Register customer
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Result</returns>
        CustomerRegistrationResult RegisterCustomer(CustomerRegistrationRequest request);

        /// <summary>
        /// Change password
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Result</returns>
        PasswordChangeResult ChangePassword(ChangePasswordRequest request);

        /// <summary>
        /// Change password
        /// </summary>
        /// <param name="request">Request</param>
        /// <returns>Result</returns>
        PasswordChangeResult Resetpassword(NA.Data.Models.AppUser user, string newpassword);


        void SignIn(NA.Data.Models.AppUser customer, bool createPersistentCookie);
        void SignOut();
        NA.Data.Models.AppUser GetAuthenticatedCustomer();


        void InsertProfileDetails(NA.Data.Models.Profile profile);
        void UpdateProfileDetails(NA.Data.Models.Profile profile);
        void DeleteProfileDetails(NA.Data.Models.Profile profile);

    }
}
