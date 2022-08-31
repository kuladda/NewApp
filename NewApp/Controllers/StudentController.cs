using NA.Services.Account;
using NA.Services.Common;
using NA.Services.Organization;
using NA.Services.Student;
using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NewApp.Extensions;

namespace NewApp.Controllers
{
    public class StudentController : BaseController
    {
        private readonly IOrganizationService _orgService;
        private readonly IDirectoryService _directoryService;
        private readonly ICustomerService _customerService;
        private readonly IStudentService _studentService;

        public StudentController()
        {
            this._orgService = new NA.Services.Organization.OrganizationService();
            this._directoryService = new NA.Services.Common.DirectoryService();
            this._customerService = new NA.Services.Account.CustomerService();
            this._studentService = new NA.Services.Student.StudentService();
        }
        //
        // GET: /Student/
        [NewAppAuthorize]
        public ActionResult Index(int id)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            if (user.AppRoles.Count(k => k.Name == "Administrator") < 0)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Index", "Home");
            }

            var model = new NewApp.Models.Student.StudentListViewModel();

           

            if (id > 0)
            {
                model.SelectedOrg = id;
                model.StudentList = _studentService.GetAllStudents(model.SelectedOrg);
            }
            else
            {
                model.SelectedOrg = 0;

                model.StudentList = _studentService.GetAllStudents();
            }

            model.OrgList.Add(new SelectListItem { Text = "Select Organization", Value = "0" });

           
            var orglist = _orgService.GetAllOrganization();

