using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Blog
{
    public partial interface IBlogService
    {
        List<Blog_Author> GetBlogAuthors();
        Blog_Author GetBlogAuthor(int AuthorId);
        Blog_Author GetBlogAuthorByUserId(int UserId);
        List<Blog_Post> GetBlogPosts(int AuthorId);
        List<Blog_Post> GetAllPublishedBlogPosts();
        Blog_Post GetBlogPost(int PostId);
        List<Blog_Category> GetAllCategories(bool IsEnabled);
        Blog_Category GetCategoryById(int Id);

        Blog_User GetBlogUserByEmailId(string Email);

        void InsertBlogAuthor(Blog_Author Author);
        void UpdateBlogAuthor(Blog_Author Author);
        void DeleteBlogAuthor(Blog_Author Author);

        void InsertBlogPost(Blog_Post blog_post);
        void UpdateBlogPost(Blog_Post blog_post);
        void DeleteBlogPost(Blog_Post blog_post);

        void InsertBlogCategory(Blog_Category blog_category);
        void UpdateBlogPostCategory(Blog_Category blog_category);
        void DeleteBlogPostCategory(Blog_Category blog_category);


        void InsertPostTags(Blog_Tag blog_tag);
        void DeletePostTags(Blog_Tag blog_tag);
    }
}
