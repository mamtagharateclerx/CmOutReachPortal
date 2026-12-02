using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CmOutReachPortal.MVC
{
    public class SessionTimeoutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //bool isAuthorized = CheckUserPermission(context.HttpContext.User, _permission);
            bool isAuthorized = true;
            if (context.HttpContext.Session.GetInt32("UserId") is null)
            {
                isAuthorized = false;
            }

            if (!isAuthorized)
            {
                // context.Result = new UnauthorizedResult();
                //  context.Result = new UnauthorizedObjectResult("Session Expired");
                // context.Result = new RedirectResult("~/Error/Index");

                string requestedWith = context.HttpContext.Request.Headers["X-Requested-With"];
                if (requestedWith == "XMLHttpRequest")
                {
                    context.HttpContext.Response.StatusCode = 408;
                    context.Result = new JsonResult(new
                    {
                        controller = "Login",
                        action = "Index",
                        returnurl = Microsoft.AspNetCore.Http.Extensions.UriHelper.GetEncodedUrl(context.HttpContext.Request)

                    });
                }
                else
                   // context.HttpContext.Response.StatusCode = 408;
                context.Result = new RedirectResult("~/Login/SessionLogout");

              

                base.OnActionExecuting(context);
            }



        }
        //public override void OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //   string s = filterContext.HttpContext.Session.GetString("UserName");
        //        if(s == null)
        //        {
        //        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
        //        {
        //            controller = "Login",
        //            action = "Index",
        //            returnurl = Microsoft.AspNetCore.Http.Extensions.UriHelper.GetEncodedUrl(filterContext.HttpContext.Request)
        //        }));
        //    }

        //    base.OnActionExecuting(filterContext);
        //}
    }
}