            foreach (var item in orglist)
            {
                model.OrgList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.SelectedOrg == item.Id });
            }

           

            return View(model);
        }

        //
        // GET: /Student/
        [NewAppAuthorize]
        [HttpPost]
        public ActionResult Index(int id, NewApp.Models.Student.StudentListViewModel model)
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            if (user.AppRoles.Count(k => k.Name == "Administrator") < 0)
            {
                AddNotification(NotifyType.Error, "Invalid Request!!", true);
                return RedirectToAction("Index", "Home");
            }

            if (model.SelectedOrg > 0)
            {                
                model.StudentList = _studentService.GetAllStudents(model.SelectedOrg);
            }
            else
            {
                model.SelectedOrg = 0;

                model.StudentList = _studentService.GetAllStudents();
            }

            model.OrgList.Add(new SelectListItem { Text = "Select Organization", Value = "0" });

            //var orglist = (from ta in model.StudentList
            //               where ta != null
            //               select new { Id = ta.Organization.Id, Name = ta.Organization.Name }).Distinct().ToList();

            var orglist = _orgService.GetAllOrganization();

            foreach (var item in orglist)
            {
                model.OrgList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.SelectedOrg == item.Id });
            }

           

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult NewStudent(int id)
        {
            var model = new NewApp.Models.Student.StudentViewModel();
            model.Organization = _orgService.GetOrganizationById(id);
            if (model.Organization == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index");
            }
            model.StudentCode = _studentService.GetStudentCode();

            PrepareStudentModel(model);

            model.DateOfJoining = DateTime.UtcNow.ConvertToLocalUserDateTime();
            model.AcademicYear = model.DateOfJoining.Year;

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult NewStudent(int id, NewApp.Models.Student.StudentViewModel model)
        {
            model.Organization = _orgService.GetOrganizationById(id);
            if (model.Organization == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index");
            }          

            if (model.Gender == "0")
            {
                ModelState.AddModelError("", "Please select the gender of student!");
            }

            if (model.DayBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth day of student!");
            }

            if (model.MonthBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth month of student!");
            }
            if (model.YearBirth <= 0)
            {
                ModelState.AddModelError("", "Please select the birth year of student!");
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

            if (model.CategoryId <= 0)
            {
                ModelState.AddModelError("", "Please select the student's category belong to!");
            }

            if (model.ClassId <= 0)
            {
                ModelState.AddModelError("", "Please select the student's class!");
            }

            if (ModelState.IsValid)
            {
               

                var parmanentaddress = new NA.Data.Models.Address
                {
                    Address1 = model.ParmanentAddress.Address1,
                    Address2 = model.ParmanentAddress.Address2,
                    CountryId = model.ParmanentAddress.CountryId,
                    StateId = model.ParmanentAddress.StateId,
                    DistrictId = model.ParmanentAddress.DistrictId,
                    City = model.ParmanentAddress.City,
                    PinCode = model.ParmanentAddress.Pincode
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

                var student = new NA.Data.Models.Student
                {
                    OrgId = id,
                    StudentCode = model.StudentCode,
                    RegistrationNo=model.RegistrationNo,
                    DateOfJoining=model.DateOfJoining,
                    FirstName = model.FirstName,
                    MiddleName = model.MiddleName,
                    LastName = model.LastName,
                    Gender = model.Gender.Trim(),
                    DayBirth = model.DayBirth,
                    MonthBirth = model.MonthBirth,
                    YearBirth = model.YearBirth,  
                    FatherName=model.FatherName,
                    FatherQualification=model.FatherQualification,
                    FatherOccupation=model.FatherOccupation,
                    FatherEmailId=model.FatherEmail,
                    FatherMobileNo=model.FatherMobile,
                    MotherName=model.MotherName,
                    MotherQulification=model.MotherQualification,
                    MotherOccupation=model.MotherOccupation,
                    MotherEmailId=model.MotherEmail,
                    MotherMobileNo=model.MotherMobile,
                    Weight=model.Weight,
                    OtherInformation=model.OtherInformation,
                    IdentificationMarks=model.IdentificationMark,
                    Caste=model.Caste,
                    IsActive = true
                };

                student.DateOfJoining = model.DateOfJoining;

                if (model.HeightId > 0)
                    student.HeightId = model.HeightId;

                if (model.CategoryId > 0)
                    student.CategoryId = model.CategoryId;

                if (model.BloodGroupId > 0)
                    student.BloodGroupId = model.BloodGroupId;

                student.PostalAddressId = postaladdress.Id;
                student.PermanentAddressId = parmanentaddress.Id;

                student.DateOfJoining = model.DateOfJoining;               
                _studentService.InsertStudent(student);

                var ayear = new NA.Data.Models.AcademicYear
                {
                    AcadmicYear = model.AcademicYear,
                    ToAcadmicYear=model.ToAcademicYear,
                    RollNo = model.RollNo,
                    ClassId = model.ClassId,

                    IsCurrentYear = true
                };

                if(model.SectionId>0)
                {
                    ayear.SectionId = model.SectionId;
                }

                student.AcademicYears.Add(ayear);

                _studentService.UploadStudent(student);

                AddNotification(NotifyType.Success, "Student added successfully!", true);

                return RedirectToAction("Index", new { id = model.Organization.Id });
            }

            PrepareStudentModel(model);

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UpdateStudent(int id)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Org");
            }

            var model = new NewApp.Models.Student.StudentViewModel();

             model.Organization = student.Organization;
            model.StudentCode = student.StudentCode;
            model.RegistrationNo=student.RegistrationNo;
            if(student.DateOfJoining!=null)
            {
                model.DateOfJoining=(DateTime)student.DateOfJoining;
            }
            else
            {
                model.DateOfJoining=DateTime.UtcNow.ConvertToLocalUserDateTime();
            }
               model.Gender=student.Gender.Trim();
            model.DayBirth=student.DayBirth==null?0:(int)student.DayBirth;
            model.MonthBirth=student.MonthBirth==null?0:(int)student.MonthBirth;
             model.YearBirth=student.YearBirth==null?0:(int)student.YearBirth;
            model.FatherName=student.FatherName;
            model.FatherOccupation=student.FatherOccupation;
            model.FatherQualification=student.FatherQualification;
            model.FatherMobile=student.FatherMobileNo;
            model.FatherEmail=student.FatherEmailId;

            model.MotherName=student.MotherName;
            model.MotherOccupation=student.MotherOccupation;
            model.MotherQualification=student.MotherQulification;
            model.MotherMobile=student.MotherMobileNo;
            model.MotherEmail=student.MotherEmailId;

              model.HeightId=student.Height==null?0:(int)student.HeightId;
            model.Weight=student.Weight==null?0:(decimal)student.Weight;
          model.OtherInformation=student.OtherInformation;
            model.IdentificationMark=student.IdentificationMarks;
            model.IsActive=student.IsActive==null?false:(bool)student.IsActive;
            
            
            model.FirstName = student.FirstName;
            model.MiddleName = student.MiddleName;
            model.LastName = student.LastName;

          
            model.DayBirth = student.DayBirth == null ? 0 : (int)student.DayBirth;
            model.MonthBirth = student.MonthBirth == null ? 0 : (int)student.MonthBirth;
            model.YearBirth = student.YearBirth == null ? 0 : (int)student.YearBirth;

            if (student.DateOfJoining != null)
                model.DateOfJoining =(DateTime) student.DateOfJoining;

            model.HeightId = student.Height == null ? 0 : (int)student.HeightId;
            model.CategoryId = student.StudentCategory == null ? 0 : (int)student.CategoryId;
            model.BloodGroupId = student.BloodGroup == null ? 0 : (int)student.BloodGroupId;

            if(student.AcademicYears.Count(k=>k.IsCurrentYear==true)>0)
            {
                var aYear = student.AcademicYears.FirstOrDefault(k => k.IsCurrentYear == true);
                model.ClassId = aYear.tbl_Class == null ? 0 : (int)aYear.ClassId;
                model.AcademicYear = aYear.AcadmicYear;
                model.ToAcademicYear = aYear.ToAcadmicYear == null ? 0 : (int)aYear.ToAcadmicYear;
                model.RollNo = aYear.RollNo==null?0:(int)aYear.RollNo;
                model.SectionId = aYear.ClassSection == null ? 0 : (int)aYear.SectionId;

            }

            if (student.Address != null)
            {
                model.ParmanentAddress.Address1 = student.Address.Address1;
                model.ParmanentAddress.Address2 = student.Address.Address2;
                model.ParmanentAddress.CountryId = student.Address.Country == null ? 0 : (int)student.Address.CountryId;
                model.ParmanentAddress.DistrictId = student.Address.District == null ? 0 : (int)student.Address.DistrictId;
                model.ParmanentAddress.StateId = student.Address.State == null ? 0 : (int)student.Address.StateId;
                model.ParmanentAddress.City = student.Address.City;
                model.ParmanentAddress.Pincode = student.Address.PinCode;
            }

            if (student.Address1 != null)
            {
                model.PostalAddress.Address1 = student.Address1.Address1;
                model.PostalAddress.Address2 = student.Address1.Address2;
                model.PostalAddress.CountryId = student.Address1.Country == null ? 0 : (int)student.Address1.CountryId;
                model.PostalAddress.DistrictId = student.Address1.District == null ? 0 : (int)student.Address1.DistrictId;
                model.PostalAddress.StateId = student.Address1.State == null ? 0 : (int)student.Address1.StateId;
                model.PostalAddress.City = student.Address1.City;
                model.PostalAddress.Pincode = student.Address1.PinCode;
            }

            PrepareStudentModel(model);

            model.StudentId = student.Id;

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult UpdateStudent(int id, NewApp.Models.Student.StudentViewModel model)
        {
            var student = _studentService.GetStudentById(id);
            if (student == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Org");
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

            if (model.CategoryId <= 0)
            {
                ModelState.AddModelError("", "Please select the student's category belong to!");
            }

            if (model.ClassId <= 0)
            {
                ModelState.AddModelError("", "Please select the student's class!");
            }


            if (ModelState.IsValid)
            {
                student.RegistrationNo = model.RegistrationNo;
                student.StudentCode = model.StudentCode;
                student.FirstName = model.FirstName;
                student.MiddleName = model.MiddleName;
                student.LastName = model.LastName;

                student.Gender = model.Gender.Trim();
                student.DayBirth = model.DayBirth;
                student.MonthBirth = model.MonthBirth;
                student.YearBirth = model.YearBirth;
                student.Caste = model.Caste;

                if (model.DateOfJoining != null)
                    student.DateOfJoining = model.DateOfJoining;

                if (model.CategoryId > 0)
                    student.CategoryId = model.CategoryId;

                if (model.BloodGroupId > 0)
                    student.BloodGroupId = model.BloodGroupId;

                if (model.HeightId > 0)
                    student.HeightId = model.HeightId;


                student.FatherName = model.FatherName;
                student.FatherQualification = model.FatherQualification;
                student.FatherOccupation = model.FatherOccupation;
                student.FatherEmailId = model.FatherEmail;
                student.FatherMobileNo = model.FatherMobile;

                student.MotherName = model.MotherName;
                student.MotherQulification = model.MotherQualification;
                student.MotherOccupation = model.MotherOccupation;
                student.MotherEmailId = model.MotherEmail;
                student.MotherMobileNo = model.MotherMobile;

                student.Weight = model.Weight;
                student.IdentificationMarks = model.IdentificationMark;
                student.OtherInformation = model.OtherInformation;

                var ayear = student.AcademicYears.FirstOrDefault(k => k.IsCurrentYear == true);
                if(ayear!=null)
                {
                    ayear.AcadmicYear = model.AcademicYear;
                    ayear.ToAcadmicYear = model.ToAcademicYear;
                    ayear.RollNo = model.RollNo;
                    ayear.ClassId = model.ClassId;
                }
                
                if (model.SectionId > 0)
                {
                    ayear.SectionId = model.SectionId;
                }


                if (student.Address != null)
                {
                    student.Address.Address1 = model.ParmanentAddress.Address1;
                    student.Address.Address2 = model.ParmanentAddress.Address2;
                    student.Address.CountryId = model.ParmanentAddress.CountryId;
                    model.ParmanentAddress.DistrictId = student.Address.District == null ? 0 : (int)student.Address.DistrictId;
                    model.ParmanentAddress.StateId = student.Address.State == null ? 0 : (int)student.Address.StateId;
                    model.ParmanentAddress.City = student.Address.City;
                    model.ParmanentAddress.Pincode = student.Address.PinCode;
                }

                if (student.Address1 != null)
                {
                    model.PostalAddress.Address1 = student.Address1.Address1;
                    model.PostalAddress.Address2 = student.Address1.Address2;
                    model.PostalAddress.CountryId = student.Address1.Country == null ? 0 : (int)student.Address1.CountryId;
                    model.PostalAddress.DistrictId = student.Address1.District == null ? 0 : (int)student.Address1.DistrictId;
                    model.PostalAddress.StateId = student.Address1.State == null ? 0 : (int)student.Address1.StateId;
                    model.PostalAddress.City = student.Address1.City;
                    model.PostalAddress.Pincode = student.Address1.PinCode;
                }

                _studentService.UploadStudent(student);

                AddNotification(NotifyType.Success, "Student's details updated successfully!", true);

                return RedirectToAction("StudentInfo", new { id = student.Id });

            }

            model.Organization = student.Organization;
            PrepareStudentModel(model);

            return View(model);
        }

        private void PrepareStudentModel(Models.Student.StudentViewModel model)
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
            for (int i = DateTime.Now.Year - 3; i > 1980; i--)
            {
                model.YearBirthList.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString(), Selected = model.YearBirth == i });
            }


            model.ClassList.Add(new SelectListItem { Text = "Select Class", Value = "0" });
            var classList = _studentService.GetClassList();
            foreach (var item in classList)
            {
                model.ClassList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.ClassId == item.Id });
            }

            model.SectionList.Add(new SelectListItem { Text = "Select Section", Value = "0" });
            var sectionlist = _studentService.GetSectionList();
            foreach (var item in sectionlist)
            {
                model.SectionList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.SectionId == item.Id });
            }

            model.BloodGroupList.Add(new SelectListItem { Text = "Select Blood Group", Value = "0" });
            var bloodgroups = _studentService.GetBloodGroupList();
            foreach (var item in bloodgroups)
            {
                model.BloodGroupList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.BloodGroupId == item.Id });
            }

            model.CategoryList.Add(new SelectListItem { Text = "Select Category", Value = "0" });
            var categories = _studentService.GetStudentCategoryList();
            foreach (var item in categories)
            {
                model.CategoryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(), Selected = model.CategoryId == item.Id });
            }

            model.HeightList.Add(new SelectListItem { Text = "Select Height", Value = "0" });
            var heights = _studentService.GetHeightList();
            foreach (var item in heights)
            {
                model.HeightList.Add(new SelectListItem { Text = item.HeightDescription, Value = item.Id.ToString(), Selected = model.HeightId == item.Id });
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

        [NewAppAuthorizeAttribute]
        public ActionResult StudentInfo(int id)
        {
            var model = new NewApp.Models.Student.StudentInfoViewModel();
            model.Student = _studentService.GetStudentById(id);
            if(model.Student==null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Student");
            }
            return View(model);
        }

        [NewAppAuthorize]
        public ActionResult StudentPhoto(int id)
        {
            var Student = _studentService.GetStudentById(id);
            if (Student == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Student");
            }

            var model = new NewApp.Models.Account.ProfileImageViewModel();
            if(string.IsNullOrEmpty(Student.PhotoPath))
            {
                model.DefaultProfilePhotoPath="~/Content/Images/nophoto.jpg";
            }
            else{
                model.DefaultProfilePhotoPath = "~/Content/Images/ProfileImages/" + Student.PhotoPath;
            }

            ViewBag.StudentId = id;
            ViewBag.OrgId = Student.OrgId;

            return View(model);
        }

       

        [HttpPost]
        [NewAppAuthorize]
        public ActionResult StudentPhoto(int id, NewApp.Models.Account.ProfileImageViewModel model)
        {
            var Student = _studentService.GetStudentById(id);
            if (Student == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Student");
            }
            
            if (ModelState.IsValid)
            {

                if (model.file != null && model.file.ContentLength > 0)
                {
                    
                  
                    try
                    {
                        var fileName = System.IO.Path.GetFileName(model.file.FileName);
                        string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                        fileName = prefix + fileName;
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/ProfileImages/"), fileName);


                        NA.Data.Models.Picture pics = new NA.Data.Models.Picture
                        {
                            Title = "Profile Image",
                            IsDefault = true,
                            Path = fileName,
                            DisplayOrder = 0
                        };

                        Student.PhotoPath = fileName;
                        _studentService.UploadStudent(Student);

                        model.file.SaveAs(path);

                        AddNotification(NotifyType.Success, "Student Photo uploaded successfully!", true);

                        return RedirectToAction("StudentInfo", new { id = Student.Id });
                    }
                    catch (Exception ex)
                    {
                        TempData["Message"] = ex.Message;
                    }
                }


            }

            if (string.IsNullOrEmpty(Student.PhotoPath))
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/nophoto.jpg";
            }
            else
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/ProfileImages/" + Student.PhotoPath;
            }

            ViewBag.StudentId = id;
            ViewBag.OrgId = Student.OrgId;

            return View(model);
        }
	}
}