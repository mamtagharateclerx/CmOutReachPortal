using CmOutReachPortal.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace CmOutReachPortal.MVC.Controllers
{
    [SessionTimeout]
    public class IntroductionController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPendingRequirementService _pendingRequirementService;

        private MyConfiguration MyConfiguration { get; set; }
        private IConfiguration _Configuration { get; }

        public IntroductionController(IOptions<MyConfiguration> settings, IHttpContextAccessor httpContextAccessor, IPendingRequirementService pendingRequirementService, IConfiguration configuration)
        {
            MyConfiguration = settings.Value;
            _httpContextAccessor = httpContextAccessor;
            _pendingRequirementService = pendingRequirementService;
            _Configuration = configuration;
        }

        public IActionResult Index()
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


                string OurReference = _Configuration["OurReference"].ToString();
                HttpContext.Session.SetString("OurReference", OurReference);
                ViewData["OurReference"] = HttpContext.Session.GetString("OurReference");

                

                return View("~/Views/Home/Introduction.cshtml");
            }
        }

        public IActionResult FAQIndex()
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

                return View("~/Views/Home/FAQ.cshtml");
            }
        }
       
        [HttpGet]
        public JsonResult GetPendingRequirementData()
        {
            int userid = (int)HttpContext.Session.GetInt32("UserId");
            var list = _pendingRequirementService.GetPendingRequirementData(userid);
            return new JsonResult(list);
        }
        
        [HttpGet]
        public JsonResult LoadEntityProcessHistoryData(string vcrUniqueID)
        {
            int userid = (int)HttpContext.Session.GetInt32("UserId");
            var result = _pendingRequirementService.GetEntityProcessHistoryData(userid, vcrUniqueID);

            return new JsonResult(result);
        }
    }
}
