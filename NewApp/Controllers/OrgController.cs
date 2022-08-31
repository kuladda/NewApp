using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Organization;
using NewApp.Libraries;
using NA.Services.Account;
using NA.Services.Common;

namespace NewApp.Controllers
{
    public class OrgController : BaseController
    {
        private readonly IOrganizationService _orgService;
        private readonly ICustomerService _customerService;
        private readonly IDirectoryService _directoryService;

        public OrgController()
        {
            this._orgService = new OrganizationService();
            this._customerService = new CustomerService();
            this._directoryService = new NA.Services.Common.DirectoryService();
        }


        //
        // GET: /Org/
        [NewAppAuthorizeAttribute]
        public ActionResult Index()
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            var model = _orgService.GetAllOrganization();

            if (user.AppRoles.Count(k => k.Name == "Owner") > 0)
            {
                model = model.Where(k => k.OwnerId == user.Id).ToList();
            }
            else if (user.AppRoles.Count(k => k.Name == "Administrator") <= 0)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Dashboard");
            }

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewOrg()
        {
            var model = new NewApp.Models.org.OrgViewModel();

            model.Address.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.Address.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.CountryId });
            }
            
            model.Address.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.Address.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.Address.CountryId);
                foreach (var item in states)
                {
                    model.Address.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.StateId });
                }
            }


            model.Address.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.Address.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.Address.StateId);
                foreach (var item in districts)
                {
                    model.Address.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.DistrictId });
                }
            }

            model.OrgTypeList.Add(new SelectListItem { Text = "Select Organization Type", Value = "0" });
            var orgtypes = _orgService.GetOrganizationType();
            foreach (var item in orgtypes)
            {
                model.OrgTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() });
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult NewOrg(NewApp.Models.org.OrgViewModel model)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            var temp = _customerService.GetCustomerByUsername(model.Address.EmailId);
            if (temp != null)
            {
                ModelState.AddModelError("", "User Name '" + model.Address.EmailId + "' already exist!!!!!.");
            }

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Invalid confirm password!!!!!");
            }
            
            if(model.Address.CountryId<=0)
            {
                ModelState.AddModelError("", "Please select the Country!");
            }

            if (model.Address.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the State!");
            }

            if (model.Address.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the District!");
            }

            if (model.TypeOfOrganizationId <= 0)
            {
                ModelState.AddModelError("", "Please select the type of Organization!");
            }

            if (model.Gender == "0")
            {
                ModelState.AddModelError("", "Please select the gender of owner!");
            }


            if(_orgService.GetOrganizationByCode(model.Code).Count>0)
            {
                ModelState.AddModelError("", "Please enter different organization code because this orgranization code already exist!!");
            }

            if (ModelState.IsValid)
            {
                try
                {

                    var memberUser = new NA.Data.Models.AppUser
                    {
                        CustomerGuid = Guid.NewGuid(),
                        Email = model.Address.EmailId,
                        Username = model.Address.EmailId,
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
                    memberUser.AppRoles.Add(_customerService.GetAllCustomerRoles().Where(k => k.Name == "Owner").FirstOrDefault());

                    _customerService.UpdateCustomer(memberUser);


                    var changePassResult = _customerService.ChangePassword(new NA.Services.Account.ChangePasswordRequest(model.Address.EmailId, false, model.Password));
                    if (changePassResult.Success)
                    {
                        var uProfile = new NA.Data.Models.Profile
                        {
                            FirstName = model.OwnerFirstName,
                            MiddleName = model.OwnerMiddleName,
                            LastName = model.OwnerLastName,
                            Gender=model.Gender,
                            IsDefault = true,
                            Email = model.Address.EmailId,
                            MobileNo = model.Address.ContactNo,
                            CountryId=model.Address.CountryId,
                            StateId=model.Address.StateId,
                            DistrictId=model.Address.DistrictId,
                            City=model.Address.City,
                            Pincode=model.Address.Pincode,
                            Address1=model.Address.Address1,
                            Address2=model.Address.Address2,                            
                            UserId = memberUser.Id,
                            CreatedOnUtc = DateTime.UtcNow
                        };

                        memberUser.Profiles.Add(uProfile);
                        _customerService.UpdateCustomer(memberUser);

                      
                    }

                    var add = new NA.Data.Models.Address
                    {
                        EmailId = model.Address.EmailId,
                        ContactNo = model.Address.ContactNo,
                        CountryId = model.Address.CountryId,
                        StateId = model.Address.StateId,
                        DistrictId = model.Address.DistrictId,
                        City = model.Address.City,
                        PinCode = model.Address.Pincode,
                        Address1 = model.Address.Address1,
                        Address2 = model.Address.Address2
                    };
                    _directoryService.InsertAddress(add);

                    var org = new NA.Data.Models.Organization
                    {
                        OrganizationCode=model.Code,
                        Name=model.Name,
                        Address=add,
                        ContactNo=model.Address.ContactNo,
                        Description=model.Description,
                        IsActive=true,
                        Website=model.Website,
                        TypeOfOrganizationId=model.TypeOfOrganizationId,
                        CreatedOnUtc=DateTime.UtcNow,
                        CreatedBy=user.Id
                    };
                    _orgService.InsertOrganization(org);

                    var emp = new NA.Data.Models.Employee
                    {                       
                        FirstName=model.OwnerFirstName,
                        MiddleName=model.OwnerMiddleName,
                        LastName=model.OwnerLastName,
                        OrgId=org.Id,
                        Gender=model.Gender
                    };

                    _orgService.InsertEmployee(emp);

                    org.OwnerId = emp.Id;

                    _orgService.SaveOrg(org);

                    AddNotification(NotifyType.Success, "organization Added successfully!", true);

                    return RedirectToAction("Index");



                }
                catch (Exception ex)
                {
                    LogException(ex);
                    AddNotification(NotifyType.Error, "There is some exception. Please contact the administrator!!", true);
                    return RedirectToAction("ErrorPage", "Common");
                }

            }
            
            model.Address.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.Address.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.CountryId });
            }



            model.Address.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.Address.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.Address.CountryId);
                foreach (var item in states)
                {
                    model.Address.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.StateId });
                }
            }


            model.Address.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.Address.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.Address.StateId);
                foreach (var item in districts)
                {
                    model.Address.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.DistrictId });
                }
            }

            model.OrgTypeList.Add(new SelectListItem { Text = "Select Organization Type", Value = "0" });
            var orgtypes = _orgService.GetOrganizationType();
            foreach (var item in orgtypes)
            {
                model.OrgTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected=model.TypeOfOrganizationId==item.Id });
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UpdateOrg(int id)
        {
            var org = _orgService.GetOrganizationById(id);

            if(org==null)
            {
                AddNotification(NotifyType.Error, "Invalid Update Request!", true);
                return RedirectToAction("Index");
            }

            var model = new NewApp.Models.org.OrgViewModel {
                Code = org.OrganizationCode,
                Name = org.Name,
                Description = org.Description,
                IsActive = true,  
                TypeOfOrganizationId=org.TypeOfOrganizationId==null?0:(int)org.TypeOfOrganizationId,
                Website = org.Website
            };

            if(org.Employee!=null)
            {
                model.OwnerFirstName = org.Employee.FirstName;
                model.OwnerMiddleName = org.Employee.MiddleName;
                model.OwnerLastName = org.Employee.LastName;
                model.Gender = org.Employee.Gender.Trim();
            }

            if (org.Address != null)
            {
                model.Address.Address1 = org.Address.Address1;
                model.Address.Address2 = org.Address.Address2;
                model.Address.City = org.Address.City;
                model.Address.Pincode = org.Address.PinCode;
                model.Address.ContactNo = org.Address.ContactNo;
                model.Address.ContactCode = org.Address.ContactCode;
                model.Address.EmailId = org.Address.EmailId;
                model.Address.CountryId = org.Address.CountryId==null?0:(int)org.Address.CountryId;
                model.Address.StateId = org.Address.StateId == null ? 0 : (int)org.Address.StateId;
                model.Address.DistrictId = org.Address.DistrictId == null ? 0 : (int)org.Address.DistrictId;
            }

            model.Address.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.Address.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.CountryId });
            }



            model.Address.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.Address.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.Address.CountryId);
                foreach (var item in states)
                {
                    model.Address.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.StateId });
                }
            }


            model.Address.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.Address.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.Address.StateId);
                foreach (var item in districts)
                {
                    model.Address.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.DistrictId });
                }
            }

            model.OrgTypeList.Add(new SelectListItem { Text = "Select Organization Type", Value = "0" });
            var orgtypes = _orgService.GetOrganizationType();
            foreach (var item in orgtypes)
            {
                model.OrgTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=item.Id==model.TypeOfOrganizationId });
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult UpdateOrg(int id,NewApp.Models.org.OrgViewModel model)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
           
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Invalid confirm password!!!!!");
            }

            if (model.Address.CountryId <= 0)
            {
                ModelState.AddModelError("", "Please select the Country!");
            }

            if (model.Address.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the State!");
            }

            if (model.Address.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the District!");
            }

            if (model.TypeOfOrganizationId <= 0)
            {
                ModelState.AddModelError("", "Please select the type of Organization!");
            }

            var org = _orgService.GetOrganizationById(id);

            if (org.OrganizationCode!=model.Code && _orgService.GetOrganizationByCode(model.Code).Count > 0)
            {
                ModelState.AddModelError("", "Please enter different organization code because this orgranization code already exist!!");
            }

            if (model.Gender == "0")
            {
                ModelState.AddModelError("", "Please select the gender of owner!");
            }

            if (ModelState.IsValid)
            {
                
                try
                {
                     org.OrganizationCode = model.Code;
                        org.Name = model.Name;
                        org.ContactNo = model.Address.ContactNo;
                        org.Description = model.Description;
                        org.IsActive = model.IsActive;
                        org.Website = model.Website;
                        org.TypeOfOrganizationId = model.TypeOfOrganizationId;

                    org.Address.EmailId = model.Address.EmailId;
                        org.Address.ContactNo = model.Address.ContactNo;
                        org.Address.CountryId = model.Address.CountryId;
                        org.Address.StateId = model.Address.StateId;
                        org.Address.DistrictId = model.Address.DistrictId;
                        org.Address.City = model.Address.City;
                        org.Address.PinCode = model.Address.Pincode;
                        org.Address.Address1 = model.Address.Address1;
                        org.Address.Address2 = model.Address.Address2;

                     
                       org.Employee.FirstName = model.OwnerFirstName;
                        org.Employee.MiddleName = model.OwnerMiddleName;
                        org.Employee.LastName = model.OwnerLastName;
                        org.Employee.Gender = model.Gender;

                    _orgService.SaveOrg(org);

                    AddNotification(NotifyType.Success, "organization updated successfully!", true);

                    return RedirectToAction("Index");

                }
                catch (Exception ex)
                {
                    LogException(ex);
                    AddNotification(NotifyType.Error, "There is some exception. Please contact the administrator!!", true);
                    return RedirectToAction("ErrorPage", "Common");
                }

            }

            model.Address.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            var countries = _directoryService.GetCountryList();
            foreach (var item in countries)
            {
                model.Address.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.CountryId });
            }



            model.Address.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.Address.CountryId > 0)
            {
                var states = _directoryService.GetStateList((int)model.Address.CountryId);
                foreach (var item in states)
                {
                    model.Address.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.StateId });
                }
            }


            model.Address.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.Address.StateId > 0)
            {
                var districts = _directoryService.GetDistrictList((int)model.Address.StateId);
                foreach (var item in districts)
                {
                    model.Address.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = item.Id == model.Address.DistrictId });
                }
            }

            model.OrgTypeList.Add(new SelectListItem { Text = "Select Organization Type", Value = "0" });
            var orgtypes = _orgService.GetOrganizationType();
            foreach (var item in orgtypes)
            {
                model.OrgTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.TypeOfOrganizationId == item.Id });
            }

            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            return View(model);
        }

        public ActionResult OrgEmployees(int id)
        {
            var model = _orgService.GetOrganizationById(id);
            if(model==null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Index");
            }
            return View(model);
        }
	}
}