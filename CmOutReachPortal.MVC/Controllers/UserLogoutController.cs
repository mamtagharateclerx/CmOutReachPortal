using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CmOutReachPortal.MVC.Controllers
{
    [SessionTimeout]
    public class UserLogoutController : Controller
    {
        public IActionResult LogoutUser()
        {
            //Common.AddUpdateUserLog(Convert.ToInt32(Session["UserId"]), 1, Convert.ToString(Session["UserSessionId"]));
            HttpContext.Session.Clear();
            //   HttpContext.Session.Abandon();
            //HttpContext.Session.RemoveAll();

            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;

            //    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            //}

            //if (Request.Cookies["AuthToken"] != null)
            //{
            //    Response.Cookies["AuthToken"].Value = string.Empty;

            //    Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
            //}
            return RedirectToAction("Index", "Login");
        }
    }
}
