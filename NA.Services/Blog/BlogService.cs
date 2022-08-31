using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Blog
{
    public partial class BlogService:IBlogService
    {
        private readonly BlogDBEntities DbBlogContext;
        public BlogService()
        {
            this.DbBlogContext = new BlogDBEntities();
        }
        public List<Data.Models.Blog_Author> GetBlogAuthors()
        {
            return DbBlogContext.Blog_Author.OrderByDescending(k=>k.AddedOn).ToList();
        }

        public Data.Models.Blog_Author GetBlogAuthor(int AuthorId)
        {
            return DbBlogContext.Blog_Author.FirstOrDefault(k => k.Id == AuthorId);
        }
        public Data.Models.Blog_Author GetBlogAuthorByUserId(int UserId)
        {
            return DbBlogContext.Blog_Author.FirstOrDefault(k => k.UserId == UserId);
        }

        public List<Data.Models.Blog_Post> GetBlogPosts(int AuthorId)
        {
            return DbBlogContext.Blog_Post.Where(k => k.Authorid == AuthorId).OrderByDescending(k => k.CreatedOnUtc).ToList();
        }

        public List<Blog_Post> GetAllPublishedBlogPosts()
        {
            return DbBlogContext.Blog_Post.Where(k => k.IsPublished==true).OrderBy(k => k.PublishedOnUtc).ToList();
        }

        public Data.Models.Blog_Post GetBlogPost(int PostId)
        {
            return DbBlogContext.Blog_Post.FirstOrDefault(k => k.Id == PostId);
        }

        public List<Data.Models.Blog_Category> GetAllCategories(bool IsEnabled)
        {
            return DbBlogContext.Blog_Category.Where(k => k.Enable == IsEnabled).OrderBy(k => k.Name).ToList();
        }

        public Blog_Category GetCategoryById(int Id)
        {
            return DbBlogContext.Blog_Category.FirstOrDefault(k => k.Id == Id);
        }

        public Blog_User GetBlogUserByEmailId(string Email)
        {
            return DbBlogContext.Blog_User.FirstOrDefault(k =>k.Email == Email);
        }

        public void InsertBlogAuthor(Data.Models.Blog_Author Author)
        {
            if(Author!=null)
            {
                DbBlogContext.Blog_Author.Add(Author);
                DbBlogContext.SaveChanges();
            }
        }

        public void UpdateBlogAuthor(Data.Models.Blog_Author Author)
        {
            if (Author != null)
            {                
                DbBlogContext.SaveChanges();
            }
        }

        public void DeleteBlogAuthor(Data.Models.Blog_Author Author)
        {
            if (Author != null)
            {
                DbBlogContext.Blog_Author.Remove(Author);
                DbBlogContext.SaveChanges();
            }
        }

        public void InsertBlogPost(Data.Models.Blog_Post blog_post)
        {
            if (blog_post != null)
            {
                DbBlogContext.Blog_Post.Add(blog_post);
                DbBlogContext.SaveChanges();
            }
        }

        public void UpdateBlogPost(Data.Models.Blog_Post blog_post)
        {
            if (blog_post != null)
            {
                
                DbBlogContext.SaveChanges();
            }
        }

        public void DeleteBlogPost(Data.Models.Blog_Post blog_post)
        {
            if (blog_post != null)
            {
                DbBlogContext.Blog_Post.Remove(blog_post);
                DbBlogContext.SaveChanges();
            }
        }

        public void InsertBlogCategory(Data.Models.Blog_Category blog_category)
        {
            if (blog_category != null)
            {
                DbBlogContext.Blog_Category.Add(blog_category);
                DbBlogContext.SaveChanges();
            }
        }

        public void UpdateBlogPostCategory(Data.Models.Blog_Category blog_category)
        {
            if (blog_category != null)
            {
                
                DbBlogContext.SaveChanges();
            }
        }

        public void DeleteBlogPostCategory(Data.Models.Blog_Category blog_category)
        {
            if (blog_category != null)
            {
                DbBlogContext.Blog_Category.Remove(blog_category);
                DbBlogContext.SaveChanges();
            }
        }

        public void InsertPostTags(Blog_Tag blog_tag)
        {
            if (blog_tag != null)
            {
                DbBlogContext.Blog_Tag.Add(blog_tag);
                DbBlogContext.SaveChanges();
            }
        }

        public void DeletePostTags(Blog_Tag blog_tag)
        {
            if (blog_tag != null)
            {
                DbBlogContext.Blog_Tag.Remove(blog_tag);
                DbBlogContext.SaveChanges();
            }
        }
    }
}
