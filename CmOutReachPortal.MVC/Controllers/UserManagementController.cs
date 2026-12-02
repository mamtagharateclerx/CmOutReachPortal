using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;

namespace CmOutReachPortal.MVC.Controllers
{
    [SessionTimeout]
    public class UserManagementController : Controller
    {
        private IUserManagementService _usermanagementService;
        private IConfiguration _Configuration { get; }

        public UserManagementController(IUserManagementService usermanagementService, IConfiguration configuration)
        {
            _usermanagementService = usermanagementService;
            _Configuration = configuration;
        }

        public IActionResult UserManagement()
        {
            if (HttpContext.Session.GetInt32("UserId") is null)
            {
                return RedirectToAction("Index", "Login");
            }
            else
            {
                // Below fields are required in each controller intial function
                ViewData["UserName"] = HttpContext.Session.GetString("UserName");
                ViewData["UserId"] = HttpContext.Session.GetInt32("UserId");
                ViewData["ClientLogo"] = HttpContext.Session.GetString("ClientLogo");
                ViewData["UserFullName"] = HttpContext.Session.GetString("UserFullName");

                string LoginImage = _Configuration["BannerImgPath"].ToString();
                HttpContext.Session.SetString("LoginImage", LoginImage);
                ViewData["LoginImage"] = HttpContext.Session.GetString("LoginImage");

                string LandingPageImagecss = _Configuration["LandingPageImagecss"].ToString();
                HttpContext.Session.SetString("LandingPageImagecss", LandingPageImagecss);
                ViewData["LandingPageImagecss"] = HttpContext.Session.GetString("LandingPageImagecss");

                return View("~/Views/UserManagement/UserManagement.cshtml");
            }
        }
        [HttpGet]
        public JsonResult GetUserDetails()
        {
            int userid = (int)HttpContext.Session.GetInt32("UserId");
            var list = _usermanagementService.GetUserData(userid);
            return new JsonResult(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public string AddUpdateUserDetails(string InputString)
        {
            string result = string.Empty;
            AddUpdateUser addUpdateUser = new AddUpdateUser();
            if (!string.IsNullOrEmpty(InputString))
            {
                addUpdateUser = JsonConvert.DeserializeObject<AddUpdateUser>(InputString);
                if (addUpdateUser.UserId == HttpContext.Session.GetInt32("UserId"))
                {
                    string CurrentRoles = HttpContext.Session.GetString("UserRoles");

                    if (!addUpdateUser.Roles.Contains('3') && addUpdateUser.Roles.Contains('1'))
                    {
                        HttpContext.Session.SetInt32("CurrentRole", 1);
                    }
                    else if (!addUpdateUser.Roles.Contains('3') && addUpdateUser.Roles.Contains('2'))
                    {
                        HttpContext.Session.SetInt32("CurrentRole", 2);
                    }

                    HttpContext.Session.SetString("UserRoles", addUpdateUser.Roles);
                }


                int userid = (int)HttpContext.Session.GetInt32("UserId");
                addUpdateUser.AddedByUserId = userid;
                result = _usermanagementService.AddUpdateUserDetails(addUpdateUser);
            }
            return result;
        }
    }
}
