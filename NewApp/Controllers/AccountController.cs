using NewApp.Models.Account;
using NA.Services.Account;
using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Blog;
using NA.Services.Common;

namespace NewApp.Controllers
{
    public class AccountController : BaseController
    {
       
        public readonly ICustomerService _customerService;
        public readonly IBlogService _blogService;
        private readonly IDirectoryService _directoryService;

        public AccountController()
        {
            this._customerService = new NA.Services.Account.CustomerService();
            this._blogService = new NA.Services.Blog.BlogService();
            this._directoryService = new NA.Services.Common.DirectoryService();
        }
        //
        // GET: /Account/
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model, string returnUrl)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var loginResult = _customerService.ValidateCustomer(model.UserName, model.Password);
                    switch (loginResult)
                    {
                        case CustomerLoginResults.Successful:
                            {
                                var customer = _customerService.GetCustomerByUsername(model.UserName);

                                Session["Customer"] = customer;

                                //sign in new customer
                                _customerService.SignIn(customer, model.RememberMe);
                               

                                if (String.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                                    return RedirectToAction("Index", "Dashboard", null);

                                return Redirect(returnUrl);
                            }
                        case CustomerLoginResults.CustomerNotExist:
                            ModelState.AddModelError("", "Customer does Not Exist");
                            break;
                        case CustomerLoginResults.Deleted:
                            ModelState.AddModelError("", "Customer Deleted");
                            break;
                        case CustomerLoginResults.NotActive:
                            ModelState.AddModelError("", "Custome does Not Active");
                            break;
                        case CustomerLoginResults.NotRegistered:
                            ModelState.AddModelError("", "User Not Registered");
                            break;
                        case CustomerLoginResults.WrongPassword:
                        default:
                            ModelState.AddModelError("", "Wrong Credentials");
                            break;
                    }
                }

            }
            catch (Exception ex)
            {
                LogException(ex);
                AddNotification(NotifyType.Error, "There is some exception. Please contact the administrator!!", true);
                return RedirectToAction("ErrorPage", "Common");
            }

            return View(model);
        }


        public ActionResult Logout()
        {
            //activity log
            _customerService.SignOut();
            Session["Customer"] = null;
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// workshopid
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult Register(string returnUrl)
        {

            var model = new RegisterModel();

        

            return View(model);
        }

        [HttpPost]
        public ActionResult Register(RegisterModel model, FormCollection form, string returnUrl)
        {

            var user = _customerService.GetCustomerByUsername(model.Email);
            if (user != null)
            {
                ModelState.AddModelError("", "User Name '" + model.Email + "' Already exist!!!!!.");

            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Invalid confirm password!!!!!");
            }
                      

            if (ModelState.IsValid)
            {                   
                    try
                    {

                        var memberUser = new NA.Data.Models.AppUser
                        {
                            CustomerGuid = Guid.NewGuid(),
                            Email = model.Email,
                            Username = model.Email,
                            Password = model.Password,
                            PasswordSalt = "",
                            Active = true,
                            Deleted=false,
                            IsSystemAccount=false,
                            LastActivityDateUtc=DateTime.UtcNow,
                            AppId=1,
                            CreatedOnUtc = DateTime.UtcNow
                        };


                        _customerService.InsertCustomer(memberUser);

                        memberUser.AppRoles.Add(_customerService.GetAllCustomerRoles().Where(k => k.Name == "Registered").FirstOrDefault());                       

                        _customerService.UpdateCustomer(memberUser);

                        var changePassResult = _customerService.ChangePassword(new NA.Services.Account.ChangePasswordRequest(model.Email, false, model.Password));

                        if(changePassResult.Success)
                        {
                            var uProfile = new NA.Data.Models.Profile
                            {
                                FirstName=model.FirstName,
                                MiddleName=model.MiddleName,
                                LastName=model.LastName,
                                IsDefault=true,
                                Email=model.Email,
                                MobileNo=model.MobileNo,
                                UserId=memberUser.Id,
                                CreatedOnUtc=DateTime.UtcNow
                            };

                            memberUser.Profiles.Add(uProfile);
                            _customerService.UpdateCustomer(memberUser);
                        }

                        _customerService.SignOut();

                        _customerService.SignIn(memberUser, true);


                        if (String.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                            return RedirectToAction("Index", "Home", null);

                        return Redirect(returnUrl);

                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                        AddNotification(NotifyType.Error, "There is some exception. Please contact the administrator!!", true);
                        return RedirectToAction("ErrorPage", "Common");
                    }

             
            }           

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult ManageUser()
        {
            var model = new ManageUserViewModel();
            model.UserList = _customerService.GetAllCustomers();
           
            var roles = _customerService.GetAllCustomerRoles();
            model.UserRoles.Add(new SelectListItem() { Value = "0", Text = "Select Role" });
            foreach (var item in roles)
            {
                model.UserRoles.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name });
            }           

            return View(model);
        }

        [HttpPost]
        public ActionResult ManageUser(ManageUserViewModel model)
        {
            int selectedroleid = 0;
            model.UserList = _customerService.GetAllCustomers();

            var roles = _customerService.GetAllCustomerRoles();
            if (int.TryParse(model.SelectedRole, out selectedroleid))
            {
                if (selectedroleid > 0)
                {
                    //var role = roles.Where(k => k.Id == selectedroleid).FirstOrDefault();
                    model.UserList = model.UserList.Where(k => k.AppRoles.Count(j => j.Id == selectedroleid) > 0).ToList();
                }
            }

            model.UserRoles.Add(new SelectListItem() { Value = "0", Text = "Select Role" });
            foreach (var item in roles)
            {
                model.UserRoles.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected = item.Id == selectedroleid });
            }

            

            return View(model);
        }

        public ActionResult AddUser()
        {

            var model = new NewUserViewModel();

            var roles = _customerService.GetAllCustomerRoles(true);
            model.RoleList.Add(new SelectListItem { Text = "Select Role", Value = "0" });
            foreach (var item in roles)
            {
                if (!item.Name.Equals("Registered"))
                    model.RoleList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() });
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult AddUser(NewUserViewModel model, FormCollection form)
        {

            var user = _customerService.GetCustomerByUsername(model.Email);
            if (user != null)
            {
                ModelState.AddModelError("", "User Name '" + model.Email + "' Already exist!!!!!.");

            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Invalid confirm password!!!!!");
            }


            if (ModelState.IsValid)
            {
                try
                {

                    var memberUser = new NA.Data.Models.AppUser
                    {
                        CustomerGuid = Guid.NewGuid(),
                        Email = model.Email,
                        Username = model.Email,
                        Password = model.Password,
                        PasswordSalt = "",
                        Active = true,
                        Deleted = false,
                        IsSystemAccount = false,
                        LastActivityDateUtc = DateTime.UtcNow,
                        AppId = 1,
                        CreatedOnUtc = DateTime.UtcNow
                    };


                    _customerService.InsertCustomer(memberUser);

                    memberUser.AppRoles.Add(_customerService.GetAllCustomerRoles().Where(k => k.Name == "Registered").FirstOrDefault());

                    var sRole = _customerService.GetAllCustomerRoles().FirstOrDefault(k => k.Id == model.SelectedRoleId);

                    memberUser.AppRoles.Add(sRole);

                    _customerService.UpdateCustomer(memberUser);

                    
                    var changePassResult = _customerService.ChangePassword(new NA.Services.Account.ChangePasswordRequest(model.Email, false, model.Password));
                    if (changePassResult.Success)
                    {
                        var uProfile = new NA.Data.Models.Profile
                        {
                            FirstName = model.FirstName,
                            MiddleName = model.MiddleName,
                            LastName = model.LastName,
                            IsDefault = true,
                            Email = model.Email,
                            MobileNo = model.MobileNo,
                            UserId = memberUser.Id,
                            CreatedOnUtc = DateTime.UtcNow
                        };

                        memberUser.Profiles.Add(uProfile);
                        _customerService.UpdateCustomer(memberUser);

                        if (sRole.Name.Equals("Blogger"))
                        {
                            string dName = uProfile.FirstName;
                            if (!string.IsNullOrEmpty(uProfile.MiddleName))
                            {
                                dName = dName + " " + uProfile.MiddleName;
                            }
                            if (!string.IsNullOrEmpty(uProfile.LastName))
                            {
                                dName = dName + " " + uProfile.LastName;
                            }
                            var bAuthor = new NA.Data.Models.Blog_Author
                            {
                                DisplayName = dName,
                                IsActive=true,
                                UserId=memberUser.Id,
                                AddedOn=DateTime.UtcNow
                            };
                            _blogService.InsertBlogAuthor(bAuthor);

                        }
                    }

                    AddNotification(NotifyType.Success, "User Added successfully!", true);

                    return RedirectToAction("ManageUser", "Account", null);

                

                }
                catch (Exception ex)
                {
                    LogException(ex);
                    AddNotification(NotifyType.Error, "There is some exception. Please contact the administrator!!", true);
                    return RedirectToAction("ErrorPage", "Common");
                }


            }

            var roles = _customerService.GetAllCustomerRoles(true);
            model.RoleList.Add(new SelectListItem { Text = "Select Role", Value = "0" });
            foreach (var item in roles)
            {
                if (!item.Name.Equals("Registered"))
                    model.RoleList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() ,Selected=item.Id==model.SelectedRoleId});
            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult Resetpassword(int id)
        {
            var user = _customerService.GetCustomerById(id);
            var model = new ResetpasswordViewModel();

            model.UserName = user.Username;

            return View(model);
        }

        [HttpPost]
        public ActionResult Resetpassword(int id, ResetpasswordViewModel model)
        {
            var user = _customerService.GetCustomerById(id);
            if (model.Password != model.Confrimpassword)
            {
                ModelState.AddModelError("", "Password not matching!!!");
            }

            if (ModelState.IsValid)
            {

                try
                {
                    var changePassResult = _customerService.Resetpassword(user, model.Password);
                    if (!changePassResult.Success)
                    {
                        TempData["Message"] = "Please reset the passwork of User  '" + user.Username + "' !!!!!.";
                    }
                    return RedirectToAction("ManageUser");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }


            }
            model.UserName = user.Username;
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult ChangePassword()
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            var model = new ResetpasswordViewModel();

            model.UserName = user.Username;

            return View(model);
        }

        [HttpPost]
        public ActionResult ChangePassword(ResetpasswordViewModel model)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            if (model.Password != model.Confrimpassword)
            {
                ModelState.AddModelError("", "Password not matching!!!");
            }

            if (ModelState.IsValid)
            {

                try
                {
                    var changePassResult = _customerService.Resetpassword(user, model.Password);
                    if (!changePassResult.Success)
                    {
                        TempData["Message"] = "Please reset the passwork of User  '" + user.Username + "' !!!!!.";
                    }
                    return RedirectToAction("ManageUser");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }


            }
            model.UserName = user.Username;
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UserProfile(int id, NewApp.Models.Account.ProfileViewModel model)
        {
            var user = _customerService.GetCustomerById(id);
            if(user==null)
            {

            }

            var uProfile = user.Profiles.FirstOrDefault(k=>k.IsDefault==true);

            if (ModelState.IsValid)
            {
                if (uProfile != null)
                {
                    uProfile.FirstName = model.FirstName;
                    uProfile.MiddleName = model.MiddleName;
                    uProfile.LastName = model.LastName;
                    uProfile.MobileNo=model.MobileNo;
                    uProfile.Email=model.Email;
                    uProfile.Gender=model.Gender;
                    uProfile.Pincode=model.Pincode;
                    uProfile.DateOfBirth=model.DateOfBirth;
                    uProfile.City=model.City;
                    uProfile.Address1=model.Address1;
                    uProfile.Address2 = model.Address2;

                    if(model.CountryId>0)
                        uProfile.CountryId = model.CountryId;
                    if(model.DistrictId>0)
                        uProfile.DistrictId = model.DistrictId;
                    if(model.StateId>0)
                        uProfile.StateId=model.StateId;

                    
                }
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            model.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.CountryId });
            }

            

            model.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.CountryId);
                foreach (var item in states)
                {
                    model.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.StateId });
                }
            }


            model.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.StateId);
                foreach (var item in districts)
                {
                    model.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.DistrictId });
                }
            }
                        


            return View(model);
        }

        [HttpPost]
        public ActionResult UserProfile(int id)
        {
            var user = _customerService.GetCustomerById(id);
            if (user == null)
            {

            }

            var model = new NewApp.Models.Account.ProfileViewModel();

            var uProfile = user.Profiles.FirstOrDefault(k => k.IsDefault == true);

            if (uProfile != null)
            {
                model.FirstName = uProfile.FirstName;
                model.MiddleName = uProfile.MiddleName;
                model.LastName = uProfile.LastName;
                model.MobileNo = uProfile.MobileNo;
                model.Email = uProfile.Email;
                model.Gender = uProfile.Gender;
                model.Pincode = uProfile.Pincode;
                model.DateOfBirth = uProfile.DateOfBirth;
                model.City = uProfile.City;
                model.Address1 = uProfile.Address1;
                model.Address2 = uProfile.Address2;
                model.CountryId = uProfile.CountryId;
                model.DistrictId = uProfile.DistrictId;
                model.StateId = uProfile.StateId;
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            model.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.CountryId });
            }



            model.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.CountryId);
                foreach (var item in states)
                {
                    model.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.StateId });
                }
            }


            model.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.StateId);
                foreach (var item in districts)
                {
                    model.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.DistrictId });
                }
            }



            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult ProfileInfo()
        {
            var model = new NewApp.Models.Account.ProfileViewModel();
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            if(user!=null)
            {
                var uProfile = user.Profiles.FirstOrDefault();
                if(uProfile!=null)
                {
                    model.FirstName = uProfile.FirstName;
                    model.MiddleName = uProfile.MiddleName;
                    model.LastName = uProfile.LastName;
                    model.Gender = uProfile.Gender;
                    model.DateOfBirth = uProfile.DateOfBirth;
                    model.Address1 = uProfile.Address1;
                    model.Address2 = uProfile.Address2;
                    model.City = uProfile.City;
                    model.Pincode = uProfile.Pincode;
                    model.MobileNo = uProfile.MobileNo;
                    model.Email = uProfile.Email;
                    model.CountryId = uProfile.CountryId;
                    model.StateId = uProfile.StateId;
                    model.DistrictId = uProfile.DistrictId;
                }
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female",Selected=model.Gender=="Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            var countries = _directoryService.GetCountryList();
            model.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            foreach (var item in countries)
            {
                model.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=item.Id==model.CountryId });

            }
            model.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if(model.CountryId>0)
            {
                var states = _directoryService.GetStateList((int)model.CountryId);
                foreach (var item in states)
                {
                     model.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=model.StateId==item.Id });
                }
            }
            model.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if(model.StateId>0)
            {
                var districtes = _directoryService.GetDistrictList((int)model.StateId);
                foreach (var item in districtes)
                {
                    model.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.DistrictId == item.Id });
                }
            }
            return View(model);
        }


        [HttpPost]
        public ActionResult ProfileInfo(NewApp.Models.Account.ProfileViewModel model)
        {

            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            if (user != null)
            {
                var uProfile = user.Profiles.FirstOrDefault();
                if(uProfile==null)
                {
                    uProfile = new NA.Data.Models.Profile();
                    uProfile.UserId = user.Id;
                    uProfile.FirstName = model.FirstName;
                    uProfile.MiddleName = model.MiddleName;
                    uProfile.LastName = model.LastName;
                    uProfile.Gender = model.Gender;
                    uProfile.DateOfBirth = model.DateOfBirth;
                    uProfile.Address1 = model.Address1;
                    uProfile.Address2 = model.Address2;
                    uProfile.City = model.City;
                    uProfile.Pincode = model.Pincode;
                    uProfile.MobileNo = model.MobileNo;
                    uProfile.Email = model.Email;

                    if(model.CountryId>0)
                        uProfile.CountryId = model.CountryId;

                    if(model.StateId>0)
                        uProfile.StateId = model.StateId;

                    if(model.DistrictId>0)
                        uProfile.DistrictId = model.DistrictId;

                    _customerService.InsertProfileDetails(uProfile);

                    AddNotification(NotifyType.Success, "Profile details updated successfully!",true);
                }
                else
                {
                    uProfile.UserId = user.Id;
                    uProfile.FirstName = model.FirstName;
                    uProfile.MiddleName = model.MiddleName;
                    uProfile.LastName = model.LastName;
                    uProfile.Gender = model.Gender;
                    uProfile.DateOfBirth = model.DateOfBirth;
                    uProfile.Address1 = model.Address1;
                    uProfile.Address2 = model.Address2;
                    uProfile.City = model.City;
                    uProfile.Pincode = model.Pincode;
                    uProfile.MobileNo = model.MobileNo;
                    uProfile.Email = model.Email;

                    if (model.CountryId > 0)
                        uProfile.CountryId = model.CountryId;

                    if (model.StateId > 0)
                        uProfile.StateId = model.StateId;

                    if (model.DistrictId > 0)
                        uProfile.DistrictId = model.DistrictId;

                    _customerService.UpdateProfileDetails(uProfile);

                    AddNotification(NotifyType.Success, "Profile details updated successfully!", true);
                }
                
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            var countries = _directoryService.GetCountryList();
            model.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            foreach (var item in countries)
            {
                model.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.CountryId });

            }
            model.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.CountryId);
                foreach (var item in states)
                {
                    model.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.StateId == item.Id });
                }
            }
            model.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.StateId > 0)
            {
                var districtes = _directoryService.GetDistrictList((int)model.StateId);
                foreach (var item in districtes)
                {
                    model.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.DistrictId == item.Id });
                }
            }
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult ProfileImage()
        {
            ProfileImageViewModel model = new ProfileImageViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ProfileImage(ProfileImageViewModel model)
        {

            if(ModelState.IsValid)
            {

                if (model.file != null && model.file.ContentLength > 0)
                {
                    var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                    try
                    {


                        var fileName = System.IO.Path.GetFileName(model.file.FileName);
                        string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                        fileName = prefix + fileName;
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/ProfileImages/"), fileName);


                        NA.Data.Models.Picture pics=new NA.Data.Models.Picture{
                            Title="Profile Image",
                            IsDefault=true,
                            Path=fileName,
                            DisplayOrder=0
                        };

                        user.Pictures.Add(pics);
                        _customerService.UpdateCustomer(user);

                        model.file.SaveAs(path);

                        AddNotification(NotifyType.Success, "Profile Photo uploaded successfully!", true);
                    }
                    catch (Exception ex)
                    {
                        TempData["Message"] = ex.Message;
                    }
                }

               
            }

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public JsonResult DeleteUser(int id)
        {
            NA.Data.Models.AppUser temp = _customerService.GetCustomerById(id);

            string str = "";

            if (temp != null)
            {

                try
                {
                    _customerService.DeleteCustomer(temp);
                    AddNotification(NotifyType.Success, "User deleted successfullly!", true);
                    str = "Yes";
                }
                catch (Exception ex)
                {
                    AddNotification(NotifyType.Error, ex.Message, true);
                    str = "No";
                }
            }
            else
            {
                str = "No";
            }

            return Json(str, JsonRequestBehavior.AllowGet);
        }
	}
}