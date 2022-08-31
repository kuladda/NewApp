using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Libraries
{
    public class NAPagination<T>
    {
        private IQueryable<T> _itemList;
        private int? _page;
        private int? _pageSize;

        public NAPagination(IQueryable<T> itemList,int? page=null,int? pageSize=null)
        {
            this._itemList = itemList;
            this._page = page;
            this._pageSize = pageSize;
        }


        /// <summary>
        /// The paginated result
        /// </summary>
        public IQueryable<T> Items
        {
            get
            {
                if (_itemList == null) return null;
                return _itemList.Skip((Page - 1) * PageSize).Take(PageSize);
            }
        }


        /// <summary>
        ///  The current page.
        /// </summary>
        public int Page
        {
            get
            {
                if (!_page.HasValue)
                {
                    return 1;
                }
                else
                {
                    return _page.Value;
                }
            }
        }

        public int CurrentPage
        {
            get
            {
                if (!_page.HasValue)
                {
                    return 1;
                }
                else
                {
                    return _page.Value;
                }
            }
        }


        /// <summary>
        /// The size of the page.
        /// </summary>
        public int PageSize
        {
            get
            {
                if (!_pageSize.HasValue)
                {
                    return _itemList == null ? 0 : _itemList.Count();
                }
                else
                {
                    return _pageSize.Value;
                }
            }
        }


        /// <summary>
        /// The total number of items in the original list of items.
        /// </summary>
        public int TotalItemCount
        {
            get
            {
                return _itemList == null ? 0 : _itemList.Count();
            }
        }


        public int TotalPages
        {
            get
            {
                return (int) Math.Ceiling((double)((double)TotalItemCount /(double) PageSize));
            }
        }


        public int StartIndex
        {
            get
            {
                return (CurrentPage - 1) * PageSize;
            }
        }


        public int EndIndex
        {
            get
            {
                return Math.Min(StartIndex + PageSize - 1, TotalItemCount - 1);
            }
        }


        public int StartPage
        {
            get
            {
                if (TotalPages <= 10)
                {
                    // less than 10 total pages so show all
                    return 1;
                }
                else
                {
                    // more than 10 total pages so calculate start and end pages
                    if (CurrentPage <= 6)
                    {
                        return 1;
                    }
                    else if (CurrentPage + 4 >= TotalPages)
                    {
                        return TotalPages - 9;
                    }
                    else
                    {
                        return CurrentPage - 5;
                    }
                }
            }
        }

       public int EndPage
       {
           get
           {
               if (TotalPages <= 10)
               {
                   // less than 10 total pages so show all
                   return TotalPages;
               }
               else
               {
                   // more than 10 total pages so calculate start and end pages
                   if (CurrentPage <= 6)
                   {
                      return 10;
                   }
                   else if (CurrentPage + 4 >= TotalPages)
                   {
                       return TotalPages;
                   }
                   else
                   {
                       return CurrentPage + 4;
                   }
               }
           }
       }


       public int[] Pages
       {
           get
           {
               return Enumerable.Range(StartPage, EndPage).ToArray();
           }
       }

       

    }
}