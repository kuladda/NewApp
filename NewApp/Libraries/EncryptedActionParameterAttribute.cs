using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Libraries
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class EncryptedActionParameterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            Dictionary<string, object> decryptedParameters = new Dictionary<string, object>();
            if (HttpContext.Current.Request.QueryString.Get("q") != null)
            {
                string encryptedQueryString = HttpContext.Current.Request.QueryString.Get("q");
                string decrptedString = (new NA.Services.Common.EncryptionService()).DecryptText(encryptedQueryString.ToString());
                string[] paramsArrs = decrptedString.Split('?');

                for (int i = 0; i < paramsArrs.Length; i++)
                {
                    string[] paramArr = paramsArrs[i].Split('=');
                    decryptedParameters.Add(paramArr[0], (paramArr[1]));// pass two string parameters
                }
            }
            for (int i = 0; i < decryptedParameters.Count; i++)
            {
                int id = 0;
                if (int.TryParse(decryptedParameters.Values.ElementAt(i).ToString(), out id))
                {
                    filterContext.ActionParameters[decryptedParameters.Keys.ElementAt(i)] = id;
                }
                else
                {
                    filterContext.ActionParameters[decryptedParameters.Keys.ElementAt(i)] = decryptedParameters.Values.ElementAt(i);
                }
            }
            base.OnActionExecuting(filterContext);

        }

       
    }
}