using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Application.Services;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.MVC.Models;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Spreadsheet;
using DocuSign.eSign.Model;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using static Microsoft.AspNetCore.Razor.Language.TagHelperMetadata;


namespace CmOutReachPortal.MVC.Controllers
{
    [SessionTimeout]
    public class PendingRequirementsController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPendingRequirementService _pendingRequirementService;
        private IEmailService _EmailService;
        private MyConfiguration MyConfiguration { get; set; }
        private IConfiguration _Configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IDocuSignService _docuSignService;

        public PendingRequirementsController(IOptions<MyConfiguration> settings, IHttpContextAccessor httpContextAccessor, IPendingRequirementService pendingRequirementService, IConfiguration configuration, IEmailService emailService, IWebHostEnvironment environment, IDocuSignService docuSignService)
        {
            MyConfiguration = settings.Value;
            _httpContextAccessor = httpContextAccessor;
            _pendingRequirementService = pendingRequirementService;
            _Configuration = configuration;
            _EmailService = emailService;
            _environment = environment;
            _docuSignService = docuSignService;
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

                // Pass DocuSign applicability flag from configuration to the view
                ViewData["IsDocuSignApplicable"] = _Configuration["myConfiguration:IsDocuSignApplicable"] ?? "yes";

                return View("~/Views/PendingRequirements/PendingRequirements.cshtml");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult LoadPendingRequirementData(int intCaseID, string EntityID)
        {
            int userid = (int)HttpContext.Session.GetInt32("UserId");
            int entityid = Convert.ToInt32(EntityID);
            HttpContext.Session.SetString("entityid", EntityID);
           
            // System.OverflowException: Value was either too large or too small for an Int32.
            var result = _pendingRequirementService.PendingRequirementDataList(userid, intCaseID, entityid);
            return new JsonResult(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveSubmitPendingRequirement(IList<IFormFile> files)
        {
            var result = ""; int IsDummyRefrence = 0;
            string gcinumber = Request.Form["intCaseID"].ToString();
            string details = Request.Form["details"].ToString();
            string action = Request.Form["action"].ToString();
            //  string signedby = Request.Form["signedby"].ToString();
            //string signeddate = Request.Form["signeddate"].ToString();
            string entityid = Request.Form["EntityID"].ToString();
            if(Request.Form["IsDummyRefrence"].ToString()!=null && Request.Form["IsDummyRefrence"].ToString() != "undefined" && Request.Form["IsDummyRefrence"].ToString() != "" && Request.Form["IsDummyRefrence"].ToString() != "-1")
            {
                 IsDummyRefrence = Convert.ToInt32(Request.Form["IsDummyRefrence"].ToString());
            }
           
            // desearlize for external comments
            List<detail> data = new List<detail>();
            List<Record> Records = new List<Record>();
            SaveCaptureData[] obj = new SaveCaptureData[0];
            data = System.Text.Json.JsonSerializer.Deserialize(details, typeof(List<detail>)) as List<detail>;
            //data = JsonConvert.DeserializeObject<List<detail>>(details);
            for (int i = 0; i < data.Count; i++)
            {
                List<Record> r = new List<Record>();
                r = data[i].Records;
                Record r1 = new Record();
                r1.requirementid = r[0].requirementid;
                r1.externalcomments = r[0].externalcomments;
                if (r[0].externalcomments.Length > 500)
                {
                    result = "Maximum 500 characters are allowed for comments per requirement!";
                    return new JsonResult(result);
                }
                else
                {
                    Records.Add(r1);
                }
            }

            string requirementid = Request.Form["RequirementID"].ToString();
            string[] id = new string[] { };
            if (requirementid != "")
                id = requirementid.Split(',');

          
            string json = Request.Form["SaveCaptureData"].ToString();
          
            if (!string.IsNullOrEmpty(json))
            {
                // Deserialize JSON into the SaveCaptureData object using System.Text.Json
                 obj = System.Text.Json.JsonSerializer.Deserialize<SaveCaptureData[]>(json);

                // When deserializing using Newtonsoft.Json.JsonConvert
              
            }
           


            List<filedetails> filedetails = new List<filedetails>();
            string UploadPath = _Configuration["UploadedFiles"].ToString();
            string SavePath = Path.Combine(UploadPath, gcinumber);

            string filesnotallowed = Request.Form["filenottobeinserted"].ToString();
            List<Jsonfiledetails> filenottobeinserted = new List<Jsonfiledetails>();
            filenottobeinserted = System.Text.Json.JsonSerializer.Deserialize(filesnotallowed, typeof(List<Jsonfiledetails>)) as List<Jsonfiledetails>;
     

            string filetodelete = Request.Form["filetobedeleteddb"].ToString();
            List<Jsonfiletobedeleteddetails> filetodeletedb = new List<Jsonfiletobedeleteddetails>();
            filetodeletedb = System.Text.Json.JsonSerializer.Deserialize(filetodelete, typeof(List<Jsonfiletobedeleteddetails>)) as List<Jsonfiletobedeleteddetails>;
            // file details
            if (files.Count == id.Length)
            {
                int ik = 0;
                foreach (IFormFile source in files)
                {
                    filedetails f = new filedetails();
                    string filename = ContentDispositionHeaderValue.Parse(source.ContentDisposition).FileName.Trim('"');
                    string extension = Path.GetExtension(filename).ToString().ToLower();
                    int pendingrequirementid = Convert.ToInt32(id[ik]);
                    bool t = true;
                    for (int ij = 0; ij < filenottobeinserted.Count; ij++)
                    {
                        if ((Convert.ToInt32(filenottobeinserted[ij].pendingrequirementid) == pendingrequirementid) && (filenottobeinserted[ij].filename == filename))
                        {
                            t = false;
                            break;
                        }
                    }

                    if ((extension == ".pdf" || extension == ".zip" || extension == ".doc" || extension == ".txt" || extension == ".xlsx"
                        || extension == ".xls" || extension == ".docx" || extension == ".jpeg" || extension == ".jpg") && t)
                    //if ((extension == ".pdf" ) && t)
                    {
                        // file upload
                        filename = this.EnsureCorrectFilename(filename);
                        string FileName = string.Empty;

                        if (!Directory.Exists(UploadPath))
                        {
                            Directory.CreateDirectory(UploadPath);
                        }

                        if (!Directory.Exists(SavePath))
                        {
                            Directory.CreateDirectory(SavePath);
                        }

                        using (FileStream output = System.IO.File.Create(GetPathAndFilenameClientupload(filename, SavePath)))
                        {
                            FileName = Path.GetFileName(output.Name);
                            // creating object to save in db
                            f.pendingrequirementid = pendingrequirementid;
                            f.filename = FileName;
                            filedetails.Add(f);


                            // Save File
                            source.CopyTo(output);
                            // Save Data
                            output.Flush();

                        }



                    }
                    else if (!(extension == ".pdf" || extension == ".zip" || extension == ".doc" || extension == ".txt" || extension == ".xlsx"
                        || extension == ".docx" || extension == ".xls" || extension == ".jpeg" || extension == ".jpg"))
                    {
                        result = "Only zip, pdf, doc, docx, xlsx, txt, jpeg , jpg files allowed!";
                        //break;
                        return new JsonResult(result);
                    }


                    ik = ik + 1;

                }

                // to delete existing files
                if (filetodeletedb.Count > 0)
                {
                    for (int l = 0; l < filetodeletedb.Count; l++)
                    {
                        string fname = filetodeletedb[l].filename;
                        if (System.IO.File.Exists(Path.Combine(SavePath, fname)))
                        {
                            System.IO.File.Delete(Path.Combine(SavePath, fname));
                        }
                    }
                }

                if (result == "")
                {
                    // call method to save all details in db
                    int userid = (int)HttpContext.Session.GetInt32("UserId");
                    var res = _pendingRequirementService.SavePendingRequirementData(Records, filedetails, userid, action, filetodeletedb, entityid,obj, IsDummyRefrence);
                    if (res.error != null)
                    {
                        result = res.error;
                    }
                    else
                    {
                        //if (action == "Submit")
                        //{
                        //    string r = SubmitAPICall(Convert.ToInt32(entityid));
                        //    if (r != "Success")
                        //        result = r;
                        //    else
                        //        result = res.result;
                        //}
                        //else
                        result = res.result;
                    }
                }
            }
            else
            {
                result = "Error in File Upload!";
                return new JsonResult(result);
            }

            return new JsonResult(result);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveDocs(IList<IFormFile> files)
        {
            var result = "";
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            string gcinumber = Request.Form["intCaseID"].ToString();
            string entityid = Request.Form["EntityID"].ToString();
            string requirementid = Request.Form["RequirementID"].ToString();
            string[] id = new string[] { };

            if (requirementid != "")
                id = requirementid.Split(',');

            List<filedetails> filedetails = new List<filedetails>();
            string UploadPath = _Configuration["UploadedFiles"].ToString();
            string SavePath = Path.Combine(UploadPath, gcinumber);

            string filesnotallowed = Request.Form["filenottobeinserted"].ToString();
            List<Jsonfiledetails> filenottobeinserted = new List<Jsonfiledetails>();
            filenottobeinserted = System.Text.Json.JsonSerializer.Deserialize(filesnotallowed, typeof(List<Jsonfiledetails>)) as List<Jsonfiledetails>;

            string filetodelete = Request.Form["filetobedeleteddb"].ToString();
            List<Jsonfiletobedeleteddetails> filetodeletedb = new List<Jsonfiletobedeleteddetails>();
            filetodeletedb = System.Text.Json.JsonSerializer.Deserialize(filetodelete, typeof(List<Jsonfiletobedeleteddetails>)) as List<Jsonfiletobedeleteddetails>;

            // file details
            if (files.Count == id.Length)
            {
                int ik = 0;
                foreach (IFormFile source in files)
                {
                    filedetails f = new filedetails();
                    string filename = ContentDispositionHeaderValue.Parse(source.ContentDisposition).FileName.Trim('"');
                    string extension = Path.GetExtension(filename).ToString().ToLower();
                    int pendingrequirementid = Convert.ToInt32(id[ik]);
                    bool t = true;
                    for (int ij = 0; ij < filenottobeinserted.Count; ij++)
                    {
                        if ((Convert.ToInt32(filenottobeinserted[ij].pendingrequirementid) == pendingrequirementid) && (filenottobeinserted[ij].filename == filename))
                        {
                            t = false;
                            break;
                        }
                    }

                    if ((extension == ".pdf" || extension == ".zip" || extension == ".doc" || extension == ".txt" || extension == ".xlsx"
                        || extension == ".xls" || extension == ".docx" || extension == ".jpeg" || extension == ".jpg") && t)
                    {
                        // file upload
                        filename = this.EnsureCorrectFilename(filename);
                        string FileName = string.Empty;

                        if (!Directory.Exists(UploadPath))
                        {
                            Directory.CreateDirectory(UploadPath);
                        }

                        if (!Directory.Exists(SavePath))
                        {
                            Directory.CreateDirectory(SavePath);
                        }

                        using (FileStream output = System.IO.File.Create(GetPathAndFilenameClientupload(filename, SavePath)))
                        {
                            FileName = Path.GetFileName(output.Name);
                            // creating object to save in db
                            f.pendingrequirementid = pendingrequirementid;
                            f.filename = FileName;
                            filedetails.Add(f);


                            // Save File
                            source.CopyTo(output);
                            // Save Data
                            output.Flush();

                        }



                    }
                    else if (!(extension == ".pdf" || extension == ".zip" || extension == ".doc" || extension == ".txt" || extension == ".xlsx"
                        || extension == ".docx" || extension == ".xls" || extension == ".jpeg" || extension == ".jpg"))
                    {
                        result = "Only zip, pdf, doc, docx, xlsx, txt, jpeg , jpg files allowed!";
                        //break;
                        return new JsonResult(result);
                    }

                    ik = ik + 1;

                }

                // to delete existing files
                if (filetodeletedb.Count > 0)
                {
                    for (int l = 0; l < filetodeletedb.Count; l++)
                    {
                        string fname = filetodeletedb[l].filename;
                        if (System.IO.File.Exists(Path.Combine(SavePath, fname)))
                        {
                            System.IO.File.Delete(Path.Combine(SavePath, fname));
                        }
                    }
                }

                if (result == "")
                {
                    // call method to save all details in db
                    int userid = (int)HttpContext.Session.GetInt32("UserId");                   
                     res = _pendingRequirementService.SavePendingRequirementDocs(filedetails, userid, filetodeletedb, entityid);
                    //if (res.error != null)
                    //{
                    //    result = res.error;
                    //}
                    //else
                    //{
                    //    result = res.result;
                    //}
                    //result = res;
                }
            }
            else
            {
                result = "Error in File Upload!";
                return new JsonResult(result);
            }

            return new JsonResult(res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteDoc(int docid, int CasePendingRequirementID, string filename, int intCaseID)
        {
            var result = "";

            string UploadPath = _Configuration["UploadedFiles"].ToString();
            string SavePath = Path.Combine(UploadPath, intCaseID.ToString());

            // to delete existing file (reject any path traversal in the supplied file name)
            if (TryResolveSafeFilePath(SavePath, filename, out string fileToDelete) && System.IO.File.Exists(fileToDelete))
            {
                System.IO.File.Delete(fileToDelete);
            }

            if (result == "")
            {
                // call method to save all details in db
                int userid = (int)HttpContext.Session.GetInt32("UserId");
                var res = _pendingRequirementService.DeletePendingRequirementDoc(userid, docid, CasePendingRequirementID);
                if (res.error != null)
                {
                    result = res.error;
                }
                else
                {
                    result = res.result;
                }
            }

            return new JsonResult(result);
        }

        private string EnsureCorrectFilename(string filename)
        {
            if (filename.Contains("\\")) filename = filename.Substring(filename.LastIndexOf("\\") + 1);

            return filename;
        }

        private string GetPathAndFilenameClientupload(string filename, string SavePath)
        {
            string FName = Path.GetFileName(filename).ToString();
            string Extension = Path.GetExtension(filename).ToString();
            FName = FName.Replace(Extension, "");
            FName = FName + "_" + DateTime.Now.ToString("yyyyddMHHmmss") + Extension;
            return Path.Combine(SavePath, FName);

        }

        //public string SubmitAPICall(int entityid)
        //{
        //    string result = "";
        //    string apiUrl = "https://localhost:44330/api/v1/";   //dev
        //    ComplainceManagerUpdate res = __pendingRequirementService.GetSubmittedRecord(entityid);

        //    if (!string.IsNullOrEmpty(apiUrl))
        //    {
        //        using (var client = new HttpClient())
        //        {


        //            string inputJson = System.Text.Json.JsonSerializer.Serialize(res);
        //            HttpContent inputContent = new StringContent(inputJson, Encoding.UTF8, "application/json");

        //            HttpResponseMessage response = client.PostAsync(apiUrl + "Outreach/ComplainceManagerUpdate", inputContent).Result;

        //            if (response.IsSuccessStatusCode)
        //            {
        //                ComplainceManagerOutput r = Newtonsoft.Json.JsonSerializer.Deserialize(response.Content.ReadAsStringAsync().Result,typeof(ComplainceManagerOutput)) as ComplainceManagerOutput;

        //                if (r.errormsg != "")
        //                {
        //                    result = r.result;

        //                    // parul: mail trigger dev
        //                    #region "Send Mail"
        //                    bool strOutput;

        //                    string strBody = "";

        //                    string strSubject = "Outreach submitted";
        //                    string strEmailRecipientFrom = _Configuration["myConfiguration:EmailFromRecipient"].ToString();
        //                    string strEmailccRecipient = _Configuration["myConfiguration:EmailDistributionList"].ToString();
        //                    string strEmailRecipientTo = _Configuration["myConfiguration:EmailDistributionList"].ToString();
        //                    if (_EmailService.SendMail(string.Empty, strEmailRecipientFrom, strEmailRecipientTo, strEmailccRecipient, strSubject, strBody))
        //                        strOutput = true;
        //                    else
        //                        strOutput = false;
        //                    #endregion
        //                }
        //                else
        //                {
        //                    result = r.errormsg;
        //                }


        //            }
        //            else if (response.StatusCode == HttpStatusCode.Unauthorized)
        //            {
        //                result = ViewBag.Message = "Authorization failed.";
        //            }
        //            else
        //            {
        //                try
        //                {
        //                    JObject json2 = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

        //                    result = json2["Message"].ToString();
        //                }
        //                catch
        //                {
        //                    result = "Cannot connect to API";
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        result = "Base URL not found";
        //    }



        //    return result;
        //}
        [HttpGet]
        public JsonResult SubmitDetails(string signedby, string signeddate, string IDs, int EntityID, int intCaseID)
        {
            var result = "";

            var UserName = HttpContext.Session.GetString("UserName");
            var FullName = HttpContext.Session.GetString("UserFullName");

            int entityCount = 0, docCount = 0;


            int userid = (int)HttpContext.Session.GetInt32("UserId");
            var res = _pendingRequirementService.SubmitPendingRequirementData(UserName, signeddate, IDs, userid);

            if (res.error != null)
            {
                result = res.error;
            }
            else
            {
                result = res.result;

                try
                {
                    #region "Send Mail-Old"
                    //string EmailFromRecipient = _Configuration["myConfiguration:EmailFromRecipient"].ToString();
                    //string strOutput = string.Empty;
                    //string UserFullName = HttpContext.Session.GetString("UserFullName");
                    //string strEmail = HttpContext.Session.GetString("EmailID");

                    ////// Send mail
                    //string appURL = _Configuration["myConfiguration:appURL"].ToString();

                    //string strBody = "Hi " + UserFullName + ",<br /> <br /> Pending requirements submitted successfully.  "
                    //    + "<br/><br />Thanks. <br /> <br /> **** This is a system generated mail. Please do not respond**** “ ";
                    //string strSubject = "Outreach Default Password";

                    //string strEmailRecipient = EmailFromRecipient; // MyConfiguration.EmailFromRecipient;
                    //_EmailService.SendMail(string.Empty, strEmailRecipient, strEmail, string.Empty, strSubject, strBody)

                    ////if (_EmailService.SendMail(string.Empty, strEmailRecipient, strEmail, string.Empty, strSubject, strBody))
                    ////    strOutput = "Mail Sent to the Registered Email ID";
                    ////else
                    ////    strOutput = "Error while sending mail to registered Email";
                    #endregion

                    #region "Send Mail"
                    string EmailFromRecipient = _Configuration["myConfiguration:EmailFromRecipient"].ToString();
                    string BannerImgPath = _Configuration["BannerImgPath"].ToString();
                    string ImportPath = _Configuration["UploadedFiles"].ToString();
                    string AcknowledgementPDfPath = _Configuration["AcknowledgementPDfPath"].ToString();
                    string AcknowledgementHTMLFileName = _Configuration["AcknowledgementHTMLFileName"].ToString();
                    string AcknowledgementPDfFileName = _Configuration["AcknowledgementPDfFileName"].ToString();
                    string strOutput = string.Empty;
                    string UserFullName = HttpContext.Session.GetString("UserFullName").ToTitleCase();
                    string strEmail = HttpContext.Session.GetString("EmailID");
                    string MailImageHeight = _Configuration["MailImageHeight"].ToString();
                    //// Send mail
                    string appURL = _Configuration["myConfiguration:appURL"].ToString();
                    string Reference = _Configuration["OurReference"].ToString();
                    string MailAttachmentFile = _Configuration["MailAttachmentFile"].ToString();
                    //string strBody = "<html><head> <meta charset='utf-8'><style>*{padding: 0; margin: 0; box-sizing: border-box; font-family: Calibri; line-height: 20px; color: #404040; font-size: 16px;}</style></head><body> <table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:auto;border-left:0px solid #ededed;border-right: 0px solid #ededed;'> <tbody> <tr> <td width='90%' style='border:none;padding:20px 0;'><a href='' target='_blank'> <img src='"+ BannerImgPath + "' width='auto' height='60' alt='M&G Logo'/> </a> </td></tr><tr><strong style='font-size:14px; '> Dear "+ UserFullName + "</br></br></strong></td></tr><tr> <td style='text-align:left;'> <p> This is an acknowledgement of your submission of the outreach requirements </br>on Outreach Portal. </p></br></br> <p>Attached is digital acknowledgement report of your submission.</p></br> </td></tr><tr style='text-align: left;'> <td> <p>Thank you for your help with this.</p></br> <p>Kind Regard, <br><strong> Compliance Manager Team</strong></p></td></tr></tbody> </table></body></html>";
                    //string strBody = "<html><head><style>{padding: 0;margin: 0;box-sizing: border-box;font-family: Calibri;line-height: 20px;color: #404040;font-size: 16px;}</style>" +
                    //    "</head><body><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:auto;border-left:0px solid #ededed;border-right: 0px solid #ededed;'>" +
                    //    "<tbody><tr><td width='90%' style='border:none;padding:20px 0;'><a href='' target='_blank'> <img src='" + BannerImgPath + "' width='auto' height='60' alt='M&G Logo'/> </a></td></tr>" +
                    //    "<tr><td><strong style='font-size:14px;'> Dear " + UserFullName + "<br/><br/></strong></td></tr>" +
                    //    "<tr><td style = 'text-align:left;'><p> This is an acknowledgement of your submission of the outreach requirements<br/> on Outreach Portal.</p><br/>" +
                    //    "<br/><p> Attached is digital acknowledgement report of your submission.</p><br/></td></tr><tr style='text-align: left;'><td>" +
                    //    "<p>Thank you for your help with this.</p><br/><p> Kind Regards,<br/><strong> Compliance Manager Team </strong></p></td></tr>" +
                    //    "</tbody></table></body></html>";

                    //string strBody = "<html><head><meta charset='utf-8'><style>body{padding: 0;margin: 0;box-sizing: border-box;font-family: Calibri;line-height: 20px;color: #404040;font-size: 16px;}</style></head><body><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:auto;border-left:0px solid #ededed;border-right: 0px solid #ededed;'><tbody><tr><td width='90%' style='border:none;padding:20px 0;'><a href='' target='_blank'> <img src='" + BannerImgPath + "' width='auto' height='60' alt='M&G Logo' /> </a></td></tr><tr><td><strong style='font-size:14px;'> Dear " + UserFullName + "<br /><br /></strong></td></tr><tr><td style='text-align:left;'><p> This is an acknowledgement of your submission of the outreach requirements on Outreach Portal.</p><br /><p> Attached is digital acknowledgement report of your submission.</p></td></tr><tr style='text-align: left;'><td><p>Thank you for your help with this.</p><br /><p> Kind Regards,<br /><strong> Compliance Manager Team </strong></p></td></tr></tbody></table></body></html>";
                    //string strBody = "<html><head><meta charset='utf-8'><style type='text/css'> body{padding: 0;margin: 0;box-sizing: border-box;text-align:left;font-family:Calibri;line-height: 20px;color: #656565;text-decoration: none;outline: none;font-size: 13px;}</style></head><body><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:auto;'><tbody><tr><td width='90%' style='border:none;padding:20px 0;'><img src='" + BannerImgPath + "' width='auto' height='60' alt='M&G Logo' /> </a></td></tr><tr><td><strong style='font-size:14px;'> Dear " + UserFullName + "<br /><br /></strong></td></tr><tr><td style='text-align:left;'><p> This is an acknowledgement of your submission of the outreach requirements on Outreach Portal.</p><p> Attached is digital acknowledgement report of your submission.</p></td></tr><tr style='text-align: left;'><td><p>Thank you for your help with this.</p><br /><p> Kind Regards,<br /><strong> Compliance Manager Team </strong></p></td></tr></tbody></table></body></html>";
                    //22-09-2021

                    //prashantn
                    // string strBody = "<html><head><meta charset='utf-8'><style type='text/css'> body{padding: 0;margin: 0;box-sizing: border-box;text-align:left;font-family:Arial;line-height: 20px;color: #656565;text-decoration: none;outline: none;font-size: 10px;}</style></head><body><table width = '700' border = '0' cellspacing = '0' cellpadding = '0' style = 'margin:auto;'><tbody><tr><td width = '90%' style = 'border:none;padding:20px 0;'><img src = '" + BannerImgPath + "' width = 'auto' height = '60' alt = 'M&G Logo'/> </a></td></tr><tr><td><strong style = 'font-size:14px;'> Dear " + UserFullName + " <br/><br/></strong></td></tr><tr><td style = 'text-align:left;'><p> Thank you for using the M&G customer portal to upload the requested documentation.Please find attached electronic submission acknowledgement report of your submission.</p><p> We will review the documentation that you sent us and if it meets our requirements we will make the relevant updates to our records, we will only contact you again if we need further information.</p></td></tr><tr style = 'text-align: left;'><td><br/><p> Kind Regards,<br/><br/> M&G Due Diligence Support Team</p></td></tr></tbody></table></body> ";

                    #region Email formatted body
                    StringBuilder emailBody = new StringBuilder();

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
                    emailBody.AppendLine("    color: #656565;");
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
                    emailBody.AppendLine("    <td align='center'><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:0 auto; border-collapse: collapse; border: 1px solid #dedede;'>");
                    emailBody.AppendLine("        <tbody>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td colspan='5' height='30'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr valign='middle'>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    // emailBody.AppendLine("            <td colspan='3' ><img src='" + BannerImgPath + "' alt='' height='60' width='auto'></td>");
                    emailBody.AppendLine("            <td colspan='3' ><img src='" + BannerImgPath + "' alt='' height='" + MailImageHeight + "'  width='auto'></td>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td colspan='5' height='25'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr >");
                    emailBody.AppendLine("            <td width='6%'  style='padding-bottom: 10px;'>&nbsp;</td>");
                    emailBody.AppendLine("            <td colspan='3' style='padding-bottom: 10px;' ><p style='color: #525252;'> Dear <b>" + UserFullName + "</b>, </p></td>");
                    emailBody.AppendLine("            <td width='6%'  style='padding-bottom: 10px;'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("            <td colspan='3' ><p style='color: #6a6a6a; margin-bottom: 15px;'>Thank you for using the Client portal to upload your documentation. ");
                    emailBody.AppendLine("Please find attached an acknowledgement of the electronic submission.<BR><BR>");

                    emailBody.AppendLine("We will review the documentation that you have provided and if it meets our requirements we will make the relevant updates to our records. ");
                    emailBody.AppendLine("We will only contact you again if we need further information.</p></td>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td colspan='5' height='12'>&nbsp;</td>");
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
                    #endregion
                    //string strEmailRecipient = EmailFromRecipient; // MyConfiguration.EmailFromRecipient;
                    //_EmailService.SendMail(string.Empty, strEmailRecipient, strEmail, string.Empty, strSubject, strBody)

                    #region PDF Attachement

                    var pendingRequirnmentDetails = _pendingRequirementService.PendingRequirementDataList(userid, intCaseID, EntityID);
                    var entityAll = _pendingRequirementService.GetPendingRequirementData(userid);
                    var entity = entityAll.pendingRequirementLists.Find(x => x.EntityId.Contains(EntityID.ToString()));
                    string OutReachPurpose = pendingRequirnmentDetails.ElectronicSubmissionDeclaration.ToString();//entityAll.OutReachPurpose.ToString();
                    OutReachPurpose = OutReachPurpose.Remove(0, 140);
                    string EntityId = entity.vcrUniqueID;
                    string RequirementDueDate = Convert.ToDateTime(entity.RequirementDueDate.ToString()).ToString("dd-MMM-yyyy");
                    string LegalName = entity.LegalName;
                    string Jurisdiction = entity.Jurisdiction;
                    string RegistrationType = entity.RegistrationType;

                    StringBuilder html = new StringBuilder();
                    foreach (DocumentList objDocuments in pendingRequirnmentDetails.DocumentList)
                    {
                        html.Append("<tr valign=\"center\"><td height=\"30px\" class=\"listb\"> " + pendingRequirnmentDetails.PendingRequirementList.Find(x => x.CasePendingRequirementID.Equals(objDocuments.CasePendingRequirementID)).RequirementName + " </td>");
                        html.Append("<td  class=\"list1\" >" + pendingRequirnmentDetails.PendingRequirementList.Find(x => x.CasePendingRequirementID.Equals(objDocuments.CasePendingRequirementID)).ClientComment + "</td>");
                        html.Append("<td class=\"list1\" >" + objDocuments.DocumentName + "</td></tr>");
                    }
                    //<!DOCTYPE html><html><head><style type=\"text/css\">body{padding:0;margin:0;box-sizing:border-box;font-family:Calibri;line-height:20px;color:#656565;text-decoration:none;outline:none;font-size:18px}.list{padding:8px 10px;color:#525252;height:20px;}.list1{padding:10px 10px;color:#656565;border-bottom:1px solid #e5e5e5}.listb{padding:10px 10px;color:#525252;font-weight:bold;border-bottom:1px solid #e5e5e5}.listtd{background-color:#f4f5f8}.listtbl{width:100%;border:2px solid #d3e8ea;border-collapse: collapse;}.maintbl{width:100%;border-width:20px}.maintbl1{width:100%;margin:0 auto;border-collapse:collapse;border:2px solid #dedede}.eca{border-bottom:1px solid #dedede;font-size:20px;font-weight:bold;color:#6a6a6a}.borderbottom{border-bottom:1px solid #dedede}.p1{color:#838383}.p2{color:#005c61;font-weight:bold}.tdED{background:#fd4f23}.tdImg1{width:4%;height:40px;color:#fff;padding-left:20px;padding-bottom:10px;padding-top:15px}.tdImg2{width:96%;color:#fff;padding-left:10px;padding-right:20px;padding-bottom:10px;padding-top:15px}.tdORP{color:#fff;padding-left:20px;padding-right:20px;padding-bottom:20px}</style></head><body><table class=\"maintbl\"><tr><td align=\"center\"><table class=\"maintbl1\"><tbody><tr><td style=\"width: 6 %; height: 46px; \">&nbsp;</td><td colspan=\"3\" class=\"eca\">Electronic Submission Acknowledgment</td><td style=\"width: 6 %; \">&nbsp;</td></tr><tr><td colspan=\"5\" style=\"height: 30px\">&nbsp;</td></tr><tr valign=\"middle\"><td width=\"6 % \">&nbsp;</td><td colspan=\"3\"><img src='" + BannerImgPath + "' alt=\"\" height=\"80\" /></td><td width=\"6 % \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6 % \" height=\"67\">&nbsp;</td><td width=\"42 % \" class=\"borderbottom\"><p class=\"p1\">Our Reference</p><p class=\"p2\">" + EntityId + "</p></td><td width=\"6 % \">&nbsp;</td><td width=\"42 % \" class=\"borderbottom\"><p class=\"p1\">Outreach Due Date</p><p class=\"p2\">" + RequirementDueDate + "</p></td><td width=\"6 % \">&nbsp;</td></tr><tr><td width=\"6 % \" height=\"67\">&nbsp;</td><td width=\"42 % \" class=\"borderbottom\"><p class=\"p1\">Entity Name</p><p class=\"p2\">" + LegalName + "</p></td><td width=\"6 % \">&nbsp;</td><td width=\"42 % \" class=\"borderbottom\"><p class=\"p1\">Jurisdiction</p><p class=\"p2\">" + Jurisdiction + "</p></td><td width=\"6 % \">&nbsp;</td></tr><tr><td width=\"6 % \" height=\"67\">&nbsp;</td><td width=\"42 % \"><p class=\"p1\">Client Owner</p><p class=\"p2\">" + UserFullName + "</p></td><td width=\"6 % \">&nbsp;</td><td width=\"42 % \"><p class=\"p1\">Entity Type</p><p class=\"p2\">" + RegistrationType + "</p></td><td width=\"6 % \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"20\">&nbsp;</td></tr><tr><td width=\"6 % \">&nbsp;</td><td colspan=\"3\" align=\"center\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"listtbl\"><tbody><tr class=\"listtd\"><td class=\"list\">Requirements</td><td class=\"list\">Client comments</td><td class=\"list\">Uploaded documents</td></tr> " + html + "</tbody></table></td><td width=\"6 % \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6 % \">&nbsp;</td><td colspan=\"3\" class=\"tdED\"><table cellspacing=\"0\" cellpadding=\"0\" style=\"width: 100 %; border - collapse: collapse; border: 0; \"><tbody><tr valign=\"middle\"><td class=\"tdImg1\"> <img src=\""+ appURL + "images/checkBox.jpg\" height=\"20\" alt=\"\" /> </td><td class=\"tdImg2\">Electronic declaration:</td></tr><tr><td colspan=\"2\" class=\"tdORP\">" + OutReachPurpose + ".</td></tr></tbody></table></td><td width=\"6 % \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6 % \">&nbsp;</td><td colspan=\"3\"><p style=\"text - align: left; padding - bottom: 5px; color: #797979;\">Digitally Signed by : <b style=\"color: #5f5f5f;\">" + signedby + "</b></p><p style=\"text-align: left; padding-bottom: 5px; color: #797979;\">Email : <b style=\"color: #5f5f5f; display: inline-block;\"> " + strEmail + "</b></p><p style=\"text-align: left; color: #797979;\">Date : <b style=\"color: #5f5f5f;\">" + DateTime.Now.ToString("dd-MMM-yy") + "</b></p></td><td width=\"6%\">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr></tbody></table></td></tr></table></body></html>
                    string strPdfBody = "<!DOCTYPE html><html><head><style type=\"text/css\">body{padding:0;margin:0;box-sizing:border-box;font-family:Calibri;line-height:normal;color:#656565;text-decoration:none;outline:none;font-size:18px}.list{padding:8px 10px;color:#525252;height:20px;width:30%;}.list1{padding:10px 10px;color:#656565;border-bottom:1px solid #e5e5e5}.listb{padding:10px 10px;color:#525252;font-weight:bold;border-bottom:1px solid #e5e5e5}.listtd{background-color:#f4f5f8}.listtbl{width:100%;border:2px solid #d3e8ea;border-collapse: collapse;}.maintbl{width:100%;}.maintbl1{width:100%;margin:0 auto;border-collapse:collapse;}.eca{border-bottom:1px solid #dedede;font-size:20px;font-weight:bold;color:#6a6a6a}.borderbottom{border-bottom:1px solid #dedede}.p1{color:#838383}.p2{color:#005c61;font-weight:bold}.tdED{background:#fd4f23}.tdImg1{width:4%;height:40px;color:#fff;padding-left:20px;padding-bottom:10px;padding-top:15px}.tdImg2{width:96%;color:#fff;padding-left:10px;padding-right:20px;padding-bottom:10px;padding-top:15px}.tdORP{color:#fff;padding-left:20px;padding-right:20px;padding-bottom:20px}</style></head><body><table class=\"maintbl\"><tr><td align=\"center\"><table class=\"maintbl1\"><tbody><tr><td style=\"width: 6%; height: 46px; \">&nbsp;</td><td colspan=\"3\" class=\"eca\">Electronic Submission Acknowledgment</td><td style=\"width: 6%; \">&nbsp;</td></tr><tr><td colspan=\"5\" style=\"height: 30px\">&nbsp;</td></tr><tr valign=\"middle\"><td width=\"6%\">&nbsp;</td><td colspan=\"3\"><img src='" + MailAttachmentFile + "' alt=\"\" height=\"'" + MailImageHeight + "'\" /></td><td width=\"6% \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6% \" height=\"67\">&nbsp;</td><td width=\"42% \" class=\"borderbottom\"><p class=\"p1\">'" + Reference + "'</p><p class=\"p2\">" + EntityId + "</p></td><td width =\"6% \">&nbsp;</td><td width=\"42% \" class=\"borderbottom\"><p class=\"p1\">Name</p><p class=\"p2\">" + LegalName + "</p></td><td width =\"6% \">&nbsp;</td></tr><tr><td width=\"6%\" height=\"67\">&nbsp;</td><td width=\"42%\" class=\"borderbottom\"><p class=\"p1\">Contact</p><p class=\"p2\">" + UserFullName + "</p></td><td width=\"6% \">&nbsp;</td><td width=\"42% \" style=\"display:none;\">&nbsp;</td><td width=\"6% \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"20\">&nbsp;</td></tr><tr><td width=\"6% \">&nbsp;</td><td colspan=\"3\" align=\"center\"><table cellspacing=\"0\" cellpadding=\"0\" class=\"listtbl\"><tbody><tr class=\"listtd\"><td class=\"list\">Requirements</td><td class=\"list\">Comments</td><td class=\"list\">Uploaded documents</td></tr>" + html + "</tbody></table></td><td width=\"6% \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6% \">&nbsp;</td><td colspan=\"3\" class=\"tdED\"><table cellspacing=\"0\" cellpadding=\"0\" style=\"width: 100%; border - collapse: collapse; border: 0; \"><tbody><tr valign=\"middle\"><td class=\"tdImg1\"><img src=\"" + appURL + "images/checkBox.jpg\" height=\"20\" alt=\"\" /></td><td class=\"tdImg2\">Electronic declaration:</td></tr><tr><td colspan=\"2\" class=\"tdORP\">" + OutReachPurpose + "</td></tr></tbody></table></td><td width =\"6% \">&nbsp;</td></tr><tr><td colspan=\"5\" height=\"25\">&nbsp;</td></tr><tr><td width=\"6% \">&nbsp;</td><td colspan=\"3\"><p style=\"text-align:left;padding-bottom:5px;color: #797979;\">Digitally Signed by : <b style=\"color: #5f5f5f;\">" + signedby + "</b></p><p style=\"text-align:left;padding-bottom:5px;color: #797979;\">Email : <b style=\"color: #5f5f5f;\"> " + strEmail + "</b></p><p style=\"text-align:left;padding-bottom:5px;color: #797979;\">Date : <b style=\"color: #5f5f5f;\">" + DateTime.Now.ToString("dd-MMM-yy") + "</b></p></td><td width=\"6%\">&nbsp;</td></tr><tr><td colspan=\"5\" style=\"height: 20px\">&nbsp;</td></tr></tbody></table></td></tr></table></body></html>";

                    //StringReader sr = new StringReader(strPdfBody.ToString());
                    //Document pdfDoc = new Document(PageSize.A4, 0f, 10f, 10f, 0f);
                    //HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
                    //MemoryStream memoryStream = new MemoryStream();
                    //PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
                    //pdfDoc.Open();
                    //htmlparser.Parse(sr);
                    //pdfDoc.Close();
                    //byte[] bytes = memoryStream.ToArray();

                    byte[] bytes;
                    using (MemoryStream stream = new System.IO.MemoryStream())
                    {
                        stream.Position = 0;
                        StringReader sr = new StringReader(strPdfBody);
                        iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 0f, 0f, 0f, 0f);//new Rectangle(595f, 560f), 0f, 0f, 0f, 0f);;                        
                        PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();
                        PdfContentByte content = writer.DirectContent;
                        iTextSharp.text.Rectangle rectangle = new iTextSharp.text.Rectangle(pdfDoc.PageSize);
                        rectangle.Left += pdfDoc.LeftMargin;
                        rectangle.Right -= pdfDoc.RightMargin;
                        rectangle.Top -= pdfDoc.TopMargin;
                        rectangle.Bottom += pdfDoc.BottomMargin;
                        content.SetColorStroke(iTextSharp.text.BaseColor.GRAY);
                        content.Rectangle(rectangle.Left, rectangle.Bottom, rectangle.Width, rectangle.Height);
                        content.Stroke();
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                        pdfDoc.Close();
                        bytes = stream.ToArray();
                    }


                    if (!Directory.Exists(AcknowledgementPDfPath))
                    {
                        Directory.CreateDirectory(AcknowledgementPDfPath);
                    }
                    else
                    {
                        DirectoryInfo dir = new DirectoryInfo(AcknowledgementPDfPath);
                        foreach (FileInfo fi in dir.GetFiles())
                        {
                            fi.Delete();
                        }
                    }

                    string filePath = Path.Combine(AcknowledgementPDfPath, EntityId + "_" + AcknowledgementPDfFileName);// Path.GetFileName("Electronic_Submission_Acknowledgement_" + EntityId + ".pdf");
                    System.IO.File.WriteAllBytes(filePath, bytes);

                    string filePath1 = Path.Combine(AcknowledgementPDfPath, EntityId + "_" + AcknowledgementHTMLFileName);// Path.GetFileName("Electronic_Submission_Acknowledgement_" + EntityId + ".pdf");
                    System.IO.File.WriteAllText(filePath1, strPdfBody);


                    #endregion

                    string strSubject = LegalName + " - Electronic Submission Acknowledgement";
                    if (_EmailService.SendMail(string.Empty, EmailFromRecipient, strEmail, string.Empty, strSubject, strBody, filePath, true))
                        strOutput = "Mail Sent to the Registered Email ID";
                    else
                        strOutput = "Error while sending mail to registered Email";

                    #endregion


                }
                catch (Exception ex)
                {
                    result = ex.ToString();
                }
                //System.IO.File.Delete(Path.Combine(filePath));


                // string r = SubmitAPICall(EntityID);
                //    if (r != "Success")
                //        result = r;
                //    else
                //        result = res.result;
            }

            return new JsonResult(result);

        }
        [HttpGet]
        public JsonResult GetChatHistory(int intCasePendingRequirementID, int CaseRequirementTransID)
        {
            var result = _pendingRequirementService.GetChatHistory(intCasePendingRequirementID, CaseRequirementTransID);

            return new JsonResult(result);
        }
        [HttpGet]
        public JsonResult GetPendingRequirementDetail(int CaseRequirementTransID)
        {

            var result = _pendingRequirementService.GetPendingRequirementDetail(CaseRequirementTransID);

            return new JsonResult(result);
        }


        [HttpGet]
        public IActionResult DownloadFilesStatusAsync(string filename, string CaseID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filename)
                || filename.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
                || filename.Contains("..")
                || filename.Contains("/")
                || filename.Contains("\\"))
                {
                    return Json(new
                    {
                        StatusCode = 500,
                        Message = "Unexpected error occurred."
                    });
                }

                // 2️ Validate CaseID (numeric or allowed pattern)
                if (string.IsNullOrWhiteSpace(CaseID) || !System.Text.RegularExpressions.Regex.IsMatch(CaseID, @"^[0-9]+$"))
                {
                    return Json(new
                    {
                        StatusCode = 500,
                        Message = "Unexpected error occurred."
                    });
                }

                string uploadPath = _Configuration["UploadedFiles"].ToString();
                string caseFolderPath = Path.Combine(uploadPath, CaseID);
                string SavePath = Path.Combine(caseFolderPath, filename);

                if (!System.IO.File.Exists(SavePath))
                {
                    return Json(new
                    {
                        StatusCode = 500,
                        Message = "Unexpected error occurred."
                    });
                }

                return Json(new
                {
                    StatusCode = 200,
                    Message = ""
                });
                //return File(memory, contentype, filename);
            }
            catch
            {
                return Json(new
                {
                    StatusCode = 500,
                    Message = "Unexpected error occurred."
                });
            }
        }
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> DownloadFilesAsync(string filename, string CaseID)
        {
            try
            {
                
                string uploadPath = _Configuration["UploadedFiles"].ToString();
                if (!IsValidCaseId(CaseID))
                    return NotFound();

                string caseFolderPath = Path.Combine(uploadPath, CaseID);
                if (!TryResolveSafeFilePath(caseFolderPath, filename, out string SavePath))
                    return NotFound();

                // 6️ Read file into memory
                string extension = filename.Substring((filename.LastIndexOf('.') + 1));
                var memory = new MemoryStream();

                using (var stream = new FileStream(SavePath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;

                string contentype = string.Empty;

                if (extension == "txt")
                {
                    contentype = "text/plain";
                }
                else if (extension == "docx" || extension == "doc")
                {
                    contentype = "Application/msword";
                }
                else if (extension == "xls" || extension == "xlsx")
                {
                    contentype = "Application/x-msexcel";
                }
                else if (extension == "pdf")
                {
                    contentype = "application/pdf";
                }
                else if (extension == "zip")
                {
                    contentype = "application/zip";
                }
                else if (extension == "jpeg")
                {
                    contentype = "application/jpeg";
                }
                else if (extension == "jpg")
                {
                    contentype = "application/jpg";
                }
                // 7️ Return file
                return File(memory, contentype, filename);
            }
            catch
            {
                return Json(new
                {
                    StatusCode = 500,
                    Message = "Unexpected error occurred."
                });
            }
        }

        

        [HttpGet]
        public JsonResult UpdateAdminClientPortalExetask(int EntityID)
        {
            DataSet ds = new DataSet();
            string SourceFolderPath = _Configuration["SourceFolderPath"].ToString();
            string DestinationFolderPath = _Configuration["DestinationFolderPath"];
            string logText = string.Empty;

            string LogFileName = string.Empty;
            string LogFilePath = _Configuration["ErrLogsPath"].ToString();
            string msg = string.Empty;
            try
            {
                int entityCount = 0, docCount = 0;

                ds = _pendingRequirementService.GetExeDocumentsDetails(EntityID);


                if (ds != null && ds.Tables.Count == 2)
                {
                    entityCount = ds.Tables[0].Rows.Count;
                    docCount = ds.Tables[1].Rows.Count;
                }


                if (!Directory.Exists(LogFilePath)) { Directory.CreateDirectory(LogFilePath); }

                //// Create file to maintain log for internal use
                LogFileName = "Log_" + DateTime.Now.ToString("yyyyMMdd") + "_" + DateTime.Now.Ticks + ".txt";

                // File.Create(Path.Combine(LogFilePath, LogFileName)).Dispose();


                System.IO.File.Create(GetPathAndFilenameClientupload(LogFileName, LogFilePath)).Dispose();



                logText = entityCount + " entities, " + docCount + " documents found"
                    + "\r\n=====================================================================\r\n";
                System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                logText = "";

                if (ds.Tables.Count > 0)
                {


                    logText = "SourceFolderPath:" + SourceFolderPath
                        + "\r\n=====================================================================\r\n";
                    System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                    logText = "";

                    if (Directory.Exists(SourceFolderPath))
                    {
                        logText = "Copy will start soon";
                        //+ "\r\n=====================================================================\r\n";
                        System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                        //logText = "";


                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {

                            int EntityId = Convert.ToInt32(ds.Tables[0].Rows[i]["EntityID"].ToString());
                            string intCaseID = ds.Tables[0].Rows[i]["intCaseID"].ToString() == null ? "" : ds.Tables[0].Rows[i]["intCaseID"].ToString();
                            string vcrUniqueID = ds.Tables[0].Rows[i]["vcrUniqueID"].ToString() == null ? "" : ds.Tables[0].Rows[i]["vcrUniqueID"].ToString();
                            string LegalName = ds.Tables[0].Rows[i]["LegalName"].ToString() == null ? "" : ds.Tables[0].Rows[i]["LegalName"].ToString();
                            string OutreachDueDate = ds.Tables[0].Rows[i]["OutreachDueDate"].ToString() == null ? "" : ds.Tables[0].Rows[i]["OutreachDueDate"].ToString();
                            string UserFullName = ds.Tables[0].Rows[i]["UserFullName"].ToString() == null ? "" : ds.Tables[0].Rows[i]["UserFullName"].ToString();
                            string Country = ds.Tables[0].Rows[i]["Country"].ToString() == null ? "" : ds.Tables[0].Rows[i]["Country"].ToString();


                            var filter = ds.Tables[1].AsEnumerable().ToList();
                            //Where(x => x.Field<int>("EntityID") == Convert.ToInt32(ds.Tables[0].Rows[i]["EntityID"].ToString())).ToList();

                            filter.ToList();

                            logText = "Copy will start soon for CaseID : " + intCaseID;
                            //        + "\r\n--------------------------------------------------------------------\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            //logText = "";

                            #region "Copy documents" 
                            for (int j = 0; j < filter.Count; j++)
                            {
                                string CaseID = filter[j]["intCaseID"].ToString();
                                string DocName = filter[j]["DocumentName"].ToString();

                                logText = "Copying file for : intCaseID- " + CaseID + " Doc Name- " + DocName + "\r\n";
                                System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                                //logText = "";

                                if (Directory.Exists(DestinationFolderPath))
                                {
                                    //// Create GCI folder to copy files
                                    string CopyFromDir = string.Empty;
                                    CopyFromDir = Path.Combine(SourceFolderPath, CaseID);
                                    string CopyToDirectory = Path.Combine(DestinationFolderPath, CaseID);

                                    if (!Directory.Exists(CopyToDirectory)) { Directory.CreateDirectory(CopyToDirectory); }

                                    if (System.IO.File.Exists(Path.Combine(CopyFromDir, DocName)))
                                    {
                                        System.IO.File.Copy(Path.Combine(CopyFromDir, DocName), Path.Combine(CopyToDirectory, DocName), true);
                                    }
                                }

                                logText = DocName + " File Copied" + "\r\n";
                                System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                                logText = "";

                            }
                            #endregion


                            ////Update data in admin
                            string APIresponse = UpdateAdminEntityStatus(EntityId);
                            logText = "Admin entity status updated for CaseID : " + EntityId + " APIResponse:" + APIresponse
                                + "\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            logText = "";


                            ////Update entity status in outreach
                            string Outreachresponse = _pendingRequirementService.UpdateOutreachEntityStatus(EntityId);

                            logText = "Outreach entity status updated for CaseID : " + intCaseID + " outreachresponse" + Outreachresponse
                                + "\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            logText = "";

                            // Send mail
                            SendMail(vcrUniqueID, LegalName, OutreachDueDate, UserFullName, Country);
                            logText = "Mail sent for CaseID : " + intCaseID
                                + "\r\n==============================================================================\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            logText = "";
                            msg = "Success";

                        }
                    }
                }
                //}
                return Json(msg);
            }
            catch (Exception ex)
            {
                string Rollback = _pendingRequirementService.RollbackOutreachEntityStatus(EntityID);

                logText = ex.ToString();
                System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                return Json(ex);
                //ExceptionLog("CopyDocuments:" + ex.Message + " - " + ex.InnerException);
            }
        }


        public string UpdateAdminEntityStatus(int EntityID)
        {
            string result = string.Empty;
            string apiUrl = _Configuration["ApiUrl"].ToString();
            // apiUrl = "http://localhost:56940/api/v1/";
            try
            {
                // Get data entity wise
                ComplainceManagerUpdate objadmin = new ComplainceManagerUpdate();

                objadmin = _pendingRequirementService.GetSubmittedRecord(EntityID);


                if (objadmin != null)
                {

                    using (var client = new HttpClient())
                    {
                        // Convert object into Json
                        string Token = GenerateJSONWebToken();
                        string inputJson = System.Text.Json.JsonSerializer.Serialize(objadmin);// JsonConvert.SerializeObject(objadmin);

                        HttpContent inputContent = new StringContent(inputJson, Encoding.UTF8, "application/json");
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + Token);
                        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                        HttpResponseMessage response = client.PostAsync(apiUrl + "Outreach/ComplainceManagerUpdate", inputContent).Result;


                        if (response.IsSuccessStatusCode)
                        {
                            ComplainceManagerOutput r = System.Text.Json.JsonSerializer.Deserialize(response.Content.ReadAsStringAsync().Result, typeof(ComplainceManagerOutput)) as ComplainceManagerOutput;
                            // ComplainceManagerOutput r = Newtonsoft.Json.JsonSerializer.Deserialize(response.Content.ReadAsStringAsync().Result,
                            //typeof(ComplainceManagerOutput)) as ComplainceManagerOutput;

                            if (r.errormsg != "")
                            {
                                result = r.result;
                            }
                            else
                            {
                                result = r.errormsg;
                            }
                        }
                        else if (response.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            result = "Authorization failed.";
                        }
                        else
                        {
                            try
                            {
                                JObject json2 = JObject.Parse(response.Content.ReadAsStringAsync().Result.ToString());

                                result = json2["Message"].ToString();
                            }
                            catch
                            {
                                result = "Cannot connect to API";
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                //ExceptionLog("UpdateAdminEntityStatus: " + ex.Message + " - " + ex.InnerException);
            }
            return result;
        }
        public string GenerateJSONWebToken()
        {
            string SecretKey = string.Empty;
            string Audience = string.Empty;
            DataSet SK = _pendingRequirementService.GetSecretKey();
            if (SK.Tables.Count > 0)
            {
                SecretKey = SK.Tables[0].Rows[0]["SecretKey"].ToString();
                Audience = SK.Tables[0].Rows[0]["Audience"].ToString();
            }
            //
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            IdentityModelEventSource.ShowPII = true;

            var claims = new[] {
            //new Claim(JwtRegisteredClaimNames.Sub,  HttpContext.Current.Session["TokenEmail"].ToString() ),
            //new Claim("Emailinfo", HttpContext.Current.Session["TokenEmail"].ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };


            var token = new JwtSecurityToken(_Configuration["JwtSecurityTokenIssuer"].ToString(),
               Audience,
                claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        protected void SendMail(string vcrUniqueID, string LegalName, string OutreachDueDate, string UserFullName, string strCountry)
        {
            try
            {
                string strEmailRecipientFrom = _Configuration["myConfiguration:EmailFromRecipient"].ToString();
                string strEmailRecipientTo = _Configuration["myConfiguration:EmailRecipientTo"].ToString();
                string strEmailccRecipient = _Configuration["myConfiguration:EmailccRecipient"].ToString();


                if (!string.IsNullOrWhiteSpace(strEmailRecipientTo))
                {

                    string AppUrl = Convert.ToString(_Configuration["myConfiguration:AppUrl"].ToString());
                    string BannerImgPath = Convert.ToString(_Configuration["BannerImgPath"]);
                    string FooterImhPath = Convert.ToString(_Configuration["FooterImhPath"]);

                    #region old mail body
                    //string strBody = "<html><head><meta charset='utf-8'><title>M&G</title>"
                    //    + "<style>body{ padding: 0; margin: 0;box-sizing: border-box;font-family: Arial, sans-serif;line-height: 20px;color: #404040;font-size: 13px;}</style> "
                    //    + "</head><body style='text-align: center; background: #fbfbfb;'>"
                    //    + "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td height='30'>&nbsp;</td></tr>"
                    //    + "<tr><td align='center'><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin: auto; border-left: 1px solid #ededed; border-right: 1px solid #ededed;' >"
                    //    + "<tbody><tr bgcolor='#045661'><td colspan='3' style='height: 13px; line-height: 10px;'>&nbsp;</td></tr>"
                    //    + "<tr style='background: #fff;'><td width='5%' style='border: none; padding: 20px 0;'>&nbsp;</td>"
                    //    + "<td width='90%' style='border: none; padding: 20px 0;'><a href='' target='_blank'><img src='"
                    //    + BannerImgPath + "' width='auto' height='60' alt='M&G Logo'/></a></td>"
                    //    + "<td width='5%' style='padding: 20px 0;'>&nbsp;</td></tr><tr style='background: #fff;'><td style='border: none;'>&nbsp;</td>"
                    //    + "<td style='border: none; text-align: left; font-size: 14px; color: #045661; font-weight: bold;'>Compliance Manager Team,"
                    //    + "<p>&nbsp;</p></td><td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td>"
                    //    + "<td style='text-align: left;'><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>Response received from <strong>"
                    //    + UserFullName + "</strong> on below Entity</p><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>Please review and perform due diligence on Compliance Manager.</p></td>"
                    //    + "<td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td><td>&nbsp;</td><td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td>"
                    //    + "<td align='left'><table width='100%' border='0' cellpadding='0' cellspacing='0' align='center' bgcolor='#e6fdff' style='margin: 0 auto; border-top: 1px solid #045661; border-bottom: 1px solid #045661;'>"
                    //    + "<tbody><tr valign='middle'><td width='5%' height='35'>&nbsp;</td><td style='font-size: 13px; color: #045661; padding: 10px 10px 3px 10px;'>Entity</td>"
                    //    + "<td style='font-size: 13px; color: #045661; padding: 10px 10px 3px 10px;'>Legal Name</td><td style='font-size: 13px; color: #045661; padding: 10px 10px 3px 10px;'>Outreach Due Date</td>"
                    //    + "<td width='5%'>&nbsp;</td></tr><tr valign='middle'><td width='5%' height='35'>&nbsp;</td><td style='font-size: 13px; color: #045661; padding: 3px 10px 10px 10px; font-weight: bold'>"
                    //    + CSID
                    //    + "</td><td style='font-size: 13px; color: #045661; padding: 3px 10px 10px 10px; font-weight: bold'>"
                    //    + LegalName + "</td><td style='font-size: 13px; color: #045661; padding: 3px 10px 10px 10px; font-weight: bold'>"
                    //    + OutreachDueDate
                    //    + "</td><td width='5%'>&nbsp;</td></tr></tbody></table><p>&nbsp;</p></td><td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td><td><p>&nbsp;</p>"
                    //    + "<p style='font-size: 13px; color: #2F3338; line-height: 20px;'>To complete review on the Outreach response received for the Entity:</p></td>"
                    //    + "<td>&nbsp;</td></tr><tr style='background: #fff;' valign='middle'><td>&nbsp;</td><td><p>&nbsp;</p><table width='150' border='0' cellspacing='0' cellpadding='0'><tr height='40' style='background: #045661;'>"
                    //    + "<td style='padding: 10px 20px; text-align: center;'><a href='" + AppUrl + "' target='_blank' style='font-size: 15px; color: #fff; text-decoration: none;'>Click Here</a></td>"
                    //    + "</tr></table></td><td>&nbsp;</td></tr><tr style='background: #fff;'><td>&nbsp;</td><td><table width='100%' border='0' cellspacing='0' cellpadding='0'><tr valign='bottom'>"
                    //    + "<td valign='middle'><p style='font-size: 13px; color: #2F3338; line-height: 20px;'></p>"
                    //    + "<p>&nbsp;</p><p style='font-size: 13px; color: #2F3338; line-height: 20px;'>This is auto generated email from<br>"
                    //    + "<strong> Client Compliance Manager</strong></p></td><td align='center' valign='bottom'><img src='"
                    //    + FooterImhPath
                    //    + "' alt='footer' width='250' height='auto'></td>"
                    //    + "</tr></table></td><td>&nbsp;</td></tr><tr bgcolor='#045661'><td colspan='3' style='height: 13px; line-height: 10px;'>&nbsp;</td>"
                    //    + "</tr></tbody></table></td></tr><tr><td height='30'>&nbsp;</td></tr></table></body></html>";
                    #endregion
                    #region Email formatted body
                    StringBuilder emailBody = new StringBuilder();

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
                    emailBody.AppendLine("    color: #656565;");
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
                    emailBody.AppendLine("    <td align='center'><table width='700' border='0' cellspacing='0' cellpadding='0' style='margin:0 auto; border-collapse: collapse; border: 1px solid #dedede;'>");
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
                    emailBody.AppendLine("            <td colspan='3' style='padding-bottom: 10px;' > <p style='color: #525252;'> Dear <b>Team,</b> </p></td>");
                    emailBody.AppendLine("            <td width='6%'  style='padding-bottom: 10px;'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("            <td colspan='3' ><p style='color: #6a6a6a; margin-bottom: 15px;'>The Client has submitted the required documents, Please review and perform the required due deligence:</p></td>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td colspan='5' height='20'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("            <td colspan='3'  align='center' style='border: none;'><table width='100%' border='0' cellspacing='0' cellpadding='0' style='border-top:  1px solid #6ba0a3; border-bottom: 1px solid #6ba0a3; background: #f9fafc; border-collapse: collapse;'  >");
                    emailBody.AppendLine("                <tbody>");
                    emailBody.AppendLine("                  <tr valign='top'>");
                    emailBody.AppendLine("                    <td width='20%' style='padding:10px 10px; color: #767676;' > Entity ID</td>");
                    emailBody.AppendLine("                    <td width='26%' style='padding:10px 10px; color: #767676;'><p style='color: #005c61; font-weight: bold;'>" + vcrUniqueID + "</p></td>");
                    emailBody.AppendLine("                    <td width='2%' >&nbsp;</td>");
                    emailBody.AppendLine("                    <td width='27%' style='padding:10px 10px; color: #767676;'> Country </td>");
                    emailBody.AppendLine("                    <td width='25%' style='padding:10px 10px; color: #767676;'><p style='color: #005c61; font-weight: bold;'>" + strCountry + "</p></td>");
                    emailBody.AppendLine("                  </tr>");
                    emailBody.AppendLine("                  <tr valign='top'>");
                    emailBody.AppendLine("                    <td style='padding:10px 10px; color: #767676;'> Entity Name </td>");
                    emailBody.AppendLine("                    <td style='padding:10px 10px; color: #767676;'><p style='color: #005c61; font-weight: bold;'>" + LegalName + " </p></td>");
                    emailBody.AppendLine("                    <td >&nbsp;</td>");
                    emailBody.AppendLine("                    <td style='padding:10px 10px; color: #767676;'>  </td>");
                    emailBody.AppendLine("                    <td style='padding:10px 10px; color: #767676;'><p style='color: #005c61; font-weight: bold;'>" + "" + "</p></td>");
                    emailBody.AppendLine("                  </tr>");
                    emailBody.AppendLine("                </tbody>");
                    emailBody.AppendLine("              </table></td>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td colspan='5' height='25'>&nbsp;</td>");
                    emailBody.AppendLine("          </tr>");
                    emailBody.AppendLine("          <tr>");
                    emailBody.AppendLine("            <td width='6%'>&nbsp;</td>");
                    emailBody.AppendLine("            <td colspan='3'><p style='text-align:left; padding-bottom:5px; color: #797979;'>Kind Regards, <br>");
                    emailBody.AppendLine("                <b style='color: #5f5f5f;'>Compliance Manager Team</b></p></td>");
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
                    #endregion
                    bool strOutput;
                    string strSubject = "Client Outreach Response received for Entity- " + vcrUniqueID;

                    //string aa = strBody;


                    if (_EmailService.SendMail(string.Empty, strEmailRecipientFrom, strEmailRecipientTo, strEmailccRecipient, strSubject, strBody))
                        strOutput = true;
                    else
                        strOutput = false;

                }

            }
            catch (Exception ex)
            {
                //ExceptionLog("SendMail: " + ex.Message + " - " + ex.InnerException);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RenderRequirementPartial([FromBody] PendingRequirementDataList model )
        {
                     
             ViewData["MasterValues"] = model.RequirementMaster.MasterValues;
            
            return PartialView(
                "~/Views/PendingRequirements/_Requirement_Combined.cshtml",
                model
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteMultiAttributeRow(int rowID,int EntityID ,int isDummyRefrence,int intReqTransID)
        {
            var result = string.Empty;
             result = _pendingRequirementService.DeleteMultiAttributeRow(rowID, EntityID, isDummyRefrence, intReqTransID);
            result = "Success";
            return new JsonResult(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ValidateRequirementEvidence(int intCaseID)
        {
           ValidationErrorMsz result=new ValidationErrorMsz();
           result = _pendingRequirementService.ValidateRequirementEvidence(intCaseID);          
           return new JsonResult(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ShowDetailsByRow(int intCaseID, string vcrUniqueID, int intSectionID, bool isAddNewParty, int rowno = 0, int intAutomationRowNum = 0, int intRequirementTransID = 0 )
              {
            try
            {
                ShowPartyDetails obj = new ShowPartyDetails();
                List<ShowPartyDetails> objShowParty = new List<ShowPartyDetails>();
               
                //HttpContext.Session.SetString("UniqueID", vcrUniqueID);
                ViewData["intCaseID"] = intCaseID;
                ViewData["UniqueID"] = vcrUniqueID;
                string vcrRequirementTransID = string.Empty;
                List<MasterValues> lstMastervalues = _pendingRequirementService.GetallMasterValues();
                ViewData["MasterValues"] = lstMastervalues;
                if (rowno != 0)
                {
                    HttpContext.Session.SetInt32("RowID" , rowno);
                    objShowParty = _pendingRequirementService.GetShowPartyDetails(intCaseID, vcrUniqueID, isAddNewParty, false, intRequirementTransID, rowno,0);
                    obj.objShowPartyDetails = objShowParty;
                }               
                else
                {
                    objShowParty = _pendingRequirementService.GetShowPartyDetails(intCaseID, vcrUniqueID, isAddNewParty, false, intRequirementTransID, rowno,1);
                    obj.objShowPartyDetails = objShowParty;
                }
                return PartialView("~/Views/PendingRequirements/_ShowPartyDetails.cshtml", obj);
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Dynamic", "ShowDetailsByRow");
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       public JsonResult SavePartyPopupData( int EntityID , SaveCaptureData[] objsave,int intRowNo, int IsDummyReference)
        {
            try
            {

                var result = string.Empty;
                int userid = (int)HttpContext.Session.GetInt32("UserId");
               
                 result = _pendingRequirementService.SavePartyPopupData(objsave, userid, EntityID, intRowNo,  IsDummyReference);

                 return new JsonResult(result);
              
              
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Dynamic", "ShowDetailsByRow");
                throw;
            }
        }

        [HttpGet]
        public JsonResult GetAcknowledgement(int entityId)
        {
            try
            {
                var ds = _pendingRequirementService.GetAcknowledgement(entityId);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    // Use column index to avoid column name mismatch with SP aliases
                    string ackDate = "";
                    var rawDate = row.Table.Columns.Count > 0 ? row[0] : DBNull.Value;
                    if (rawDate != DBNull.Value && rawDate != null)
                    {
                        if (DateTime.TryParse(rawDate.ToString(), out DateTime dt))
                            ackDate = dt.ToString("dd-MMM-yyyy");
                        else
                            ackDate = rawDate.ToString();
                    }
                    string ackName  = row.Table.Columns.Count > 1 ? row[1]?.ToString() ?? "" : "";
                    string ackTitle = row.Table.Columns.Count > 2 ? row[2]?.ToString() ?? "" : "";
                    return new JsonResult(new
                    {
                        success = true,
                        ackDate = ackDate,
                        ackName = ackName,
                        ackTitle = ackTitle
                    });
                }
                return new JsonResult(new { success = true, ackDate = "", ackName = "", ackTitle = "" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveAcknowledgement(int entityId, string ackDate, string ackName, string ackTitle)
        {
            try
            {
                var result = _pendingRequirementService.SaveAcknowledgement(entityId, ackDate, ackName, ackTitle);
                return new JsonResult(new { success = result == "Success", message = result });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }


[HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SendForSignature(int entityId, int intCaseID)
        {
            try
            {
                // If DocuSign is not applicable per configuration, reject the request
                var isDocuSign = _Configuration["myConfiguration:IsDocuSignApplicable"] ?? "yes";
                if (!string.Equals(isDocuSign, "yes", StringComparison.OrdinalIgnoreCase))
                    return new JsonResult(new { success = false, message = "DocuSign not applicable." });

                if (HttpContext.Session.GetInt32("UserId") is null)
                    return new JsonResult(new { success = false, message = "Session expired." });

                int userid = (int)HttpContext.Session.GetInt32("UserId");

                string signerEmail = HttpContext.Session.GetString("EmailID") ?? "";
                if (string.IsNullOrWhiteSpace(signerEmail))
                    return new JsonResult(new { success = false, message = "Signer email not found in session." });
                // Get entity data
                var data = _pendingRequirementService.PendingRequirementDataList(userid, intCaseID, entityId, forPreview: true);
                string clientName  = data?.LegalName ?? "Client";
                // TEMP TEST — hardcoded signer email
                //string signerEmail = "shital.kadam@eclerx.com";

                //var data      = _pendingRequirementService.PendingRequirementDataList(userid, intCaseID, entityId, forPreview: true);
                //string clientName = data?.LegalName ?? "Client";

                // Load acknowledgement fields saved in DB
                string ackDate = "", ackName = "", ackTitle = "";
                var ackDs = _pendingRequirementService.GetAcknowledgement(entityId);
                if (ackDs?.Tables.Count > 0 && ackDs.Tables[0].Rows.Count > 0)
                {
                    var row = ackDs.Tables[0].Rows[0];
                    var rawDate = row.Table.Columns.Count > 0 ? row[0] : DBNull.Value;
                    if (rawDate != DBNull.Value && rawDate != null)
                        ackDate = DateTime.TryParse(rawDate.ToString(), out DateTime dt) ? dt.ToString("dd-MMM-yyyy") : rawDate.ToString();
                    ackName  = row.Table.Columns.Count > 1 ? row[1]?.ToString() ?? "" : "";
                    ackTitle = row.Table.Columns.Count > 2 ? row[2]?.ToString() ?? "" : "";
                }

                byte[] pdfBytes = BuildDocumentPdfBytes(data, isReviewDocument: true, ackDate: ackDate, ackName: ackName, ackTitle: ackTitle, addDocuSignAnchors: true);

                string emailSubject = $"{data.LegalName} - Document Requires Your Signature";
                string emailBlurb   = $"Entity Name: {data.LegalName}\n\nPlease review and sign the attached document at your earliest convenience.\n\nRegards,\nEclerx Support Team";

                string envelopeId = _docuSignService.SendEnvelope(signerEmail, clientName, emailSubject, emailBlurb, pdfBytes);

                // Save envelopeId to DB so webhook handler can link callback back to this entity/case
                _pendingRequirementService.SaveEnvelopeId(entityId, intCaseID, envelopeId, signerEmail, userid);

                return new JsonResult(new { success = true, envelopeId });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GetDocuSignStatus(int entityId)
        {
            try
            {
                string status = _pendingRequirementService.GetDocuSignStatus(entityId);
                return new JsonResult(new { success = true, status });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, status = "", message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PreviewDocument(PreviewDocumentRequest model)
        {
            try
            {
                if (HttpContext.Session.GetInt32("UserId") is null)
                    return RedirectToAction("Index", "Login");

                int userid = (int)HttpContext.Session.GetInt32("UserId");
                var data = _pendingRequirementService.PendingRequirementDataList(userid, model.intCaseID, model.entityId, forPreview: true);

                byte[] bytes = BuildDocumentPdfBytes(data, model.isReviewDocument, model.ackDate, model.ackName, model.ackTitle);

                string entityName = string.Concat((data.LegalName ?? "Document").Split(System.IO.Path.GetInvalidFileNameChars()));
                string fileName = $"{entityName}_{DateTime.Now:yyyyMMdd_HHmmss}_{DateTime.Now.Ticks}.pdf";

                if (model.isReviewDocument)
                {
                    Response.Headers["Content-Disposition"] = $"inline; filename=\"{fileName}\"";
                    return File(bytes, "application/pdf");
                }
                return File(bytes, "application/pdf", fileName);

            }
            catch (Exception ex)
            {
                return Content("Error generating preview: " + ex.Message);
            }
        }
        
        public ActionResult ReviewDocument(int intCaseID, int entityId)
        {
            try
            {
                var model = new ReviewDocumentVM();

                int userid = (int)HttpContext.Session.GetInt32("UserId");

                var data = _pendingRequirementService.PendingRequirementDataList(userid, intCaseID, entityId, forPreview: true);

                model.EntityName = data.LegalName;
                model.intCaseID  = intCaseID;
                model.entityId   = entityId;
                return PartialView("~/Views/PendingRequirements/_ReviewDocument.cshtml", model);
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Dynamic", "ShowDetailsByRow");
                throw;
            }
        }

    // ─── PDF document builder ─────────────────────────────────────────────────

        /// <summary>
        /// Generates the review/preview document PDF bytes.
        /// When addDocuSignAnchors = true, invisible /sn1/ and /dt1/ anchor strings
        /// are embedded in the signature section so DocuSign can place signature tabs.
        /// </summary>
        private byte[] BuildDocumentPdfBytes(
            PendingRequirementDataList data,
            bool isReviewDocument,
            string ackDate = "",
            string ackName = "",
            string ackTitle = "",
            bool addDocuSignAnchors = false)
        {
            string Reference = _Configuration["OurReference"]?.ToString() ?? "";
            var allMasterValues = data.RequirementMaster?.MasterValues ?? new List<MasterValues>();

            string GetDisplayValue(AttributeControls attr)
            {
                string raw = !string.IsNullOrEmpty(attr.strUpdatedValue) ? attr.strUpdatedValue : (attr.strPresentValue ?? "");
                if (!string.IsNullOrEmpty(raw) && int.TryParse(raw, out int masterID))
                {
                    var master = (attr.lstMaster != null && attr.lstMaster.Count > 0)
                        ? attr.lstMaster.FirstOrDefault(m => m.ID == masterID)
                        : null;
                    if (master == null)
                        master = allMasterValues.FirstOrDefault(m => m.ID == masterID && m.ParentAttributeID == (attr.intAttributeID ?? 0));
                    if (master == null)
                        master = allMasterValues.FirstOrDefault(m => m.ID == masterID);
                    if (master != null) return master.Values ?? raw;
                }
                return raw;
            }

            var body = new StringBuilder();
            body.Append("<!DOCTYPE html><html><head><meta charset=\"utf-8\"/><style type=\"text/css\">");
            body.Append("body{font-family:Arial,Helvetica,sans-serif;font-size:10px;color:#222;padding:15px 20px;margin:0;}");
            body.Append("table{border-collapse:collapse;width:100%;}");
            body.Append("td{padding:4px 8px;vertical-align:top;}");
            body.Append(".section-title{font-size:11px;font-weight:bold;color:#000;margin:16px 0 5px 0;padding-bottom:3px;border-bottom:2px solid #333;}");
            body.Append(".lbl{font-size:9px;color:#555;}");
            body.Append(".val{font-size:10px;color:#111;}");
            body.Append(".th{background:#efefef;font-weight:bold;font-size:9px;border:1px solid #ccc;padding:4px 6px;}");
            body.Append(".td{border:1px solid #ddd;font-size:10px;padding:4px 6px;}");
            body.Append(".status-lbl{font-weight:bold;font-size:10px;color:#333;margin:8px 0 3px 0;border-left:3px solid #555;padding-left:6px;}");
            body.Append(".divider{border:none;border-top:1px solid #ddd;margin:10px 0;}");
            body.Append("</style></head><body>");

            // Logo: resolve physical path from session URL; fallback to generated gray circle
            string logoImgTag = "";
            string circleTmpPath = null;
            string clientLogoUrl = HttpContext.Session.GetString("ClientLogo") ?? "";
            if (!string.IsNullOrEmpty(clientLogoUrl))
            {
                string logoFileName = System.IO.Path.GetFileName(new Uri(clientLogoUrl).LocalPath);
                string logoPhysical = System.IO.Path.Combine(_environment.WebRootPath, "images", logoFileName);
                if (System.IO.File.Exists(logoPhysical))
                {
                    string logoFileUrl = "file:///" + logoPhysical.Replace('\\', '/');
                    logoImgTag = "<img src=\"" + logoFileUrl + "\" width=\"60\" height=\"60\"/>";
                }
            }
            if (string.IsNullOrEmpty(logoImgTag))
            {
                circleTmpPath = CreateCirclePngTempFile(60);
                string circleFileUrl = "file:///" + circleTmpPath.Replace('\\', '/');
                logoImgTag = "<img src=\"" + circleFileUrl + "\" width=\"60\" height=\"60\"/>";
            }

            // Page header — logo top-right, entity info left
            body.Append("<table style=\"margin-bottom:10px;\"><tr>");
            body.Append("<td style=\"width:80%;vertical-align:middle;\">");
            body.Append("<span style=\"font-size:9px;color:#888;\">" + System.Net.WebUtility.HtmlEncode(Reference) + "</span><br/>");
            body.Append("<strong style=\"font-size:14px;color:#111;\">" + System.Net.WebUtility.HtmlEncode(data.LegalName ?? "") + "</strong><br/>");
            body.Append("<span style=\"font-size:9px;color:#666;\">" + System.Net.WebUtility.HtmlEncode(data.vcrUniqueID ?? "") + "</span>");
            body.Append("</td>");
            body.Append("<td style=\"width:20%;text-align:right;vertical-align:top;\">" + logoImgTag + "</td>");
            body.Append("</tr></table>");
            body.Append("<hr style=\"border:none;border-top:2px solid #333;margin-bottom:4px;\"/>");
            body.Append("<hr style=\"border:none;border-top:1px solid #aaa;margin-bottom:12px;\"/>");

            if (data.PendingRequirementList != null && data.RequirementMaster?.listAttribute != null)
            {
                foreach (var req in data.PendingRequirementList)
                {
                    var allAttrs = data.RequirementMaster.listAttribute
                        .Where(a => (a.intCaseRequirementTransID == req.CaseRequirementID || a.intCaseRequirementTransID == req.CasePendingRequirementID)
                                 && !string.Equals(a.VcrFieldCaption?.Trim(), "Alternate Unique ID", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (!allAttrs.Any()) continue;

                    var headerAttrs = allAttrs.Where(a => a.isHeader).ToList();
                    var dataAttrs   = allAttrs.Where(a => !a.isHeader).ToList();

                    if (!dataAttrs.Any()) continue;

                    body.Append("<p class=\"section-title\">" + System.Net.WebUtility.HtmlEncode(req.RequirementName) + "</p>");

                    bool isMultiple = dataAttrs.Any(a => a.bitMultiple == true);

                    if (isMultiple && headerAttrs.Any())
                    {
                        var distinctCols = dataAttrs
                            .GroupBy(a => a.intAttributeID ?? 0)
                            .Select(g => new { AttributeID = g.Key, Caption = g.First().VcrFieldCaption?.Trim() ?? "" })
                            .Where(c => !string.IsNullOrEmpty(c.Caption))
                            .OrderBy(c => c.AttributeID)
                            .ToList();

                        var rowGroups = dataAttrs.GroupBy(a => a.RowID).OrderBy(g => g.Key).ToList();

                        body.Append("<table><tr>");
                        foreach (var col in distinctCols)
                            body.Append("<td class=\"th\">" + System.Net.WebUtility.HtmlEncode(col.Caption) + "</td>");
                        body.Append("<td class=\"th\">Action</td></tr>");

                        foreach (var rowGroup in rowGroups)
                        {
                            body.Append("<tr>");
                            foreach (var col in distinctCols)
                            {
                                var candidates = rowGroup.Where(a => a.intAttributeID == col.AttributeID).ToList();
                                var bestMatch = candidates.FirstOrDefault(a => !string.IsNullOrEmpty(a.strUpdatedValue))
                                             ?? candidates.FirstOrDefault(a => !string.IsNullOrEmpty(a.strPresentValue))
                                             ?? candidates.FirstOrDefault();
                                string cellVal = bestMatch != null ? GetDisplayValue(bestMatch) : "";
                                body.Append("<td class=\"td\">" + System.Net.WebUtility.HtmlEncode(cellVal) + "</td>");
                            }
                            int actionStatus = rowGroup.Max(a => a.intActionstatus);
                            string actionText = actionStatus == 1 ? "Added" : actionStatus == 2 ? "Edited" : actionStatus == 3 ? "Deleted" : "";
                            body.Append("<td class=\"td\">" + actionText + "</td></tr>");
                        }
                        body.Append("</table>");
                    }
                    else if (isMultiple)
                    {
                        var rowGroups   = dataAttrs.GroupBy(a => a.RowID).OrderBy(g => g.Key).ToList();
                        var statusOrder  = new[] { 1, 2, 3, 0 };
                        var statusLabels = new Dictionary<int, string> { { 1, "Added" }, { 2, "Edited" }, { 3, "Deleted" }, { 0, "" } };

                        foreach (var statusCode in statusOrder)
                        {
                            var partiesInStatus = rowGroups.Where(g => g.Max(a => a.intActionstatus) == statusCode).ToList();
                            if (!partiesInStatus.Any()) continue;

                            if (statusLabels[statusCode] != "")
                                body.Append("<p class=\"status-lbl\">" + statusLabels[statusCode] + "</p>");

                            foreach (var rowGroup in partiesInStatus)
                            {
                                var deduped = rowGroup
                                    .GroupBy(a => a.VcrFieldCaption?.Trim() ?? "")
                                    .Select(g => g.FirstOrDefault(a => !string.IsNullOrEmpty(a.strUpdatedValue))
                                               ?? g.FirstOrDefault(a => !string.IsNullOrEmpty(a.strPresentValue))
                                               ?? g.First())
                                    .Where(a => a != null)
                                    .ToList();
                                int colsPerRow = 4;
                                body.Append("<table style=\"margin-bottom:8px;\">");
                                for (int i = 0; i < deduped.Count; i += colsPerRow)
                                {
                                    int take = Math.Min(colsPerRow, deduped.Count - i);
                                    body.Append("<tr>");
                                    for (int j = i; j < i + take; j++)
                                        body.Append("<td style=\"width:25%;\" class=\"lbl\">" + System.Net.WebUtility.HtmlEncode(deduped[j].VcrFieldCaption ?? "") + "</td>");
                                    body.Append("</tr><tr>");
                                    for (int j = i; j < i + take; j++)
                                    {
                                        string cellVal = GetDisplayValue(deduped[j]);
                                        body.Append("<td class=\"val\">" + System.Net.WebUtility.HtmlEncode(cellVal) + "</td>");
                                    }
                                    body.Append("</tr><tr><td colspan=\"4\" style=\"height:4px;\"></td></tr>");
                                }
                                body.Append("</table>");
                            }
                        }
                    }
                    else
                    {
                        var genericCaptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Updated Value", "Present Value" };
                        var realLabels = allAttrs
                            .Where(a => !string.IsNullOrEmpty(a.VcrFieldCaption?.Trim()) && !genericCaptions.Contains(a.VcrFieldCaption.Trim()))
                            .GroupBy(a => a.intAttributeID ?? 0)
                            .Select(g => g.First())
                            .ToList();

                        int colsPerRow = 4;
                        body.Append("<table>");
                        for (int i = 0; i < realLabels.Count; i += colsPerRow)
                        {
                            int take = Math.Min(colsPerRow, realLabels.Count - i);
                            body.Append("<tr>");
                            for (int j = i; j < i + take; j++)
                                body.Append("<td style=\"width:25%;\" class=\"lbl\">" + System.Net.WebUtility.HtmlEncode(realLabels[j].VcrFieldCaption.Trim()) + "</td>");
                            body.Append("</tr><tr>");
                            for (int j = i; j < i + take; j++)
                            {
                                var candidates = dataAttrs.Where(d => d.intAttributeID == realLabels[j].intAttributeID).ToList();
                                var best = candidates.FirstOrDefault(d => !string.IsNullOrEmpty(d.strUpdatedValue))
                                        ?? candidates.FirstOrDefault(d => !string.IsNullOrEmpty(d.strPresentValue))
                                        ?? candidates.FirstOrDefault()
                                        ?? realLabels[j];
                                string cellVal = GetDisplayValue(best);
                                body.Append("<td class=\"val\">" + System.Net.WebUtility.HtmlEncode(cellVal) + "</td>");
                            }
                            body.Append("</tr><tr><td colspan=\"4\" style=\"height:6px;\"></td></tr>");
                        }
                        body.Append("</table>");
                    }

                    body.Append("<hr class=\"divider\"/>");
                }
            }

            // Signature section
            body.Append("<p class=\"section-title\">Section III. Client Acknowledgement and Signature</p>");
            body.Append("<p style=\"font-size:9px;color:#444;margin-bottom:8px;\">");
            body.Append("I hereby certify, to the best of my knowledge, that the information provided above is complete and correct. ");
            body.Append("I agree to notify Baird of any change to the information above during the term of Baird's engagement hereunder. ");
            body.Append("I understand the information provided on this form will remain on record until replaced with updated information.");
            body.Append("</p>");

            // Signature table — signature box left (rowspan), Name/Date/Title stacked right
            body.Append("<table style=\"border-collapse:collapse;margin-top:6px;\">");

            body.Append("<tr>");
            body.Append("<td rowspan=\"3\" style=\"width:40%;border:1px solid #bbb;padding:4px 8px;vertical-align:top;\">");
            body.Append("<span style=\"font-size:8px;color:#333;\">Signature</span>");
            if (addDocuSignAnchors)
                body.Append("<br/><br/><br/><br/><span style=\"color:#ffffff;font-size:1px;\">/sn1/</span>");
            body.Append("</td>");
            body.Append("<td style=\"width:60%;border:1px solid #bbb;padding:6px 8px;vertical-align:middle;\">");
            body.Append("<span style=\"font-size:10px;color:#333;\"><b>Title:</b> " + System.Net.WebUtility.HtmlEncode(ackTitle) + "</span>");
            body.Append("</td></tr>");

            body.Append("<tr><td style=\"border:1px solid #bbb;padding:6px 8px;vertical-align:middle;\">");
            body.Append("<span style=\"font-size:10px;color:#333;\"><b>Name:</b> " + System.Net.WebUtility.HtmlEncode(ackName) + "</span>");
            body.Append("</td></tr>");

            body.Append("<tr><td style=\"border:1px solid #bbb;padding:6px 8px;vertical-align:middle;\">");
            body.Append("<span style=\"font-size:10px;color:#333;\"><b>Date:</b> " + System.Net.WebUtility.HtmlEncode(ackDate) + "</span>");
            body.Append("</td></tr>");

            body.Append("</table>");

            body.Append("</body></html>");

            byte[] bytes;
            using (var stream = new MemoryStream())
            {
                StringReader sr = new StringReader(body.ToString());
                iTextSharp.text.Document pdfDoc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 30f, 30f, 30f, 30f);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();
                XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);
                pdfDoc.Close();
                bytes = stream.ToArray();
            }

            if (circleTmpPath != null)
                try { System.IO.File.Delete(circleTmpPath); } catch { }

            return bytes;
        }

    // ─── PNG circle helpers ───────────────────────────────────────────────────

    /// <summary>
    /// Generates a grayscale PNG of a gray circle on a white background.
    /// Returns the file path of the temp PNG (caller must delete after use).
    /// </summary>
    private static string CreateCirclePngTempFile(int size = 80)
    {
        byte bg = 255, fg = 224; // white background, light-gray circle
        float r = size / 2f - 1f, cx = size / 2f, cy = size / 2f;

        // Build raw scanline data: 1 filter byte (0 = None) + size gray pixels per row
        var raw = new byte[size * (size + 1)];
        for (int y = 0; y < size; y++)
        {
            raw[y * (size + 1)] = 0;
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx + .5f, dy = y - cy + .5f;
                raw[y * (size + 1) + 1 + x] = (dx * dx + dy * dy <= r * r) ? fg : bg;
            }
        }

        // Zlib-compress (deflate + zlib wrapper)
        using var comp = new MemoryStream();
        comp.WriteByte(0x78); comp.WriteByte(0x9C); // zlib header
        using (var def = new System.IO.Compression.DeflateStream(comp, System.IO.Compression.CompressionMode.Compress, true))
            def.Write(raw, 0, raw.Length);
        // Adler-32 checksum
        uint s1 = 1, s2 = 0;
        foreach (var b in raw) { s1 = (s1 + b) % 65521u; s2 = (s2 + s1) % 65521u; }
        uint adler = (s2 << 16) | s1;
        comp.WriteByte((byte)(adler >> 24)); comp.WriteByte((byte)(adler >> 16));
        comp.WriteByte((byte)(adler >> 8));  comp.WriteByte((byte)adler);
        var idat = comp.ToArray();

        // Assemble PNG file
        using var png = new MemoryStream();
        png.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8); // PNG signature
        WritePngChunk(png, "IHDR", new byte[]
        {
            (byte)(size >> 24), (byte)(size >> 16), (byte)(size >> 8), (byte)size, // width
            (byte)(size >> 24), (byte)(size >> 16), (byte)(size >> 8), (byte)size, // height
            8, 0, 0, 0, 0 // 8-bit, grayscale, no compression/filter/interlace special
        });
        WritePngChunk(png, "IDAT", idat);
        WritePngChunk(png, "IEND", Array.Empty<byte>());

        var tmpPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"logo_{DateTime.Now.Ticks}.png");
        System.IO.File.WriteAllBytes(tmpPath, png.ToArray());
        return tmpPath;
    }

    private static void WritePngChunk(MemoryStream ms, string type, byte[] data)
    {
        var t = System.Text.Encoding.ASCII.GetBytes(type);
        ms.Write(new byte[] { (byte)(data.Length >> 24), (byte)(data.Length >> 16), (byte)(data.Length >> 8), (byte)data.Length }, 0, 4);
        ms.Write(t, 0, 4);
        ms.Write(data, 0, data.Length);
        uint crc = 0xFFFFFFFF;
        foreach (var b in t)    { crc = _crc32Tab[(crc ^ b) & 0xFF] ^ (crc >> 8); }
        foreach (var b in data) { crc = _crc32Tab[(crc ^ b) & 0xFF] ^ (crc >> 8); }
        crc ^= 0xFFFFFFFF;
        ms.Write(new byte[] { (byte)(crc >> 24), (byte)(crc >> 16), (byte)(crc >> 8), (byte)crc }, 0, 4);
    }

    private static readonly uint[] _crc32Tab = Enumerable.Range(0, 256).Select(n =>
    {
        uint c = (uint)n;
        for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadPartyMasterFiles(List<IFormFile> Uploadedfiles, string Filename)
        {
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            string PartyFileName = Convert.ToString(HttpUtility.UrlDecode(Request.Form["Filename"][0]));
            int intCaseID = Convert.ToInt32(HttpUtility.UrlDecode(Request.Form["intCaseID"][0]));
            int intEntityID = Convert.ToInt32(HttpUtility.UrlDecode(Request.Form["EntityID"][0]));
            string vcrUniqueID = Convert.ToString(HttpUtility.UrlDecode(Request.Form["UniqueID"][0]));
            int intRowID = Convert.ToInt32(HttpUtility.UrlDecode(Request.Form["rowID"][0]));
            int intRequirementTransID = Convert.ToInt32(HttpUtility.UrlDecode(Request.Form["requirementTransID"][0]));
            int intSectionid = Convert.ToInt32(HttpUtility.UrlDecode(Request.Form["sectionid"][0]));


            string result = "";
            if (Uploadedfiles.Count > 0)
            {
                for (int i = 0; i < Uploadedfiles.Count; i++)
                {
                    string PartyUploadfilename = Uploadedfiles[i].FileName;
                    var value = _Configuration["AddPopupUploadedFiles"];
                    Console.WriteLine(value);
                    string PartyfilePath = _Configuration["AddPopupUploadedFiles"].ToString(); // Convert.ToString(ConfigurationManager.AppSettings["PartyDocumentUploadPath"]);
                    string PartyUploadFileNameWithOutExt = Path.GetFileNameWithoutExtension(PartyUploadfilename);
                    string fileExtn = Path.GetExtension(PartyUploadfilename);
                    string finalPartyFileName = PartyUploadFileNameWithOutExt + '_' + DateTime.Now.ToString("yyyyMMdd_HHmmss") + fileExtn;
                    string UniqueIDfolder = Convert.ToString(ViewData["UniqueID"]);
                    if (!Directory.Exists(PartyfilePath + intCaseID))
                    {
                        Directory.CreateDirectory(PartyfilePath + intCaseID);
                    }
                    string _DestinationFilePath = PartyfilePath + intCaseID + "/" + finalPartyFileName;
                    
                    using (var stream = new FileStream(_DestinationFilePath, FileMode.Create))
                    {
                        Uploadedfiles[i].CopyTo(stream);
                    }

                    int intUserID = 0; //Convert.ToInt32(Session["UserId"]);
                    
                    res = _pendingRequirementService.UploadPartyMasterFiles(vcrUniqueID, PartyFileName, finalPartyFileName, intUserID, intCaseID, intRequirementTransID, intSectionid, intRowID);
                    
                }
            }
            else
            {
                result = "Please upload document.";
                return new JsonResult(result);
            }

            return new JsonResult(res);
        }

        private static readonly char[] InvalidFilenameChars = Path.GetInvalidFileNameChars();

        // Resolves a user-supplied file name inside baseDirectory, rejecting path traversal; false when it escapes the directory.
        private static bool TryResolveSafeFilePath(string baseDirectory, string fileName, out string fullPath)
        {
            fullPath = null;
            if (string.IsNullOrWhiteSpace(baseDirectory) || string.IsNullOrWhiteSpace(fileName))
                return false;
            if (fileName.IndexOfAny(InvalidFilenameChars) >= 0 || Path.GetFileName(fileName) != fileName)
                return false;

            var baseFull = Path.GetFullPath(baseDirectory);
            var candidate = Path.GetFullPath(Path.Combine(baseFull, fileName));
            var baseWithSeparator = baseFull.EndsWith(Path.DirectorySeparatorChar) ? baseFull : baseFull + Path.DirectorySeparatorChar;
            if (!candidate.StartsWith(baseWithSeparator, StringComparison.OrdinalIgnoreCase))
                return false;

            fullPath = candidate;
            return true;
        }

        // Case identifiers are integers; reject anything non-numeric so it cannot be used as a path segment.
        private static bool IsValidCaseId(string caseId) =>
            !string.IsNullOrWhiteSpace(caseId) && caseId.All(char.IsDigit);
        public ActionResult ViewFile(string intCaseID, string strPath)
        {
            string strFullpath = string.Empty;
            if (strPath.IndexOfAny(InvalidFilenameChars) >= 0 || !IsValidCaseId(intCaseID))
                return new RedirectResult("~/Error/NotFound");

            string extension = Path.GetExtension(strPath);
            List<string> lstFilepath = AppSettingsFilePathList();
            List<string> uniqueIDs = ViewData["UniqueID"] as List<string>;

            foreach (var lst in lstFilepath)
            {
                if (!string.IsNullOrWhiteSpace(lst))
                {
                    if (System.IO.File.Exists(lst + intCaseID + "\\" + strPath))
                    {
                        strFullpath = lst + intCaseID + "\\";
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(strFullpath))
                return Content("File not found.");

            var rootpath = strFullpath;

            List<string> Extensions = new List<string>(new string[] { "doc", "docx", "xlsx", "xls", ".jpg", ".pdf", ".html", ".png", ".jpeg", ".htm", ".zip", ".rar", ".msg" }).Where(f => !f.Equals(extension)).ToList();
            if (!System.IO.File.Exists(Path.Combine(rootpath, strPath)))
            {
                foreach (var extn in Extensions)
                {
                    strPath = System.IO.Path.ChangeExtension(Path.Combine(rootpath, strPath), extn.ToString());
                    if (System.IO.File.Exists(Path.Combine(rootpath, strPath)))
                        break;
                }
            }
            var filePath = Path.Combine(rootpath, strPath);

            // Ensure the resolved file stays within the case folder before serving it.
            if (!Path.GetFullPath(filePath).StartsWith(Path.GetFullPath(rootpath), StringComparison.OrdinalIgnoreCase))
                return Content("File not found.");

            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(filePath, out string mimeType))
            {
                mimeType = "application/octet-stream";
            }

            return PhysicalFile(filePath, mimeType);

        }
        public virtual FileResult DownloadFile(string FilePath)
        {
            return File(FilePath, "application/pdf", Path.GetFileName(FilePath));
        }

        public List<string> AppSettingsFilePathList()
        {
            List<string> lstFilepath = new List<string>();
            lstFilepath.Add(Convert.ToString(_Configuration["AddPopupUploadedFiles"].ToString()));  // AddPopupUploadedFiles files added on Outreach add popup screen
            return lstFilepath;

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeletePartyFileName(int intCaseID, int intID, string uniqueID = "")
        {
            try
            {
                List<AlertTye> lstAlertTye = new List<AlertTye>();
                string vcrUniqueID = uniqueID; 
                lstAlertTye = _pendingRequirementService.DeletePartyFileName(intCaseID, vcrUniqueID, intID);

                return new JsonResult(lstAlertTye);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult bindPartyFileName()
        {
            try
            {
                string result = _pendingRequirementService.BindPartyFileName();
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult bindPartyFileUploaded(int intCaseID, int intEntityID, int rowID, int requirementTransID, int sectionid, string uniqueID = "")
        {
            try
            {
                List<AddPopupDocumentList> objDocumentList = new List<AddPopupDocumentList>();
                string result = "";
                string strUniqueID = "";
                strUniqueID = uniqueID;
                objDocumentList = _pendingRequirementService.BindPartyFileUploaded(strUniqueID, intCaseID, rowID, requirementTransID, sectionid);
                return new JsonResult(objDocumentList);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        [HttpGet]
        public JsonResult SubmitClientOutreachMultiAttributeDocToAdminPortal(int intCaseID)
        {
            DataSet ds = new DataSet();
            string SourceFolderPath = _Configuration["AddPopupUploadedFiles"].ToString();
            string DestinationFolderPath = _Configuration["DestinationMultiAttributeFolderPath"];
            string logText = string.Empty;

            string LogFileName = string.Empty;
            string LogFilePath = _Configuration["ErrLogsPath"].ToString();
            string msg = string.Empty;
            try
            {
                int entityCount = 0, docCount = 0;

                ds = _pendingRequirementService.GetMultiAttributeExeDocumentsDetails(intCaseID);


                if (ds != null && ds.Tables.Count == 1)
                {
                    docCount = ds.Tables[0].Rows.Count;
                }


                if (!Directory.Exists(LogFilePath)) { Directory.CreateDirectory(LogFilePath); }

                //// Create file to maintain log for internal use
                LogFileName = "Log_" + DateTime.Now.ToString("yyyyMMdd") + "_" + DateTime.Now.Ticks + ".txt";

                // File.Create(Path.Combine(LogFilePath, LogFileName)).Dispose();


                System.IO.File.Create(GetPathAndFilenameClientupload(LogFileName, LogFilePath)).Dispose();



                logText = entityCount + " entities, " + docCount + " documents found"
                    + "\r\n=====================================================================\r\n";
                System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                logText = "";

                if (ds.Tables.Count > 0)
                {


                    logText = "SourceFolderPath:" + SourceFolderPath
                        + "\r\n=====================================================================\r\n";
                    System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                    logText = "";

                    if (Directory.Exists(SourceFolderPath))
                    {
                        logText = "Copy will start soon";
                        //+ "\r\n=====================================================================\r\n";
                        System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                        
                        var filter = ds.Tables[0].AsEnumerable().ToList();
                        //Where(x => x.Field<int>("EntityID") == Convert.ToInt32(ds.Tables[0].Rows[i]["EntityID"].ToString())).ToList();

                        filter.ToList();

                        logText = "Copy will start soon for CaseID : " + intCaseID;
                        //        + "\r\n--------------------------------------------------------------------\r\n";
                        System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                        //logText = "";

                        #region "Copy documents" 
                        for (int j = 0; j < filter.Count; j++)
                        {
                            string CaseID = filter[j]["intCaseID"].ToString();
                            string RequirementTransID = filter[j]["intRequirementTransID"].ToString();
                            string DocName = filter[j]["DocumentName"].ToString();

                            logText = "Copying file for : intCaseID- " + CaseID + " Doc Name- " + DocName + " RequirementTransID-  " + RequirementTransID + "\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            //logText = "";

                            if (Directory.Exists(DestinationFolderPath))
                            {
                                //// Create GCI folder to copy files
                                string CopyFromDir = string.Empty;
                                CopyFromDir = Path.Combine(SourceFolderPath, CaseID);
                                string CopyToDirectory = Path.Combine(DestinationFolderPath, CaseID);

                                if (!Directory.Exists(CopyToDirectory)) { Directory.CreateDirectory(CopyToDirectory); }

                                if (System.IO.File.Exists(Path.Combine(CopyFromDir, DocName)))
                                {
                                    System.IO.File.Copy(Path.Combine(CopyFromDir, DocName), Path.Combine(CopyToDirectory, DocName), true);
                                }
                            }

                            logText = DocName + " File Copied" + "\r\n";
                            System.IO.File.AppendAllText(LogFilePath + LogFileName, logText);
                            logText = "";

                        }
                        #endregion

                        msg = "Success";

                    }
                }
                return Json(msg);
            }
            catch (Exception ex)
            {
                return Json(ex);
            }
        }

        [HttpGet]
        
        public JsonResult GetStateByCountryById(int intCountryId, int intParentAttributeID)
        {
            try
            {
                var state = _pendingRequirementService.GetStateOfIncorporationsById(intCountryId, intParentAttributeID);
                return Json(state);
            }
            catch (Exception ex)
            {
                return Json(ex);
            }
        }


    }
}
