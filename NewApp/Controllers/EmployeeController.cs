using NA.Services.Account;
using NA.Services.Common;
using NA.Services.Employee;
using NA.Services.Organization;
using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class EmployeeController : BaseController
    {
        private readonly IEmployeeService _employeeService;
        private readonly IOrganizationService _orgService;
        private readonly IDirectoryService _directoryService;
        private readonly ICustomerService _customerService;
        public EmployeeController()
        {
            this._employeeService = new EmployeeService();
            this._orgService = new OrganizationService();
            this._directoryService = new DirectoryService();
            this._customerService = new CustomerService();
        }
        //
        // GET: /Employee/
        [NewAppAuthorize]
        public ActionResult Index(int id)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            

            var model = new NewApp.Models.Employee.EmployeeListViewModel();

            if (id > 0)
            {
                model.SelectedOrg = id;
                model.EmployeeList = _employeeService.GetAllEmployee(model.SelectedOrg);
            }
            else
            {
                model.SelectedOrg = 0;

                model.EmployeeList = _employeeService.GetAllEmployee();
            }

             model.OrgList.Add(new SelectListItem { Text = "Select Organization", Value = "0" });

             //var orglist = (from ta in model.EmployeeList where ta!=null
             //               select new{ Id=ta.Organization.Id,Name=ta.Organization.Name}).Distinct().ToList();

             var orglist = _orgService.GetAllOrganization();

             foreach (var item in orglist)
             {
                 model.OrgList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=model.SelectedOrg==item.Id });
             }

            if (user.AppRoles.Count(k => k.Name == "Administrator")< 0)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Index","Home");
            }

            return View(model);
        }

        //
        // GET: /Employee/
        [HttpPost]
        [NewAppAuthorize]
        public ActionResult Index(NewApp.Models.Employee.EmployeeListViewModel model)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            if (user.AppRoles.Count(k => k.Name == "Administrator") < 0)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Index", "Home");
            }

            if(model.SelectedOrg>0)            
                model.EmployeeList = _employeeService.GetAllEmployee(model.SelectedOrg);
            else
                model.EmployeeList = _employeeService.GetAllEmployee();

            model.OrgList.Add(new SelectListItem { Text = "Select Organization", Value = "0" });

            var orglist = _orgService.GetAllOrganization();

            foreach (var item in orglist)
            {
                model.OrgList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=model.SelectedOrg==item.Id });
            }

            

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewEmployee(int id)
        {
            var model = new NewApp.Models.Employee.EmployeeViewModel();
            model.Organization = _orgService.GetOrganizationById(id);
            if(model.Organization==null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index");
            }
            model.Code =_employeeService.GetEmployeeCode();

            PrepareEmployeeModel(model);

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult NewEmployee(int id, NewApp.Models.Employee.EmployeeViewModel model)
        {            
            model.Organization = _orgService.GetOrganizationById(id);
            if (model.Organization == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index");
            }

            if (string.IsNullOrEmpty(model.EmailId))
            {
                ModelState.AddModelError("", "Please enter the valid email id!");                
            }
            
            if (string.IsNullOrEmpty(model.MobileNo))
            {
                ModelState.AddModelError("", "Please enter valid mobile no!");
            }
            

            if(model.Gender=="0")
            {
                ModelState.AddModelError("", "Please select the gender of employee!");
            }

            if (model.DayBirth<=0)
            {
                ModelState.AddModelError("", "Please select the birth day of employee!");
            }

            if (model.MonthBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth month of employee!");
            }
            if (model.YearBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth year of employee!");
            }
            if (model.EmployeeTypeId <= 0)
            {
                ModelState.AddModelError("", "Please select the type of employee!");
            }
            if (model.DesignationId <= 0)
            {
                ModelState.AddModelError("", "Please select the designation of employee!");
            }
            

            if(model.PostalAddress.CountryId<=0)
            {
                ModelState.AddModelError("", "Please select the country of postal address!");
            }

            if (model.PostalAddress.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the state of postal address!");
            }
            if (model.PostalAddress.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the district of postal address!");
            }
            
            if (model.ParmanentAddress.CountryId <= 0)
            {
                ModelState.AddModelError("", "Please select the country of parmanent address!");
            }

            if (model.ParmanentAddress.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the state of parmanent address!");
            }
            if (model.ParmanentAddress.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the district of parmanent address!");
            }

            if(ModelState.IsValid)
            {
                #region comment Add User Profile
                //var memberUser = new NA.Data.Models.AppUser
                //{
                //    CustomerGuid = Guid.NewGuid(),
                //    Email = model.EmailId,
                //    Username = model.EmailId,
                //    Password = model.MobileNo,
                //    PasswordSalt = "",
                //    Active = true,
                //    Deleted = false,
                //    IsSystemAccount = false,
                //    LastActivityDateUtc = DateTime.UtcNow,
                //    AppId = 1,
                //    CreatedOnUtc = DateTime.UtcNow
                //};


                //_customerService.InsertCustomer(memberUser);

                //memberUser.AppRoles.Add(_customerService.GetAllCustomerRoles().Where(k => k.Name == "Registered").FirstOrDefault());
                //memberUser.AppRoles.Add(_customerService.GetAllCustomerRoles().Where(k => k.Name == "Emplyee").FirstOrDefault());

                //_customerService.UpdateCustomer(memberUser);


                //var changePassResult = _customerService.ChangePassword(new NA.Services.Account.ChangePasswordRequest(model.EmailId, false, model.MobileNo));
                //if (changePassResult.Success)
                //{
                //    var uProfile = new NA.Data.Models.Profile
                //    {
                //        FirstName = model.FirstName,
                //        MiddleName = model.MiddleName,
                //        LastName = model.LastName,
                //        Gender = model.Gender,
                //        IsDefault = true,
                //        Email = model.EmailId,
                //        MobileNo = model.MobileNo,
                //        CountryId = model.ParmanentAddress.CountryId,
                //        StateId = model.ParmanentAddress.StateId,
                //        DistrictId = model.ParmanentAddress.DistrictId,
                //        City = model.ParmanentAddress.City,
                //        Pincode = model.ParmanentAddress.Pincode,
                //        Address1 = model.ParmanentAddress.Address1,
                //        Address2 = model.ParmanentAddress.Address2,
                //        UserId = memberUser.Id,
                //        CreatedOnUtc = DateTime.UtcNow
                //    };

                //    memberUser.Profiles.Add(uProfile);
                //    _customerService.UpdateCustomer(memberUser);


                //}
                #endregion

                var parmanentaddress = new NA.Data.Models.Address
                {
                    Address1=model.ParmanentAddress.Address1,
                    Address2=model.ParmanentAddress.Address2,
                    CountryId=model.ParmanentAddress.CountryId,
                    StateId=model.ParmanentAddress.StateId,
                    DistrictId=model.ParmanentAddress.DistrictId,
                    City=model.ParmanentAddress.City,
                    PinCode=model.ParmanentAddress.Pincode
                };

                _directoryService.InsertAddress(parmanentaddress);

                var postaladdress = new NA.Data.Models.Address
                {
                    Address1 = model.PostalAddress.Address1,
                    Address2 = model.PostalAddress.Address2,
                    CountryId = model.PostalAddress.CountryId,
                    StateId = model.PostalAddress.StateId,
                    DistrictId = model.PostalAddress.DistrictId,
                    City = model.PostalAddress.City,
                    PinCode = model.PostalAddress.Pincode
                };

                _directoryService.InsertAddress(postaladdress);

                var employee = new NA.Data.Models.Employee
                {
                    EmployeeCode=model.Code,
                    FirstName=model.FirstName,
                    MiddleName=model.MiddleName,
                    LastName=model.LastName,
                    Gender=model.Gender.Trim(),
                    DayBirth=model.DayBirth,
                    MonthBirth=model.MonthBirth,
                    YearBirth=model.YearBirth,
                    EmplyeeTypeId=model.EmployeeTypeId,
                    DesignationId=model.DesignationId,
                    MobileNo=model.MobileNo,
                    AlternateMobileNo=model.AlternateMobileNo,
                    EmailId=model.EmailId,
                    PersonalEmailId=model.PersonalEmailId,
                    ResignDate=DateTime.UtcNow,
                   IsActive=true
                };

                employee.PostalAddressId = postaladdress.Id;
                employee.ParmanentAddressId = parmanentaddress.Id;

                if (model.MaritalId > 0)
                    employee.MaritalStatusId = model.MaritalId;
                if (model.DepartmentId > 0)
                    employee.DepartmentId = model.DepartmentId;

                employee.JoinDate = model.JoiningDate;
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                if(user!=null)
                {
                    employee.AddedBy = user.Id;
                    employee.AddedOnUtc = DateTime.UtcNow;
                }

                employee.IsActive = true;
                

                _employeeService.InsertEmployee(employee);

                AddNotification(NotifyType.Success, "Employee added successfully!", true);

                return RedirectToAction("Index", new { id = employee.Organization.Id });
            }

            PrepareEmployeeModel(model);

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UpdateEmployee(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index","Org");
            }
            var model = new NewApp.Models.Employee.EmployeeViewModel();
            model.Organization = employee.Organization;

            model.Code = employee.EmployeeCode;
            model.FirstName = employee.FirstName;
            model.MiddleName = employee.MiddleName;
            model.LastName = employee.LastName;

            model.Gender = employee.Gender;
            model.DayBirth = employee.DayBirth == null ? 0 : (int)employee.DayBirth;
            model.MonthBirth = employee.MonthBirth == null ? 0 : (int)employee.MonthBirth;
            model.YearBirth = employee.YearBirth == null ? 0 : (int)employee.YearBirth;

            if (employee.JoinDate != null)
                model.JoiningDate = employee.JoinDate;

            model.MaritalId = employee.MaritalStatu == null ? 0 : (int)employee.MaritalStatusId;
            model.EmployeeTypeId = employee.EmplyeeType == null ? 0 : (int)employee.EmplyeeTypeId;
            model.DesignationId = employee.Designation == null ? 0 : (int)employee.DesignationId;
            model.DepartmentId = employee.Department == null ? 0 : (int)employee.DepartmentId;

            model.MobileNo = employee.MobileNo;
            model.EmailId = employee.EmailId;
            model.AlternateMobileNo = employee.AlternateMobileNo;
            model.PersonalEmailId = employee.PersonalEmailId;

            if(employee.Address!=null)
            {
                model.ParmanentAddress.Address1 = employee.Address.Address1;
                model.ParmanentAddress.Address2 = employee.Address.Address2;
                model.ParmanentAddress.CountryId = employee.Address.Country == null ? 0 : (int)employee.Address.CountryId;
                model.ParmanentAddress.DistrictId = employee.Address.District == null ? 0 : (int)employee.Address.DistrictId;
                model.ParmanentAddress.StateId = employee.Address.State == null ? 0 : (int)employee.Address.StateId;
                model.ParmanentAddress.City = employee.Address.City;
                model.ParmanentAddress.Pincode = employee.Address.PinCode;
            }

            if (employee.Address1 != null)
            {
                model.PostalAddress.Address1 = employee.Address1.Address1;
                model.PostalAddress.Address2 = employee.Address1.Address2;
                model.PostalAddress.CountryId = employee.Address1.Country == null ? 0 : (int)employee.Address1.CountryId;
                model.PostalAddress.DistrictId = employee.Address1.District == null ? 0 : (int)employee.Address1.DistrictId;
                model.PostalAddress.StateId = employee.Address1.State == null ? 0 : (int)employee.Address1.StateId;
                model.PostalAddress.City = employee.Address1.City;
                model.PostalAddress.Pincode = employee.Address1.PinCode;
            }

            PrepareEmployeeModel(model);
            
           
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult UpdateEmployee(int id, NewApp.Models.Employee.EmployeeViewModel model)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Org");
            }

            if (string.IsNullOrEmpty(model.EmailId))
            {
                ModelState.AddModelError("", "Please enter the valid email id!");
            }

            if (string.IsNullOrEmpty(model.MobileNo))
            {
                ModelState.AddModelError("", "Please enter valid mobile no!");
            }


            if (model.Gender == "0")
            {
                ModelState.AddModelError("", "Please select the gender of employee!");
            }

            if (model.DayBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth day of employee!");
            }

            if (model.MonthBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth month of employee!");
            }
            if (model.YearBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth year of employee!");
            }
            if (model.EmployeeTypeId <= 0)
            {
                ModelState.AddModelError("", "Please select the type of employee!");
            }
            if (model.DesignationId <= 0)
            {
                ModelState.AddModelError("", "Please select the designation of employee!");
            }


            if (model.PostalAddress.CountryId <= 0)
            {
                ModelState.AddModelError("", "Please select the country of postal address!");
            }

            if (model.PostalAddress.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the state of postal address!");
            }
            if (model.PostalAddress.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the district of postal address!");
            }

            if (model.ParmanentAddress.CountryId <= 0)
            {
                ModelState.AddModelError("", "Please select the country of parmanent address!");
            }

            if (model.ParmanentAddress.StateId <= 0)
            {
                ModelState.AddModelError("", "Please select the state of parmanent address!");
            }
            if (model.ParmanentAddress.DistrictId <= 0)
            {
                ModelState.AddModelError("", "Please select the district of parmanent address!");
            }

            if (ModelState.IsValid)
            {
                employee.EmployeeCode = model.Code;
                employee.FirstName=model.FirstName;
                employee.MiddleName=model.MiddleName;
                employee.LastName=model.LastName;

                employee.Gender = model.Gender.Trim();
                employee.DayBirth=model.DayBirth;
                employee.MonthBirth=model.MonthBirth;
                employee.YearBirth=model.YearBirth;

                if (model.JoiningDate != null)
                    employee.JoinDate = model.JoiningDate;

                if (model.MaritalId > 0)
                    employee.MaritalStatusId = model.MaritalId;

                if (model.EmployeeTypeId > 0)
                    employee.EmplyeeTypeId = model.EmployeeTypeId;

                if (model.DesignationId > 0)
                    employee.DesignationId = model.DesignationId;

                if (model.DepartmentId > 0)
                    employee.DepartmentId = model.DepartmentId;


                employee.MobileNo = model.MobileNo;
                employee.EmailId = model.EmailId;
                employee.AlternateMobileNo = model.AlternateMobileNo;
                employee.PersonalEmailId = model.PersonalEmailId;

                if (employee.Address != null)
                {
                    employee.Address.Address1 = model.ParmanentAddress.Address1;
                    employee.Address.Address2 = model.ParmanentAddress.Address2;

                    if (model.ParmanentAddress.CountryId > 0)
                        employee.Address.CountryId = model.ParmanentAddress.CountryId;

                    if (model.ParmanentAddress.StateId > 0)
                        employee.Address.StateId = model.ParmanentAddress.StateId;

                    if (model.ParmanentAddress.DistrictId > 0)
                        employee.Address.DistrictId = model.ParmanentAddress.DistrictId;

                    employee.Address.City = model.ParmanentAddress.City;
                    employee.Address.PinCode = model.ParmanentAddress.Pincode;
                }

                if (employee.Address1 != null)
                {
                    employee.Address1.Address1 = model.PostalAddress.Address1;
                    employee.Address1.Address2 = model.PostalAddress.Address2;

                    if (model.PostalAddress.CountryId > 0)
                        employee.Address1.CountryId = model.PostalAddress.CountryId;

                    if (model.PostalAddress.StateId > 0)
                        employee.Address1.StateId = model.PostalAddress.StateId;

                    if (model.PostalAddress.DistrictId > 0)
                        employee.Address1.DistrictId = model.PostalAddress.DistrictId;

                    employee.Address1.City = model.PostalAddress.City;
                    employee.Address1.PinCode = model.PostalAddress.Pincode;
                }

                _employeeService.UploadEmployee(employee);

                AddNotification(NotifyType.Success, "Employee's details updated successfully!", true);

                return RedirectToAction("Index", new { id = employee.Organization.Id });
            }

            model.Organization = employee.Organization;
            PrepareEmployeeModel(model);
           
            return View(model);
        }

        private void PrepareEmployeeModel(Models.Employee.EmployeeViewModel model)
        {
            
            model.GenderList.Add(new SelectListItem { Text = "Select Gender", Value = "0" });
            model.GenderList.Add(new SelectListItem { Text = "Female", Value = "Female", Selected = model.Gender == "Female" });
            model.GenderList.Add(new SelectListItem { Text = "Male", Value = "Male", Selected = model.Gender == "Male" });

            model.DayBirthList.Add(new SelectListItem { Text = "Day", Value = "0" });
            for (int i = 1; i < 32; i++)
            {
                model.DayBirthList.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString(), Selected = model.DayBirth == i });
            }

            var months = Enum.GetValues(typeof(NA.Services.Common.Month)).Cast<NA.Services.Common.Month>().ToList();
            model.MonthBirthList.Add(new SelectListItem { Text = "Month", Value = "0" });
            foreach (var item in months)
            {
                model.MonthBirthList.Add(new SelectListItem { Text = item.ToString(), Value = ((int)item).ToString(), Selected = model.MonthBirth == ((int)item) });
            }
            model.YearBirthList.Add(new SelectListItem { Text = "Year", Value = "0" });
            for (int i = DateTime.Now.Year - 12; i > 1980; i--)
            {
                model.YearBirthList.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString(), Selected = model.YearBirth == i });
            }

            var maritalstatuslist = _employeeService.GetMaritalStatusList();
            model.MaritalStatusList.Add(new SelectListItem { Text = "Select Marital Status", Value = "0" });
            foreach (var item in maritalstatuslist)
            {
                model.MaritalStatusList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.MaritalId == item.Id });
            }

            var emptypelist = _employeeService.GetEmployeeTypeList();
            model.EmployeeTypeList.Add(new SelectListItem { Text = "Select Employee Type", Value = "0" });
            foreach (var item in emptypelist)
            {
                model.EmployeeTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.EmployeeTypeId == item.Id });
            }

            var designationlist = _employeeService.GetDesignationList();
            model.DesignationList.Add(new SelectListItem { Text = "Select Designation", Value = "0" });
            foreach (var item in designationlist)
            {
                model.DesignationList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.DesignationId == item.Id });
            }

            var departmentlist = _employeeService.GetDepartmentList();
            model.DepartmentList.Add(new SelectListItem { Text = "Select Department", Value = "0" });
            foreach (var item in departmentlist)
            {
                model.DepartmentList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.DepartmentId == item.Id });
            }

            var countrylist = _directoryService.GetCountryList();
            model.ParmanentAddress.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            foreach (var item in countrylist)
            {
                model.ParmanentAddress.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.ParmanentAddress.StateId == item.Id });
            }
            model.ParmanentAddress.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.ParmanentAddress.CountryId > 0)
            {
                var statelist = _directoryService.GetStateList(model.ParmanentAddress.CountryId);
                foreach (var item in statelist)
                {
                    model.ParmanentAddress.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.ParmanentAddress.StateId == item.Id });
                }
            }
            model.ParmanentAddress.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.ParmanentAddress.StateId > 0)
            {
                var districtlist = _directoryService.GetDistrictList(model.ParmanentAddress.StateId);
                foreach (var item in districtlist)
                {
                    model.ParmanentAddress.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.ParmanentAddress.DistrictId == item.Id });
                }
            }
            model.PostalAddress.CountryList.Add(new SelectListItem { Text = "Select Country", Value = "0" });
            foreach (var item in countrylist)
            {
                model.PostalAddress.CountryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.PostalAddress.CountryId == item.Id });
            }


            model.PostalAddress.StateList.Add(new SelectListItem { Text = "Select State", Value = "0" });
            if (model.PostalAddress.CountryId > 0)
            {
                var statelist = _directoryService.GetStateList(model.PostalAddress.CountryId);
                foreach (var item in statelist)
                {
                    model.PostalAddress.StateList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.PostalAddress.StateId == item.Id });
                }
            }

            model.PostalAddress.DistrictList.Add(new SelectListItem { Text = "Select District", Value = "0" });
            if (model.PostalAddress.StateId > 0)
            {
                var districtlist = _directoryService.GetDistrictList(model.PostalAddress.StateId);
                foreach (var item in districtlist)
                {
                    model.PostalAddress.DistrictList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.PostalAddress.DistrictId == item.Id });
                }
            }
        }
	}
}