using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CmOutReachPortal.MVC
{
    public class AuthorizeActionFilter : ActionFilterAttribute //IAuthorizationFilter
    {
        private readonly string _permission;

        public AuthorizeActionFilter(string permission)
        {
            _permission = permission;
           
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //bool isAuthorized = CheckUserPermission(context.HttpContext.User, _permission);
            bool isAuthorized = true;
              if (context.HttpContext.Session.GetInt32("UserId") is null)
            {
                isAuthorized = false;
            }

            if (!isAuthorized)
            {
                context.Result = new UnauthorizedResult();
            }



        }

        //private bool CheckUserPermission(ClaimsPrincipal user, string permission)
        //{
        //    // Logic for checking the user permission goes here. 

        //    // Let's assume this user has only read permission.
        //    return permission == "Read";
        //}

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

                    //context.Result = new RedirectResult("~/Login/Index");
                    //return;
                }
                else
                {
                    context.Result = new RedirectResult("~/Login/Index");
                }
              
            }

            base.OnActionExecuting(context);

        }
    }
}
