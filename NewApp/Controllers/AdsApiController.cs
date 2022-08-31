using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NewApp.Controllers
{
    public class AdsApiController : ApiController
    {
        private readonly NA.Data.Models.AdsDBEntities _dbContext;
        public AdsApiController()
        {
            this._dbContext = new NA.Data.Models.AdsDBEntities();
        }


        #region Ads

        [Route("api/getAdsList")]
        public NewApp.Libraries.NAPagination<NewApp.Models.Settings.AdsViewModel> Get()
        {
            var adslist = _dbContext.AdsRecords.ToList();

            var model = new List<NewApp.Models.Settings.AdsViewModel>();

            foreach (var item in adslist)
            {
                model.Add(new Models.Settings.AdsViewModel
                {
                    Id=item.Id,
                    Publisher = item.Publisher,
                    Height=item.Height==null?0:(int)item.Height,
                    Width=item.Width==null?0:(int)item.Width,
                    IsHorizontal=item.IsHorizantal==null?false:(bool)item.IsHorizantal,
                    IsSquare=item.IsSquare==null?false:(bool)item.IsSquare,
                    IsActive=item.IsActive==null?false:(bool)item.IsActive,
                    IsCodeAvailable=item.IsCodeAvailable==null?false:(bool)item.IsCodeAvailable,
                    Link=item.Link,
                    HtmlCode=item.HTMLCode,
                    Subject = item.MailSubject,
                    IsMailable = item.IsMailable == null ? false : (bool)item.IsMailable,
                    DisplayOrder=item.DisplayOrder==null?0:(int)item.DisplayOrder

                });
            }



            return new NewApp.Libraries.NAPagination<NewApp.Models.Settings.AdsViewModel>(model.AsQueryable(),1,10);

        }


        [Route("api/SetPageForAds/{id?}")]
        [HttpGet]
        public NewApp.Libraries.NAPagination<NewApp.Models.Settings.AdsViewModel> getAdsList(int id)
        {
            var adslist = _dbContext.AdsRecords.ToList();

            var model = new List<NewApp.Models.Settings.AdsViewModel>();

            foreach (var item in adslist)
            {
                model.Add(new Models.Settings.AdsViewModel
                {
                    Id = item.Id,
                    Publisher=item.Publisher,
                    Height = item.Height == null ? 0 : (int)item.Height,
                    Width = item.Width == null ? 0 : (int)item.Width,
                    IsHorizontal = item.IsHorizantal == null ? false : (bool)item.IsHorizantal,
                    IsSquare = item.IsSquare == null ? false : (bool)item.IsSquare,
                    IsActive = item.IsActive == null ? false : (bool)item.IsActive,
                    IsCodeAvailable = item.IsCodeAvailable == null ? false : (bool)item.IsCodeAvailable,
                    Link = item.Link,
                    HtmlCode = item.HTMLCode,
                    Subject = item.MailSubject,
                    IsMailable = item.IsMailable == null ? false : (bool)item.IsMailable,
                    DisplayOrder = item.DisplayOrder == null ? 0 : (int)item.DisplayOrder

                });
            }



            return new NewApp.Libraries.NAPagination<NewApp.Models.Settings.AdsViewModel>(model.AsQueryable(), id, 10);

        }

        [Route("api/GetAdsById/{id?}")]
        [HttpGet]
        public NewApp.Models.Settings.AdsViewModel GetAdsById(int id)
        {
           
            var item = _dbContext.AdsRecords.FirstOrDefault(k => k.Id == id);

            if(item!=null)
            {
               return new Models.Settings.AdsViewModel
                {
                    Id = item.Id,
                    Publisher = item.Publisher,
                    Height = item.Height == null ? 0 : (int)item.Height,
                    Width = item.Width == null ? 0 : (int)item.Width,
                    IsHorizontal = item.IsHorizantal == null ? false : (bool)item.IsHorizantal,                    
                    IsActive = item.IsActive == null ? false : (bool)item.IsActive,
                    IsCodeAvailable = item.IsCodeAvailable == null ? false : (bool)item.IsCodeAvailable,
                    Link = item.Link,
                    HtmlCode = item.HTMLCode,
                    DisplayOrder = item.DisplayOrder == null ? 0 : (int)item.DisplayOrder,
                    IsSquare = item.IsSquare == null ? false : (bool)item.IsSquare,
                    Subject=item.MailSubject,
                    IsMailable = item.IsMailable == null ? false : (bool)item.IsMailable                   

                };
            }



            return new NewApp.Models.Settings.AdsViewModel();

        }

        [Route("api/InsertAds")]
        [HttpPost]
        public bool InsertAds(Models.Settings.AdsViewModel ads)
        {
            if (ads == null)
                return false;

            var adsins = new NA.Data.Models.AdsRecord
            {
                Publisher = ads.Publisher,
                Height = ads.Height,
                Width = ads.Width,
                IsActive = ads.IsActive,
                Link = ads.Link,
                IsHorizantal = ads.IsHorizontal,
                IsCodeAvailable = ads.IsCodeAvailable,
                IsSquare = ads.IsSquare,
                DisplayOrder = ads.DisplayOrder,
                MailSubject=ads.Subject,
                IsMailable=ads.IsMailable,
                HTMLCode = ads.HtmlCode
            };

            _dbContext.AdsRecords.Add(adsins);
            _dbContext.SaveChanges();

            return true;
        }

        [Route("api/UpdateAds")]
        [HttpPost]
        public bool UpdateAds(Models.Settings.AdsViewModel ads)
        {
            if (ads == null)
                return false;

            var temp = _dbContext.AdsRecords.FirstOrDefault(k => k.Id == ads.Id);

            if (temp == null)
                return false;

            temp.Publisher = ads.Publisher;
            temp.Height = ads.Height;
            temp.Width = ads.Width;
            temp.IsActive = ads.IsActive;
            temp.Link = ads.Link;
            temp.IsHorizantal = ads.IsHorizontal;
            temp.IsCodeAvailable = ads.IsCodeAvailable;
            temp.IsSquare = ads.IsSquare;
            temp.DisplayOrder = ads.DisplayOrder;
            temp.HTMLCode = ads.HtmlCode;
            temp.MailSubject = ads.Subject;
            temp.IsMailable = ads.IsMailable;

            _dbContext.SaveChanges();

            return true;
        }

        [Route("api/DeleteAds/{id?}")]
        [HttpPost]
        public bool DeleteAds(int id)
        {
            if (id<=0)
                return false;

            var temp = _dbContext.AdsRecords.FirstOrDefault(k => k.Id == id);

            if (temp == null)
                return false;

            _dbContext.AdsRecords.Remove(temp);

            _dbContext.SaveChanges();

            return true;
        }

        
        [Route("api/SendMail/{id?}")]
        [HttpPost]
        public string SendMail(int id)
        {
            if (id<=0)
                return "Invalid request!";

            var temp = _dbContext.AdsRecords.FirstOrDefault(k => k.Id == id);

            if (temp == null)
                return "Invalid request!";

            var accountmail = _dbContext.EmailAccounts.FirstOrDefault();
            var mails = _dbContext.Emails.Where(k=>k.AdsMailLogs.Count(j=>j.EmailId==k.Id && j.AdsRecordId==id)<=0).Take(500);

            var mailsender = new NA.Services.Message.EmailSender();
            foreach (var item in mails)
            {
                var emaillog = new NA.Data.Models.AdsMailLog { EmailId = item.Id, AdsRecordId = id, SendDateUtc = DateTime.UtcNow };
                try
                {
                    mailsender.SendEmail(accountmail, temp.MailSubject, temp.HTMLCode, "info@kuladda.com",temp.Publisher+ " info@Kuladda", item.EmailId, item.EmailId, null, null, null, null, null, null, 0);

                    emaillog.IsSuccessfulSet = true;
                }
                catch(Exception ex)
                {
                    emaillog.IsSuccessfulSet = false;
                   
                }

                _dbContext.AdsMailLogs.Add(emaillog);

              
            }

            _dbContext.SaveChanges();
            

            return "Mail send successfully!";
        }

        #endregion

        #region EmailAccount

        [Route("api/getEmailAccountList")]
        public NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailAccountViewModel> getEmailAccountList()
        {
            var emlist = _dbContext.EmailAccounts.ToList();

            var model = new List<NewApp.Models.Settings.EmailAccountViewModel>();

            foreach (var item in emlist)
            {
                model.Add(new Models.Settings.EmailAccountViewModel
                {
                    Id = item.Id,
                    DisplayName = item.DisplayName,
                    Email = item.Email,
                    Host = item.Host,
                    Port = item.Port,
                    UserName = item.Username,
                    Password = item.Password,
                    AddedById = item.AddedBy == null ? 0 : (int)item.AddedBy,
                    IsEnableSsl = item.EnableSsl,
                    IsUseDefaultCredentials = item.UseDefaultCredentials,
                    IsDefault = item.IsDefault == null ? false : (bool)item.IsDefault,
                    SentMailCount=item.AdsMailLogs.Count

                });
            }



            return new NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailAccountViewModel>(model.AsQueryable(), 1, 10);

        }

        [Route("api/GetEmailAccountById/{id?}")]
        [HttpGet]
        public NewApp.Models.Settings.EmailAccountViewModel GetEmailAccountById(int id)
        {

            var item = _dbContext.EmailAccounts.FirstOrDefault(k => k.Id == id);

            if (item != null)
            {
                return new Models.Settings.EmailAccountViewModel
                {
                    Id = item.Id,
                    DisplayName = item.DisplayName,
                    Email = item.Email,
                    Host = item.Host,
                    Port = item.Port,
                    UserName = item.Username,
                    Password = item.Password,
                    AddedById = item.AddedBy == null ? 0 : (int)item.AddedBy,
                    IsEnableSsl = item.EnableSsl,
                    IsUseDefaultCredentials = item.UseDefaultCredentials,
                    IsDefault = item.IsDefault == null ? false : (bool)item.IsDefault,
                    SentMailCount=item.AdsMailLogs.Count

                };
            }



            return new NewApp.Models.Settings.EmailAccountViewModel();

        }

        [Route("api/InsertEmailAccount")]
        [HttpPost]
        public bool InsertEmailAccount(Models.Settings.EmailAccountViewModel emailaccount)
        {
            if (emailaccount == null)
                return false;

            var adsins = new NA.Data.Models.EmailAccount
            {
                DisplayName = emailaccount.DisplayName,
                Email = emailaccount.Email,
                Host = emailaccount.Host,
                Port = emailaccount.Port,
                Username = emailaccount.UserName,
                Password = emailaccount.Password,
                EnableSsl = emailaccount.IsEnableSsl,
                UseDefaultCredentials = emailaccount.IsUseDefaultCredentials,
                IsDefault = emailaccount.IsDefault
            };

            _dbContext.EmailAccounts.Add(adsins);
            _dbContext.SaveChanges();

            return true;
        }

        [Route("api/UpdateEmailAccount")]
        [HttpPost]
        public bool UpdateEmailAccount(Models.Settings.EmailAccountViewModel emailaccount)
        {
            if (emailaccount == null)
                return false;

            var temp = _dbContext.EmailAccounts.FirstOrDefault(k => k.Id == emailaccount.Id);

            if (temp == null)
                return false;

            temp.DisplayName = emailaccount.DisplayName;
            temp. Email = emailaccount.Email;
             temp.   Host = emailaccount.Host;
              temp.  Port = emailaccount.Port;
             temp.   Username = emailaccount.UserName;
             temp.   Password = emailaccount.Password;
              temp.  EnableSsl = emailaccount.IsEnableSsl;
              temp.  UseDefaultCredentials = emailaccount.IsUseDefaultCredentials;
              temp.IsDefault = emailaccount.IsDefault;

            _dbContext.SaveChanges();

            return true;
        }

        [Route("api/getEmailLogs")]
        public NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailLogViewModel> getEmailLogs()
        {
            var emlist = _dbContext.AdsMailLogs.ToList();

            var model = new List<NewApp.Models.Settings.EmailLogViewModel>();

            foreach (var item in emlist)
            {
                model.Add(new Models.Settings.EmailLogViewModel
                {
                    Id = item.Id,
                    EmailAccount =item.EmailAccount==null?"": item.EmailAccount.DisplayName,
                    Email = item.Email.EmailId,
                    SendDate = item.SendDateUtc,
                    Ads = item.AdsRecord.Publisher

                });
            }



            return new NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailLogViewModel>(model.AsQueryable(), 1, 10);

        }

        [Route("api/SetPageForEmailLog/{id?}")]
        [HttpGet]
        public NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailLogViewModel> SetPageForEmailLog(int id)
        {
            var adsEmaillist = _dbContext.AdsMailLogs.ToList();

            var model = new List<NewApp.Models.Settings.EmailLogViewModel>();

            foreach (var item in adsEmaillist)
            {
                model.Add(new Models.Settings.EmailLogViewModel
                {
                    Id = item.Id,
                    EmailAccount = item.EmailAccount == null ? "" : item.EmailAccount.DisplayName,
                    Email = item.Email.EmailId,
                    SendDate = item.SendDateUtc,
                    Ads = item.AdsRecord.Publisher

                });
            }



            return new NewApp.Libraries.NAPagination<NewApp.Models.Settings.EmailLogViewModel>(model.AsQueryable(), id, 10);

        }

        [Route("api/DeleteEmailAccount/{id?}")]
        [HttpPost]
        public bool DeleteEmailAccount(int id)
        {
            if (id <= 0)
                return false;

            var temp = _dbContext.EmailAccounts.FirstOrDefault(k => k.Id == id);

            if (temp == null)
                return false;

            _dbContext.EmailAccounts.Remove(temp);

            _dbContext.SaveChanges();

            return true;
        }
        #endregion


       
    }
}
