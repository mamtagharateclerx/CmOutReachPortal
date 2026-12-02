using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Application.Services;
using CmOutReachPortal.Domain.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using OpenQA.Selenium.Html5;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text.Json;
using System.Threading.Tasks;

namespace CmOutReachPortal.MVC.Controllers
{
    public class ClientOnboardingController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IClientOnboardingService _ClientOnboardingService;
        private IEmailService _EmailService;
        private MyConfiguration MyConfiguration { get; set; }
        private IConfiguration _Configuration;
        public List<SelectListItem> RegAddressCountryList { get; set; }
        public ClientOnboardingController(IOptions<MyConfiguration> settings, IHttpContextAccessor httpContextAccessor, IClientOnboardingService clientOnboardingService, IConfiguration configuration, IEmailService emailService)
        {
            MyConfiguration = settings.Value;
            _httpContextAccessor = httpContextAccessor;
            _ClientOnboardingService = clientOnboardingService;
            _Configuration = configuration;
            _EmailService = emailService;
            

        }

        public IActionResult Index(int intCaseID)
        {
            if (HttpContext.Session.GetInt32("UserId") is null)
            {

                return RedirectToAction("Index", "Login");
            }
            else
            {
                RequirementDetails _details = new RequirementDetails();

                //ClientOnboarding clientOnboarding = new ClientOnboarding();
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
                _details = _ClientOnboardingService.GetRequirmentDetails(intCaseID);


                //var model = new ClientOnboarding();
                //var countries = _ClientOnboardingService.GetCountryList();
                //ViewBag.RegAddressCountryList = countries.Select(c => new SelectListItem
                //    {
                //        Value = c.Value,
                //        Text = c.Text}).ToList();
                return View("~/Views/ClientOnboarding/ClientOnboarding.cshtml", _details);
            }
        }

        //[HttpPost]
        //public IActionResult SaveClientOnboardingData(string fullLegalName, string fullLegalNameAttr)
        //{
        //    string name = fullLegalName;
        //    string attr = fullLegalNameAttr;

        //    return Json(new { success = true });
        //}

