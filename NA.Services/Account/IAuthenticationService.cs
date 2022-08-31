using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Account
{
    public partial interface IAuthenticationService
    {
        void SignIn(NA.Data.Models.AppUser customer, bool createPersistentCookie);
        void SignOut();
        NA.Data.Models.AppUser GetAuthenticatedCustomer();
    }
}
