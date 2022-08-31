using NA.Services.Account;
using NA.Services.Blog;
using NewApp.Libraries;
using NewApp.Models.Blogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class BlogsController : BaseController
    {
        private readonly IBlogService _blogService;
        private readonly ICustomerService _customerService;
        public BlogsController()
        {
            this._blogService = new BlogService();
            this._customerService = new CustomerService();
        }
        //
        // GET: /Blogs/
        public ActionResult Index(int id=0)
        {
            var model =new List<NA.Data.Models.Blog_Post>();
            if (TempData["SearchText"] != null)
            {
                string searchtext=TempData["SearchText"].ToString();
                model = _blogService.GetAllPublishedBlogPosts();

                model = model.Where(k => k.Title_Clean.Contains(searchtext) || k.Article.Contains(searchtext)).ToList();
            }
            else
            {
                if (id > 0)
                {
                    model = _blogService.GetCategoryById(id).Blog_Post.OrderBy(k => k.PublishedOnUtc).ToList();
                }
                else
                {
                    model = _blogService.GetAllPublishedBlogPosts();
                }
            }
            
            return View(model);
        }

        public ActionResult BlogPost(int id)
        {
            var bpost = _blogService.GetBlogPost(id);
            if(bpost==null)
            {
                return RedirectToAction("Index");
            }

            int vCount = bpost.ViewCount == null ? 0 : (int)bpost.ViewCount;
            vCount = vCount + 1;

            bpost.ViewCount = vCount;

            _blogService.UpdateBlogPost(bpost);

            string mData=string.Join(",",bpost.Blog_Tag.Select(k=>k.Tag).ToArray());

            if (mData.Length > 0)
            {
                TempData["MetaData"] = mData;
            }

            return View(bpost);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult BlogAuthors()
        {
            var mode = _blogService.GetBlogAuthors();
            return View(mode);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult BPosts(int id)
        {
            ViewBag.IsAdminAccess = false;
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            var author = _blogService.GetBlogAuthor(id);
            if (author == null)
            {
                author = _blogService.GetBlogAuthorByUserId(user.Id);
                if (author == null)
                {
                    AddNotification(NotifyType.Error, "Invalid Request!", true);
                    return RedirectToAction("Index");
                }


            }

            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                ViewBag.IsAdminAccess = true;
            }



            var model = _blogService.GetBlogPosts(author.Id);
            ViewBag.AuthorId = id;

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewPost(int id)
        {
            ViewBag.IsAdminAccess = false;
            var author = _blogService.GetBlogAuthor(id);
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            if (author==null)
            {
                author = _blogService.GetBlogAuthorByUserId(user.Id);
                if (author == null)
                {
                    AddNotification(NotifyType.Error, "Invalid Request!", true);
                    return RedirectToAction("Index");
                }
               
            }

            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                ViewBag.IsAdminAccess = true;
            }
            
            
            var model = new BlogPostViewModel();
            model.Blog_AuthorId = id;
            model.BlogCategoryList.Add(new SelectListItem { Text = "Select Category", Value = "0" });
            var categories = _blogService.GetAllCategories(true);
            foreach (var item in categories)
            {
                model.BlogCategoryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() });
            }

            return View(model);
        }


        [HttpPost]
        public ActionResult NewPost(int id,BlogPostViewModel model)
        {
            ViewBag.IsAdminAccess = false;
            var author = _blogService.GetBlogAuthor(id);
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            if (author == null)
            {
                author = _blogService.GetBlogAuthorByUserId(user.Id);
                if (author == null)
                {
                    AddNotification(NotifyType.Error, "Invalid Request!", true);
                    return RedirectToAction("Index");
                }
            }

            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                ViewBag.IsAdminAccess = true;
            }

            if (author == null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }

            if (model.BlogCategoryId <= 0)
            {

                ModelState.AddModelError("", "Please select category of the blog post!!");

            }

            if(ModelState.IsValid)
            {
                
                    try
                    {

                        var blog = new NA.Data.Models.Blog_Post
                        {
                            Title=model.Title,
                            Article=model.Article,
                            Title_Clean=model.Title_Clean,
                            CommentEnabled=true,
                            CreatedOnUtc=DateTime.UtcNow,
                            IsPublished=false,                            
                            Authorid=author.Id

                        };

                        if (model.file != null && model.file.ContentLength > 0)
                        {
                            var fileName = Path.GetFileName(model.file.FileName);
                            string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                            fileName = prefix + fileName;
                            var path = Path.Combine(Server.MapPath("~/Content/Images/Blogs/"), fileName);

                            blog.BannerImagePath = fileName;
                            model.file.SaveAs(path);
                        }

                        blog.Blog_Category.Add(_blogService.GetCategoryById(model.BlogCategoryId));

                        _blogService.InsertBlogPost(blog);

                        AddNotification(NotifyType.Success, "Blog Post created successfully!", true);

                        return RedirectToAction("BPosts", new { id = id });
                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                        AddNotification(NotifyType.Error, "There is exception please try it again!",true);
                    }
                
            }

            model.Blog_AuthorId = id;
            model.BlogCategoryList.Add(new SelectListItem { Text = "Select Category", Value = "0" });
            var categories = _blogService.GetAllCategories(true);
            foreach (var item in categories)
            {
                model.BlogCategoryList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=item.Id==model.BlogCategoryId });
            }

            return View(model);
        }

        [HttpGet]
        public ActionResult TagsPost(int id)
        {
            var bpost = _blogService.GetBlogPost(id);
            if (bpost == null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }
            var model = new PostTagViewModel();

            model.Tags = string.Join(",", bpost.Blog_Tag.Select(k => k.Tag).ToArray());
            model.BlogPostId = bpost.Id;

            return PartialView("_TagsPost", model);
        }

        [HttpPost]
        public ActionResult TagsPost(PostTagViewModel model)
        {
            if (ModelState.IsValid)
            {
                var bpost = _blogService.GetBlogPost(model.BlogPostId);

                for (int i = bpost.Blog_Tag.Count - 1; i >= 0;i-- )
                {
                    _blogService.DeletePostTags(bpost.Blog_Tag.First());
                }

                string[] strTags=model.Tags.Split(',');

                foreach (var item in strTags)
                {
                    _blogService.InsertPostTags(new NA.Data.Models.Blog_Tag { Tag = item ,PostId=bpost.Id});
                }

                _blogService.UpdateBlogPost(bpost);

                return Json(new { success = true });
            }
           

            return PartialView("_TagsPost", model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult PublishedPost(int id)
        {
            var bpost=_blogService.GetBlogPost(id);
            if (bpost == null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }

            bpost.IsPublished = true;
            bpost.PublishedOnUtc = DateTime.UtcNow;
            _blogService.UpdateBlogPost(bpost);

            return RedirectToAction("BPosts", new { id = bpost.Authorid });
        }

        [ChildActionOnly]
        public ActionResult PostComments(int id)
        {
            var bpost = _blogService.GetBlogPost(id);
            if (bpost == null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }
            var model = new PostCommentViewModel();
            model.CommentList = bpost.Blog_Comment.Where(k => k.Enabled == true).OrderBy(k => k.CommentedOnUtc).ToList();
            model.Blog_PostId = bpost.Id;

            Random rnd = new Random();
            model.Code = rnd.Next(1000, 9999).ToString();

            return View(model);
        }

        [HttpPost]
        public ActionResult SubmitPostComments(PostCommentViewModel model)
        {

            var bpost = _blogService.GetBlogPost(model.Blog_PostId);

            if(model.ValidationCode!=model.Code)
            {
                ModelState.AddModelError("ValidationCode", "Validation Code Not matching. Please enter the correct validation code.");
            }
            
            if(ModelState.IsValid)
            {

                var cuser = _blogService.GetBlogUserByEmailId(model.Email);

                if (cuser == null)
                {
                    cuser = new NA.Data.Models.Blog_User
                    {
                        Name = model.Name,
                        Email = model.Email
                    };
                }
                var comment = new NA.Data.Models.Blog_Comment
                {
                    Comment=model.Comment,
                    CommentedOnUtc=DateTime.UtcNow,
                    Enabled=true,
                    Blog_User=cuser
                    
                };

                bpost.Blog_Comment.Add(comment);

                _blogService.UpdateBlogPost(bpost);

                
            }

            else
            {
                AddNotification(NotifyType.Error, "Validation code not matching!!", true);
            }

            return RedirectToAction("BlogPost", new { id = model.Blog_PostId });
        }

        [ChildActionOnly]
        public ActionResult BlogSearch()
        {
            var model = new SearchViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult SearchPost()
        {
            if(ModelState.IsValid)
            {
                TempData["SearchText"] = Request.Form["SearchText"]; 
                return RedirectToAction("Index");
            }
            return View();
        }

        [ChildActionOnly]
        public ActionResult BlogCategories()
        {
            var model = _blogService.GetAllCategories(true);
            return View(model);
        }

        [ChildActionOnly]
        public ActionResult BlogWidget()
        {
            return View();
        }
	}
}