        //[HttpPost]
        //public IActionResult SaveClientOnboardingData(string fullLegalName, string fullLegalNameAttr)
        //{
        //    string name = fullLegalName;
        //    string attr = fullLegalNameAttr;
        //    var res = _ClientOnboardingService.SaveClientOnboardingData(Records, CPfiledetails, userid, action, filetodeletedb, entityid, obj);
        //    return Json(new { success = true });
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveClientOnboardingData(IList<IFormFile> files)
        {
            var result = "";
            try
            {
                int userid = (int)HttpContext.Session.GetInt32("UserId");
                string entityid = Request.Form["EntityID"];
                string gcinumber = Request.Form["intCaseID"].ToString();
                string details = Request.Form["details"].ToString();
                string action = Request.Form["action"].ToString();
                string captureData = Request.Form["captureData"].ToString();
                List<ClientOnboardingdetail> data = new List<ClientOnboardingdetail>();
                List<ClientOnboardingRecord> Records = new List<ClientOnboardingRecord>();
                SaveCaptureData[] obj = new SaveCaptureData[0];
                
                data = JsonSerializer.Deserialize(details, typeof(List<ClientOnboardingdetail>)) as List<ClientOnboardingdetail>;
                //data = JsonConvert.DeserializeObject<List<detail>>(details);
                for (int i = 0; i < data.Count; i++)
                {
                    List<ClientOnboardingRecord> r = new List<ClientOnboardingRecord>();
                    r = data[i].Records;
                    ClientOnboardingRecord r1 = new ClientOnboardingRecord();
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

                if (!string.IsNullOrEmpty(captureData))
                {
                    // Deserialize JSON into the SaveCaptureData object using System.Text.Json
                    obj = JsonSerializer.Deserialize<SaveCaptureData[]>(captureData);
                    // When deserializing using Newtonsoft.Json.JsonConvert
                }

                // Only passing required parameters, others as null/default
                //var res = _ClientOnboardingService.SaveClientOnboardingData(Records, null, userid, action, null, entityid, obj);
                //result = res.error ?? res.result;

                string requirementid = Request.Form["RequirementID"].ToString();
                string[] id = new string[] { };
                if (requirementid != "")
                    id = requirementid.Split(',');

                List<ClientOnboardingfiledetails> filedetails = new List<ClientOnboardingfiledetails>();
                string UploadPath = _Configuration["UploadedFiles"].ToString();
                string SavePath = Path.Combine(UploadPath, gcinumber);

                string filesnotallowed = Request.Form["filetobeinserted"].ToString();
                List<ClientOnboardingJsonfiledetails> filenottobeinserted = new List<ClientOnboardingJsonfiledetails>();
                filenottobeinserted = JsonSerializer.Deserialize(filesnotallowed, typeof(List<ClientOnboardingJsonfiledetails>)) as List<ClientOnboardingJsonfiledetails>;

                //string filetodelete = Request.Form["filetobedeleteddb"].ToString();
            
                 string filetodelete = Request.Form["filetobedeleteddb"].ToString();
                List<ClientOnboardingJsonfiletobedeleteddetails> filetodeletedb = new List<ClientOnboardingJsonfiletobedeleteddetails>();
                filetodeletedb = JsonSerializer.Deserialize(filetodelete, typeof(List<ClientOnboardingJsonfiletobedeleteddetails>)) as List<ClientOnboardingJsonfiletobedeleteddetails>;



               // List<ClientOnboardingJsonfiletobedeleteddetails> filetodeletedb = new List<ClientOnboardingJsonfiletobedeleteddetails>();
                //filetodeletedb = JsonSerializer.Deserialize(filetodelete, typeof(List<ClientOnboardingJsonfiletobedeleteddetails>)) as List<ClientOnboardingJsonfiletobedeleteddetails>;
                // file details
                if (files.Count == id.Length)
                {
                    int ik = 0;
                    foreach (IFormFile source in files)
                    {
                        ClientOnboardingfiledetails f = new ClientOnboardingfiledetails();
                        string filename = ContentDispositionHeaderValue.Parse(source.ContentDisposition).FileName.Trim('"');
                        string extension = Path.GetExtension(filename).ToString().ToLower();
                        int pendingrequirementid = Convert.ToInt32(id[ik]);
                        bool t = true;
                        for (int ij = 0; ij < filenottobeinserted.Count; ij++)
                        {
                            if ((Convert.ToInt32(filenottobeinserted[ij].pendingrequirementid) == pendingrequirementid) && (filenottobeinserted[ij].filename == filename))
                            {
                                t = true;
                                break;
                            }
                            else
                            {
                                t = false;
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

                   
                }
                else
                {
                    result = "Error in File Upload!";
                    return new JsonResult(result);
                }

                if (result == "")
                {
                    // call method to save all details in db
                    var res = _ClientOnboardingService.SaveClientOnboardingData(Records, filedetails, userid, action, filetodeletedb, entityid, obj);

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

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return Json(result);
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

        [HttpGet]
        public JsonResult LoadClientOnboardingData(int caseId, string entityId)
        {
            int userid = (int)HttpContext.Session.GetInt32("UserId");
            int entityid = Convert.ToInt32(entityId);

            var result = _ClientOnboardingService.LoadClientOnboardingData(userid, caseId, entityid);

            //return Json(result.Attributes);
            //return Json(result);
            return Json(new
            {
                attributes = result.Attributes,
                comments = result.Comments,
                documents = result.Documents,
               intentitystatusID = result.intEntityStatusID
            });
        }

        [HttpGet]
        public IActionResult GenerateClientOnboardingPdf()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(),"PDFUploaded","ClientOnboardingPdf","ClientOnboarding.pdf");

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            byte[] pdfBytes = System.IO.File.ReadAllBytes(filePath);
            return File(pdfBytes, "application/pdf", "ClientOnboarding.pdf");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteMultiAttributeRow(int rowID, int EntityID, int intRequirementID)
        {
            var result = string.Empty;
            result = _ClientOnboardingService.DeleteMultiAttributeRow(rowID, EntityID, intRequirementID);
            result = "Success";
            return new JsonResult(result);
        }
      
        public JsonResult GetDeriveValuesData(int intID)
        {
            List<AttributeControls> lstChildAttribute = new List<AttributeControls>();
                AttributeControls objAttList = new AttributeControls();

                lstChildAttribute = _ClientOnboardingService.GetDerivedValues(intID);
                return Json(lstChildAttribute);
            
        }

        public async Task<IActionResult> SaveGeneratedPdf(int caseId, int entityId)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    await Request.Body.CopyToAsync(ms);
                    var pdfBytes = ms.ToArray();

                    string uploadPath = _Configuration["UploadedFiles"];
                    string savePath = Path.Combine(uploadPath, caseId.ToString());

                    if (!Directory.Exists(savePath))
                        Directory.CreateDirectory(savePath);

                    string fileName = "ClientOnboarding_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";
                    string fullPath = Path.Combine(savePath, fileName);

                    // Save file
                    System.IO.File.WriteAllBytes(fullPath, pdfBytes);

                    // Get user
                    int userid = (int)HttpContext.Session.GetInt32("UserId");

                    int PendingRequirementId = 307;

                    //NEW SP CALL
                    _ClientOnboardingService.InsertClientOnboardingPdf(entityId, PendingRequirementId, fileName, userid);

                    //if (res != "Success")
                    //{
                    //    return StatusCode(500, "PDF saved but DB insert failed");
                    //}

                    return Ok(fileName);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString());
            }
        }

        [HttpGet]
        public IActionResult DownloadLatestPdf(int caseId)
        {
            try
            {
                string uploadPath = _Configuration["UploadedFiles"];
                string folderPath = Path.Combine(uploadPath, caseId.ToString());

                if (!Directory.Exists(folderPath))
                {
                    return Content("No PDF available");
                }

                var files = Directory.GetFiles(folderPath, "ClientOnboarding_*.pdf");

                if (files.Length == 0)
                {
                    return Content("No PDF available");
                }

                var latestFile = files.OrderByDescending(f => new FileInfo(f).CreationTime).First();

                var bytes = System.IO.File.ReadAllBytes(latestFile);

                return File(bytes, "application/pdf", Path.GetFileName(latestFile));
            }
            catch
            {
                return Content("Error while downloading PDF");
            }
        }
    }
}
