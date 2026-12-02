using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Application.ViewModels;
using ComplianceBL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
//using System.Web.Security;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
//using System.Web.SessionState;
using System.Text.RegularExpressions;
using System.Globalization;

namespace CmOutReachPortal.MVC.Controllers
{

    public class LoginController : Controller
    {
        private ILoginServices _LoginService;
        private IEmailService _EmailService;
        private readonly ILogger<LoginController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private MyConfiguration MyConfiguration { get; set; }
        private IConfiguration _Configuration { get; }
        private readonly IDistributedCache _distributedCache;

        public LoginController(IOptions<MyConfiguration> settings, ILoginServices loginService, IEmailService emailService, ILogger<LoginController> logger, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IDistributedCache distributedCache)
        {
            _LoginService = loginService;
            _EmailService = emailService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            MyConfiguration = settings.Value;
            _Configuration = configuration;
            _distributedCache = distributedCache;
        }

        private class PendingLoginSession
        {
            public string UserName { get; set; }
            public int UserId { get; set; }
            public string DefaultPassword { get; set; }
            public string ClientLogo { get; set; }
            public string UserFullName { get; set; }
            public string SessionStart { get; set; }
            public string EmailID { get; set; }
            public string DbName { get; set; }
        }

        private string GenerateLoginToken()
        {
            byte[] bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }
        //// --- ---

        private bool GenerateAndSendOTP(string email)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            var encryptedOtp = EncryptOtp(otp);
            if (encryptedOtp == null)
                return false;

            HttpContext.Session.SetString("OTP", encryptedOtp);
            int expiryMinutes = int.TryParse(_Configuration["OTPExpiryMinutes"], out var min) ? min : 5;
            HttpContext.Session.SetString("OTP_Expiry", DateTime.UtcNow.AddMinutes(expiryMinutes).ToString("o"));
            HttpContext.Session.SetString("OTP_Email", email);

            // Track last sent time for resend cooldown
            HttpContext.Session.SetString("OTP_LastSentUnix", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());

            string subject = "Your OTP Code";
            string body = $"Your OTP is: {otp}. It will expire in {expiryMinutes} minutes.";

            return _EmailService.SendMail("", _Configuration["myConfiguration:EmailFromRecipient"], email, "", subject, body, null, false);
        }

        private bool ValidateOTP(string inputOtp)
        {
            var encryptedOtp = HttpContext.Session.GetString("OTP");
            var expiryStr = HttpContext.Session.GetString("OTP_Expiry");
            if (string.IsNullOrWhiteSpace(encryptedOtp) || string.IsNullOrWhiteSpace(expiryStr)) return false;
            if (!DateTime.TryParse(expiryStr, null, DateTimeStyles.RoundtripKind, out var expiry)) return false;
            if (DateTime.UtcNow > expiry)
            {
                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("OTP_Expiry");
                //HttpContext.Session.Remove("OTP_Email");
                return false;
            }

            var encryptedInput = EncryptOtp(inputOtp ?? string.Empty);
            var isValid = string.Equals(encryptedOtp, encryptedInput, StringComparison.Ordinal);
            //var isValid = otp == inputOtp;

            if (isValid)
            {
                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("OTP_Expiry");
            }

            return isValid;

            // return otp == inputOtp;
        }

