//using ComplianceBL;
using System;
//using System.Web.Mvc;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;

namespace CmOutReachPortal.MVC
{
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    //public class MyAuthorizeAttribute : AuthorizeAttribute
    //{
    //    protected override void HandleUnauthorizedRequest(AuthorizationHandlerContext filterContext)
    //    {
    //        if (filterContext.HttpContext.Request.IsAjaxRequest())
    //        {
    //            filterContext.Result = new JsonResult
    //            {
    //                Data = new
    //                {
    //                    // put whatever data you want which will be sent
    //                    // to the client
    //                    message = "sorry, but you were logged out"
    //                },
    //                JsonRequestBehavior = JsonRequestBehavior.AllowGet
    //            };
    //        }
    //        else
    //        {
    //            base.HandleUnauthorizedRequest(filterContext);
    //        }
    //    }
    //}
    //public class SessionExpireFilterAttribute : System.Web.Mvc.ActionFilterAttribute
    //{
    //    public override void OnActionExecuting(ActionExecutingContext filterContext)
    //    {

    //        if (System.Web.HttpContext.Current.Session["UserID"] != null && Convert.ToString(System.Web.HttpContext.Current.Session["UserID"]) != "")
    //        {

    //            string[] _Profile;

    //            AuthenticateUser Au = new AuthenticateUser();
    //            Authenticate _Authenticate = new Authenticate();

    //            Au.WindowsUser = Convert.ToString(System.Web.HttpContext.Current.Session["UserName"]);

    //            _Profile = _Authenticate.AuthenticateUser(Au).Split('~');
    //            if (_Profile.Length == 1)
    //            {

    //                if (filterContext.HttpContext.Request.IsAjaxRequest())
    //                {
    //                    filterContext.HttpContext.Response.StatusCode = 408;

    //                }
    //                else
    //                    filterContext.Result = new RedirectResult("~/Error/Index");
    //            }
    //            else
    //            {
    //                base.OnActionExecuting(filterContext);
    //            }
    //        }
    //        else
    //        {
    //            if (filterContext.HttpContext.Request.IsAjaxRequest())
    //            {
    //                filterContext.HttpContext.Response.StatusCode = 408;

    //            }
    //            else
    //                filterContext.Result = new RedirectResult("~/Error/Index");
    //        }

    //    }



    //}
}