        // TEMP UTILITY — remove after DB values are confirmed
        [HttpGet]
        public JsonResult EncryptValue(string value)
        {
            const string masterKey = "eClerx-Aware#123";
            byte[] clearBytes = Encoding.Unicode.GetBytes(value);
            using var aes = Aes.Create();
            var pdb = new Rfc2898DeriveBytes(masterKey,
                new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            aes.Key = pdb.GetBytes(32);
            aes.IV  = pdb.GetBytes(16);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                cs.Write(clearBytes, 0, clearBytes.Length);
            return new JsonResult(new { encrypted = Convert.ToBase64String(ms.ToArray()) });
        }

        // TEMP UTILITY — verify round-trip; remove after DB values are confirmed
        [HttpGet]
        public JsonResult DecryptValue(string value)
        {
            try
            {
                const string masterKey = "eClerx-Aware#123";
                value = value.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(value);
                using var aes = Aes.Create();
                var pdb = new Rfc2898DeriveBytes(masterKey,
                    new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                aes.Key = pdb.GetBytes(32);
                aes.IV  = pdb.GetBytes(16);
                using var ms = new MemoryStream();
                using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                return new JsonResult(new { decrypted = Encoding.Unicode.GetString(ms.ToArray()), success = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, error = ex.Message });
            }
        }

        public ActionResult Index()
        {
            string LoginImage = _Configuration["BannerImgPath"].ToString();
            HttpContext.Session.SetString("LoginImage", LoginImage);
            ViewData["LoginImage"] = HttpContext.Session.GetString("LoginImage");

            string LoginImageProps = _Configuration["BannerImgProps"].ToString();
            HttpContext.Session.SetString("LoginImageProps", LoginImageProps);
            ViewData["LoginImageProps"] = HttpContext.Session.GetString("LoginImageProps");


            string encryptKey = _LoginService.CreateUnique16DigitString();
            ViewData["encryptKey"] = encryptKey;
            ViewData["UserName"] = null;
            HttpContext.Session.SetString("encryptKey", encryptKey);
            ViewBag.isCaptchaRequired = Convert.ToString(_Configuration["isCaptchaRequired"]).ToLower();
            return View("~/Views/Login/Index.cshtml");


        }

        public ActionResult SessionLogout()
        {
            HttpContext.Session.Clear();
            return View("~/Views/Login/SessionLogout.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ValidatetUser(AuthenticateUser Au) //, FormCollection form)
        {
            string str = string.Empty;
            //string password = string.Empty;
            if (string.IsNullOrEmpty(Convert.ToString(HttpContext.Session.GetString("encryptKey"))))
                return Json(Url.Action("Index", "Login"));

            //str = "1";
            string isCaptchaRequired = Convert.ToString(_Configuration["isCaptchaRequired"]).ToLower();
            if (isCaptchaRequired == "no")
            {
                ModelState.Remove("Au.CaptchaInputText");
            }
            if (ModelState.IsValid)
            {
                string serverCaptcha = HttpContext.Session.GetString("CAPTCHA");

                string clientCaptcha = Au.CaptchaInputText;

                if (isCaptchaRequired == "yes" && !clientCaptcha.Equals(serverCaptcha))
                {
                    str = "3";
                    return new JsonResult(str);
                }
                //else
                //{
                if (Au != null)
                    {

                        string[] _Profile;

                        string[] emailid = Au.UserName.ToString().Split('@');
                        string _UserName = emailid[0].ToString();
                        string _Password = string.Empty;
                        string key = Convert.ToString(HttpContext.Session.GetString("encryptKey"));

                        if (_UserName.Length > 1)
                        {
                            HttpContext.Session.SetString("UserName", _UserName);
                        }

                        string password = string.Empty;
                        password = DecryptStringAES(Au.hdnPassword);

                        password = Crypto.EncryptString(password);

                        string ErrorMessage = "";
                        int UnsuccessulAttempt = 0;
                        string Ipaddress = HttpContext.Connection.LocalIpAddress.ToString();
                        string SessionID = HttpContext.Session.Id;
                        _Profile = _LoginService.FormsAuthentication(Au.UserName, password, Ipaddress, SessionID).Split('~');

                    if (_Profile.Length > 1)
                        {
                            string appURL = _Configuration["myConfiguration:appURL"].ToString();
                            string imagePath = appURL + _Configuration["LogoImagPath"].ToString();


                            if (!string.IsNullOrEmpty(_Profile[0]))
                            {

                            // OTP should run only after username/password is valid
                            string isOTPRequired = Convert.ToString(_Configuration["isOTPRequired"]).ToLower();
                            if (isOTPRequired == "yes")
                            {
                                if (string.IsNullOrEmpty(Au.OTPInputText))
                                {
                                    bool sent = GenerateAndSendOTP(Au.UserName);
                                    if (sent)
                                        return new JsonResult("OTPRequired");
                                    else
                                        return new JsonResult("OTPError");
                                }
                                else
                                {
                                    if (!ValidateOTP(Au.OTPInputText))
                                        return new JsonResult("InvalidOTP");
                                }
                            }

                            // Store authenticated user information temporarily on the server.
                            // Do not store authenticated information in the current pre-login session.
                            var pendingLogin = new PendingLoginSession
                            {
                                UserName = _UserName,
                                UserId = Convert.ToInt32(_Profile[0]),
                                DefaultPassword = _Profile[1],
                                ClientLogo = imagePath + _Profile[2],
                                UserFullName = _Profile[3],
                                SessionStart = "FOR URL TAMPERING",
                                EmailID = Au.UserName,
                                DbName = "0"
                            };

                            // Generate a one-time secure login token.
                            string loginToken = GenerateLoginToken();

                            string cacheKey = "PendingLogin:" + loginToken;

                            _distributedCache.SetString(
                                cacheKey,
                                JsonConvert.SerializeObject(pendingLogin),
                                new DistributedCacheEntryOptions
                                {
                                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
                                });

                            // Remove the pre-authentication session data.
                            HttpContext.Session.Clear();

                            // Delete the old session cookie.
                            HttpContext.Response.Cookies.Delete(
                                ".AspNetCore.Session",
                                new CookieOptions
                                {
                                    Path = "/",
                                    HttpOnly = true,
                                    Secure = true,
                                    SameSite = SameSiteMode.Strict
                                });

                            // Return URL which will be called in a new request.
                            str = Url.Action("CompleteLogin","Login",new { token = loginToken });

                            //}

                            //UNAUTHORIZED USER
                            //GET CURRENT MACHINE IP
                            string MachineName = _httpContextAccessor.HttpContext.Request.Host.Value.ToString();
                                string WindowsFullName = "INDIAECLERX\\" + Au.UserName;
                                _LoginService.AccessViolationLog(_UserName, WindowsFullName, MachineName);

                                //REDIRECT TO UNAUTHORIZED ACCESS PAGE
                                // Response.Redirect(Common.AccessViolationPage.ToString());
                                //#CH 1 End
                            }
                            else
                            {
                                if (Convert.ToInt32(_Profile[1].ToString()) >= 5)
                                {
                                    // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>callErrorMSG('Account Locked. Please contact the admin. ');</script>");
                                    str = "2";
                                }
                                else if (Convert.ToInt32(_Profile[1].ToString()) > 0)
                                {
                                    // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>callErrorMSG('Account Locked. Please contact the admin. ');</script>");
                                    str = "1~" + _Profile[1].ToString();
                                }
                            }
                        }
                        else
                        {

                            //lblMessage.Text ="<B>Please Enter Proper UserName&Password<B>";
                            if (ErrorMessage.Length > 1)
                            {
                                str = "1~" + _Profile[1].ToString();
                                //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>callErrorMSG('" + ErrorMessage + " ');</script>");
                            }
                            else if (UnsuccessulAttempt > 0 && UnsuccessulAttempt < 6)
                            {
                                str = "1~" + _Profile[1].ToString();
                                //ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>callErrorMSG('Unsuccessul Attempt. Attempts remaining " + (5 - UnsuccessulAttempts).ToString() + " ');</script>");
                            }
                            else if (UnsuccessulAttempt > 5)
                            {
                                // ClientScript.RegisterStartupScript(GetType(), "Message", "<SCRIPT LANGUAGE='javascript'>callErrorMSG('Account Locked. Please contact the admin. ');</script>");
                                str = "2";
                            }
                            else
                            {
                                str = "1~" + _Profile[1].ToString();
                            }
                        }

                        //if (HttpContext.Session.GetString("DefaultPassword") == "1")
                        //{
                        //    str = "7";
                        //}
                    }
                //}
            }
            var errors = ModelState.Where(y => y.Value.Errors.Count > 0)
                                            .ToList();
            for (int item = 0; errors.Count > item; item++)
            {
                str = str + errors[item].Key + (item == errors.Count - 1 ? "" : "|");
            }
            //return Json(str, JsonRequestBehavior.AllowGet);
            return new JsonResult(str);
        }

        [HttpGet]
        public IActionResult CompleteLogin(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction("Index", "Login");
            }

            string cacheKey = "PendingLogin:" + token;

            // Get the temporary login information
            string json = _distributedCache.GetString(cacheKey);

            // Remove the token immediately so it can be used only once
            _distributedCache.Remove(cacheKey);

            if (string.IsNullOrEmpty(json))
            {
                return RedirectToAction("Index", "Login");
            }

            var pendingLogin = JsonConvert.DeserializeObject<PendingLoginSession>(json);
            if (pendingLogin == null || pendingLogin.UserId <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            // Store authenticated information in the NEW session
            HttpContext.Session.SetString(
                "UserName",
                pendingLogin.UserName);

            HttpContext.Session.SetString(
                "dbname",
                pendingLogin.DbName);

            HttpContext.Session.SetInt32(
                "UserId",
                pendingLogin.UserId);

            HttpContext.Session.SetString(
                "DefaultPassword",
                pendingLogin.DefaultPassword);

            HttpContext.Session.SetString(
                "ClientLogo",
                pendingLogin.ClientLogo);

            HttpContext.Session.SetString(
                "UserFullName",
                pendingLogin.UserFullName);

            HttpContext.Session.SetString(
                "SessionStart",
                pendingLogin.SessionStart);

            HttpContext.Session.SetString(
                "EmailID",
                pendingLogin.EmailID);

            // Preserve the existing change-password behavior
            if (pendingLogin.DefaultPassword == "1")
            {
                return Redirect(_Configuration["ChangePasswordRedirectURL"]);
            }
            return RedirectToAction("Index", "Introduction");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public string ForgotPassword(string UserName)
        {
            try
            {
                string EmailFromRecipient = _Configuration["myConfiguration:EmailFromRecipient"].ToString();

                string strLoginName = string.Empty;
                string strEmail = string.Empty;
                string strPassword = string.Empty;
                string strPlainPassword = string.Empty;
                string strOutput = string.Empty;

                Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                Match match = regex.Match(UserName);

                if (!match.Success)
                {
                    strOutput = "Please enter valid Email ID";
                }
                else
                {
                    strEmail = UserName;
                    string errmsg = "User does not exist or user account has been locked. "
                        + "Please contact  Compliance Manager team by writing an email to " + @"""Duediligence_Support@eclerx.com""";
                    strOutput = _LoginService.ValidateLoginID("", strEmail);

                    if (strOutput != errmsg)
                    {
                        string[] arr = null;

                        arr = strOutput.Split('~');

                        string vcrfullname = arr[1].Trim();

                        strEmail = arr[0].Trim(); //strOutput;

                        //strPlainPassword = Password.Generate(10, 1);

                        //Regex regexPwd = new Regex(@"^(?=\S*[a-z])(?=\S*[A-Z])(?=\S*\d)(?=\S*[^\w\s])\S{8,}$");
                        //Match matchPwd = regexPwd.Match(strPlainPassword);

                        //while (!matchPwd.Success)
                        //{
                        //    strPlainPassword = Password.Generate(10, 1);
                        //}

                        strPlainPassword = Password.GenerateRandomPassword();

                        strPassword = Crypto.EncryptString(strPlainPassword);

                        //byte[] bytes = System.Text.ASCIIEncoding.ASCII.GetBytes(strPlainPassword);
                        //strPassword = Convert.ToBase64String(bytes);

                        _LoginService.SetDefaultPassword(strEmail, strPassword); // strPlainPassword);
                        MyConfiguration _MyConfiguration = new MyConfiguration();

                        string appURL = _Configuration["myConfiguration:appURL"].ToString();
                        string BannerImgPath = Convert.ToString(_Configuration["BannerImgPath"]);
                        string FooterImhPath = Convert.ToString(_Configuration["FooterImhPath"]);

                        /*
                        string strBody = "<html><head><meta charset='utf-8'><title>M&G</title>"
                        + "<style>body{ padding: 0; margin: 0;box-sizing: border-box;font-family: Arial, sans-serif;line-height: 20px;color: #404040;font-size: 13px;}</style> "
                        + "</head><body style='text-align: center; background: #fbfbfb;'>"
                        + "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='30'>&nbsp;</td></tr>"
                        + "<tr><td align='center'><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin: auto; border-left: 1px solid #ededed; border-right: 1px solid #ededed;' >"
                        + "<tbody><tr bgcolor='#045661'><td colspan='3' style='height: 13px; line-height: 10px;'>&nbsp;</td></tr>"
                        + "<tr style='background: #fff;'><td width='5%' style='border: none; padding: 20px 0;'>&nbsp;</td>"
                        + "<td width='90%' style='border: none; padding: 20px 0;'><a href='' target='_blank'><img src='"
                        + BannerImgPath + "' width='auto' height='60' alt='M&G Logo'/></a></td>"
                        + "<td width='5%' style='padding: 20px 0;'>&nbsp;</td></tr>"
                        + "<tr style='background: #fff;'><td>&nbsp;</td>"
                        + "<td style='text-align: left;'><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>Hi <strong>"
                        + vcrfullname + "</strong>,</p><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>"
                        + "Your one time password to access Client Portal is: " + strPlainPassword + "</p>"
                        + "<p style='font-size: 13px; color: #2F3338; line-height: 20px;'>"
                        + "Please <a href='" + appURL + "' target='_blank'> click here </a> to change your password and login</p></td>"
                        + "<td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td><td>"
                        + "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr valign='bottom'>"
                        + "<td valign='middle'><p style='font-size: 13px; color: #2F3338; line-height: 20px;'></p>"
                        + "<p>&nbsp;</p><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>This is an auto generated email from<br>"
                        + "<strong> Client Compliance Manager</strong></p></td><td align='center' valign='bottom'><img src='"
                        + FooterImhPath
                        + "' alt='footer' width='250' height='auto'></td>"
                        + "</tr></table></td><td>&nbsp;</td></tr><tr bgcolor='#045661'><td colspan='3' style='height: 13px; line-height: 10px;'>&nbsp;</td>"
                        + "</tr></tbody></table></td></tr><tr><td height='30'>&nbsp;</td></tr></table></body></html>";
                        */

                        StringBuilder emailBody = new StringBuilder();
                        string EmailBodyPara1 = string.Empty;
                        string EmailBodyPara2 = string.Empty;
                        string EmailBodyPara3 = string.Empty;

                        EmailBodyPara1 = "We have received a request from you to reset your password.";
                        EmailBodyPara2 = "Please log in to <a href=" + appURL + " style='color:#65B4E5;'> " + appURL + "</a> using the one time password shown below and your " +
                            "existing username. You will then be required to change your password.";
                        EmailBodyPara3 = "If you continue to have issues accessing the portal or have any queries, please contact us at " +
                            "<a href='mailto: Duediligence_Support@eclerx.com' style='color:#65B4E5;'>Duediligence_Support@eclerx.com.</a>";

                        emailBody.AppendLine(" <!doctype html>");
                        emailBody.AppendLine("<html> ");
                        emailBody.AppendLine("<head> ");
                        emailBody.AppendLine("<style type='text/css'>");
                        emailBody.AppendLine("body {    ");
                        emailBody.AppendLine("    padding: 0;");
                        emailBody.AppendLine("    margin: 0;");
                        emailBody.AppendLine("    box-sizing: border-box;");
                        emailBody.AppendLine("    font-family: Calibri;");
                        emailBody.AppendLine("    line-height: 20px;");
                        emailBody.AppendLine("    color: #5B656E;");
                        emailBody.AppendLine("	text-decoration: none;");
                        emailBody.AppendLine("	outline: none;");
                        emailBody.AppendLine("    font-size: 13px;");
                        emailBody.AppendLine("}");
                        emailBody.AppendLine("	 ");
                        emailBody.AppendLine("</style>");
                        emailBody.AppendLine("</head>");
                        emailBody.AppendLine("<body>");
                        emailBody.AppendLine("<table width='100%' border='0' cellspacing='0' cellpadding='0'>");
                        emailBody.AppendLine("  <tr>");
                        emailBody.AppendLine("    <td align='center'><table width='600' border='0' cellspacing='0' cellpadding='0' style='margin:0 auto; border-collapse: collapse; border: 1px solid #dedede;'>");
                        emailBody.AppendLine("        <tbody>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td colspan='5' height='30'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr valign='middle'>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' ><img src='" + BannerImgPath + "' alt='' height='60' width='auto'></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td colspan='5' height='25'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr >");
                        emailBody.AppendLine("            <td width='6%'  style='padding-bottom: 10px;'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' style='padding-bottom: 10px;' ><p>Dear " + vcrfullname + ", </p></td>");
                        emailBody.AppendLine("            <td width='6%'  style='padding-bottom: 10px;'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' ><p style='margin-bottom: 15px;'>" + EmailBodyPara1 + "</p></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' ><p style='margin-bottom: 15px;'>" + EmailBodyPara2 + "</p></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("      <tr>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' ><p style='margin-bottom: 15px;'>Password: " + strPlainPassword + "</p></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("    </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3' ><p style='margin-bottom: 15px;'>" + EmailBodyPara3 + "</p></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("			 <tr>");
                        emailBody.AppendLine("            <td colspan='5' height='18'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("            <td colspan='3'><p style='text-align:left; padding-bottom:5px;'>Kind regards <br><br>");
                        emailBody.AppendLine("                Client Support Team</p></td>");
                        emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("          <tr>");
                        emailBody.AppendLine("            <td colspan='5' height='25'>&nbsp;</td>");
                        emailBody.AppendLine("          </tr>");
                        emailBody.AppendLine("        </tbody>");
                        emailBody.AppendLine("      </table></td>");
                        emailBody.AppendLine("  </tr>");
                        emailBody.AppendLine("</table>");
                        emailBody.AppendLine("</body>");
                        emailBody.AppendLine("</html>");
                        //=======================================================================================================================================//
                        string strBody = emailBody.ToString();

                        string strSubject = "Client Portal – Password Reset";

                        string strEmailRecipient = EmailFromRecipient; // MyConfiguration.EmailFromRecipient;

                        if (_EmailService.SendMail(string.Empty, strEmailRecipient, strEmail, string.Empty, strSubject, strBody,null,true))
                            strOutput = "Password Sent to the Registered Email ID";
                        else
                            strOutput = "Error while sending password to registered Email";
                    }
                }
                return JsonConvert.SerializeObject((strOutput));
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Login", "ForgotPassword");
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //public IActionResult ChangePassword(string OldPwd, string NewPwd)
          public IActionResult ChangePassword(AuthenticateUser au1)
        {
            AuthenticateUser au = new AuthenticateUser();
            // Below fields are required in each controller intial function
            ViewData["UserName"] = HttpContext.Session.GetString("UserName");
            ViewData["UserId"] = HttpContext.Session.GetInt32("UserId");
            ViewData["UserFullName"] = HttpContext.Session.GetString("UserFullName");

            au.Password = au1.Password; // OldPwd;
            au.NewPassword = au1.NewPassword; // NewPwd;
            string[] emailid = HttpContext.Session.GetString("EmailID").Split('@');
            string _UserName = emailid[0].ToString();

            au.UserName = emailid[0].ToString(); // HttpContext.Session.GetString("EmailID");

            //byte[] bytes = Encoding.ASCII.GetBytes(au.Password);
            string oldpassword = Crypto.EncryptString(au.Password); // Convert.ToBase64String(bytes);

            //byte[] bytes2 = Encoding.ASCII.GetBytes(au.NewPassword);
            string Newpassword = Crypto.EncryptString(au.NewPassword);  //Convert.ToBase64String(bytes2);


            //string strOutPut = _LoginService.ChangePassword(au.UserName, au.Password, au.NewPassword);
            string strOutPut = _LoginService.ChangePassword(au.UserName, oldpassword, Newpassword);
            string str = string.Empty;

            str = strOutPut;

            string[] spl = str.Split('~');
            if (spl[0].ToString() == "Success")
            {
                string appURL = _Configuration["myConfiguration:appURL"].ToString();
                str = "Success~" + appURL;
            }

            return new JsonResult(str); ;
        }

        public IActionResult SaveNewPassword(int intDisableHeader)
        {
            // Below fields are required in each controller intial function
            //ViewData["UserName"] = HttpContext.Session.GetString("UserName");
            //ViewData["UserId"] = HttpContext.Session.GetInt32("UserId");
            //ViewData["UserFullName"] = HttpContext.Session.GetString("UserFullName");

            ViewBag.Number = intDisableHeader;
            return View("~/Views/Login/ChangePassword.cshtml");
        }

        public string DecryptStringAES(string cipherText)
        {
            //var keybytes = Encoding.UTF8.GetBytes("8080808080808080");
            //var iv = Encoding.UTF8.GetBytes("8080808080808080");

            var keybytes = Encoding.UTF8.GetBytes(HttpContext.Session.GetString("encryptKey"));
            var iv = Encoding.UTF8.GetBytes(HttpContext.Session.GetString("encryptKey"));

            var encrypted = Convert.FromBase64String(cipherText);
            var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
            return decriptedFromJavascript.ToString().Trim(); //string.Format(decriptedFromJavascript);
        }

        private string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            // Create an AES object
            // with the specified key and IV.
            using (var rijAlg = Aes.Create())
            {
                //Settings
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);
                try
                {
                    // Create the streams used for decryption.
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {

                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream
                                // and place them in a string.
                                plaintext = srDecrypt.ReadToEnd();

                            }

                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }

        private byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
            {
                throw new ArgumentNullException("plainText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            byte[] encrypted;
            // Create an AES object
            // with the specified key and IV.
            using (var rijAlg = Aes.Create())
            {
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.
                var encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption.
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        public IActionResult LogoutUser()
        {

            _LoginService.UpdateUserLog(Convert.ToInt32(HttpContext.Session.GetInt32("UserId")), HttpContext.Session.Id);

            HttpContext.Session.Clear();
            HttpContext.SignOutAsync();
            HttpContext.Session.CommitAsync();
            HttpContext.Response.Cookies.Delete(".AspNetCore.Session");

            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public string GetLoginClientLogo()
        {
            string result = string.Empty;
            try
            {
                string appURL = _Configuration["myConfiguration:appURL"].ToString();
                string imagePath = appURL + _Configuration["LogoImagPath"].ToString();             
                result = _LoginService.GetLoginClientLogo();
                if (!string.IsNullOrEmpty(result))
                {
                    result = imagePath + result;
                }
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Login", "ForgotPassword");
                throw;
            }
            return result;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResendOtp()
        {
            string email = HttpContext.Session.GetString("OTP_Email");
            if (string.IsNullOrWhiteSpace(email))
                return new JsonResult("SessionExpired");

            int cooldownSeconds = int.TryParse(_Configuration["OTPResendCooldownSeconds"], out var c) ? c : 120;

            string lastSentUnixRaw = HttpContext.Session.GetString("OTP_LastSentUnix");
            if (long.TryParse(lastSentUnixRaw, out var lastSentUnix))
            {
                long nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                long elapsed = nowUnix - lastSentUnix;
                if (elapsed < 0) elapsed = 0; // clock-skew safety

                int remaining = cooldownSeconds - (int)elapsed;
                if (remaining > 0)
                    return new JsonResult($"Wait~{remaining}");
            }

            bool sent = GenerateAndSendOTP(email);
            if (!sent)
                return new JsonResult("OTPError");

            return new JsonResult($"OTPSent~{cooldownSeconds}");
        }

        // Reads the 16-char OTP key from configuration; logs and returns null when missing/invalid so callers fail gracefully (no hardcoded key).
        private string GetOtpKey()
        {
            var otpKey = _Configuration["OTPEncryptionKey"];
            if (string.IsNullOrWhiteSpace(otpKey) || otpKey.Length != 16)
            {
                _logger.LogError("OTPEncryptionKey is not configured correctly. A 16-character key must be supplied via application configuration.");
                return null;
            }
            return otpKey;
        }

        private string EncryptOtp(string plainOtp)
        {
            var otpKey = GetOtpKey();
            if (otpKey == null)
                return null;

            var key = Encoding.UTF8.GetBytes(otpKey);
            var iv = Encoding.UTF8.GetBytes(otpKey);

            var encrypted = EncryptStringToBytes(plainOtp, key, iv);
            return Convert.ToBase64String(encrypted);
        }

        private string DecryptOtp(string encryptedOtp)
        {
            var otpKey = GetOtpKey();
            if (otpKey == null)
                return null;

            var key = Encoding.UTF8.GetBytes(otpKey);
            var iv = Encoding.UTF8.GetBytes(otpKey);

            var cipherBytes = Convert.FromBase64String(encryptedOtp);
            return DecryptStringFromBytes(cipherBytes, key, iv);
        }

        #region "Captcha"
        public FileResult GetCaptchaImage()
        {
            CustomCaptcha();
            string text = HttpContext.Session.GetString("CAPTCHA");

            Random random = new Random();
            Image img = new Bitmap(1, 1);
            Bitmap bitmap = new Bitmap
             (300, 65, PixelFormat.Format32bppArgb);
            Graphics g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.None;
            Rectangle rect = new Rectangle(0, 0, 300, 65);
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.SmallConfetti,
                Color.White, Color.White);
            //  g.FillRectangle(hatchBrush, rect);
            SizeF size;
            float fontSize = rect.Height + 1;
            Font font;

            do
            {
                fontSize--;
                font = new Font(FontFamily.GenericSansSerif, fontSize, FontStyle.Bold);
                size = g.MeasureString(text, font);
            } while (size.Width > rect.Width - 10);
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            GraphicsPath path = new GraphicsPath();
            //path.AddString(this.text, font.FontFamily, (int) font.Style, 
            //    font.Size, rect, format);
            path.AddString(text, font.FontFamily, (int)font.Style, 55, rect, format);
            float v = 4F;
            PointF[] points =
          {
                new PointF(random.Next(rect.Width) / v, random.Next(
                   rect.Height) / v),
                new PointF(rect.Width - random.Next(rect.Width) / v,
                  random.Next(rect.Height) / v),
                new PointF(random.Next(rect.Width) / v,
                    rect.Height - random.Next(rect.Height) / v),
                new PointF(rect.Width - random.Next(rect.Width) / v,
                    rect.Height - random.Next(rect.Height) / v)
          };
            Matrix matrix = new Matrix();
            matrix.Translate(0F, 0F);
            path.Warp(points, rect, matrix, WarpMode.Perspective, 0F);
            hatchBrush = new HatchBrush(HatchStyle.Percent05, Color.Black, Color.DarkBlue);
            g.FillPath(hatchBrush, path);
            int m = Math.Max(rect.Width, rect.Height);
            hatchBrush = new HatchBrush(HatchStyle.Percent05, Color.Black, Color.LightGray);
            for (int i = 0; i < (int)(rect.Width * rect.Height / 30F); i++)
            {
                int x = random.Next(rect.Width);
                int y = random.Next(rect.Height);
                int w = random.Next(m / 50);
                int h = random.Next(m / 50);
                g.FillEllipse(hatchBrush, x, y, w, h);
            }
            font.Dispose();
            hatchBrush.Dispose();
            g.Dispose();
            img = bitmap;

            MemoryStream ms = new MemoryStream();
            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            img.Dispose();

            return File(ms.ToArray(), "image/png");

        }

        public ActionResult CustomCaptcha()
        {
            string CAPTCHA = GetRandomText();
            HttpContext.Session.SetString("CAPTCHA", CAPTCHA);
            return View();
        }

        private string GetRandomText()
        {
            StringBuilder randomText = new StringBuilder();
            string alphabets = "012345679ACEFGHKLMNPRSWXZabcdefghijkhlmnopqrstuvwxyz";
            Random r = new Random();
            for (int j = 0; j <= 5; j++)
            {
                randomText.Append(alphabets[r.Next(alphabets.Length)]);
            }
            return randomText.ToString();
        }
        #endregion
    }
}
