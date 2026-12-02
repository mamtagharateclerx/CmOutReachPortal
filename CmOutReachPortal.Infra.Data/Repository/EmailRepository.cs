using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class EmailRepository : IEmailRepository
    {
        private CmOutReachPortalDbContext _dbContext;
        public IConfiguration _Configuration { get; }

        public EmailRepository(CmOutReachPortalDbContext dbContext, IConfiguration configuration) : base()
        {
            _dbContext = dbContext;

            _Configuration = configuration;
        }

        public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, string streamPDF,bool isBCC=false)
        {
            string MailLogFileName = string.Empty;
            MailLogFileName = DateTime.Now.Ticks.ToString();

            //MailLog(MailLogFileName, "=========== inSend Mail Function===========");
            bool retVal = true;
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(strEmailFrom);

                if (string.IsNullOrEmpty(smtpServer)) smtpServer = _Configuration["myConfiguration:smtpServer"].ToString();//ConfigurationManager.AppSettings["smtpServer"];
                char[] delimiters = new char[] { '\r', '\n', ',', ';' };
                string[] Recipients = strEMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

                foreach (string Recipient in Recipients)
                {
                    string strRecipient = Recipient.ToString().Trim();
                    if (!String.IsNullOrEmpty(strRecipient))
                    {
                        if (IsValidEmail(strRecipient))
                            mail.To.Add(strRecipient);
                    }
                }

                char[] delimiterNew = new char[] { '^' };

                //Send CC mail
                //if (string.IsNullOrEmpty(ccMailTo) == false)
                //{
                //    string[] ccRecipients = ccMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
                //    foreach (string cRecipient in ccRecipients)
                //    {
                //        string strCrecipient = cRecipient.ToString().Trim();
                //        if (!String.IsNullOrEmpty(strCrecipient))
                //        {
                //            if (IsValidEmail(strCrecipient))
                //            {
                //                MailAddress copy = new MailAddress(strCrecipient);
                //                mail.CC.Add(copy);
                //            }
                //        }
                //    }
                //}

                if(isBCC==true)
                {
                    mail.Bcc.Add(_Configuration["myConfiguration:EmailBCCTo"].ToString());
                }

                if (mail.To.Count > 0)
                {
                    mail.Subject = strEmailSubject;
                    mail.IsBodyHtml = true;
                    mail.Body = strEmailBody;                    
                    if(streamPDF!=null)
                    {
                        mail.Attachments.Add(new Attachment(streamPDF));
                        //mail.Attachments.Add(new Attachment(new MemoryStream(streamPDF), "Electronic_Submission_Acknowledgement.pdf"));
                    }
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = smtpServer;
                    //MailLog(MailLogFileName, "Mail Send in Process");
                    smtp.Send(mail);
                    //MailLog(MailLogFileName, "Mail send successfully");
                }
            }
            catch (Exception ex)
            {
                MailLog(MailLogFileName, ex.ToString());
                //ExceptionClass.LogError(ex, "ComplianceBL", "SendMail");
                retVal = false;
            }
            return retVal;
        }
        //public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, string ServerName, int PortNo, int TimeOut)
        //{
        //    bool retVal = true;
        //    try
        //    {
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress(strEmailFrom);
        //        smtpServer = ServerName;
        //        //if (string.IsNullOrEmpty(ServerName))
        //        //{
        //        //    smtpServer = ServerName;
        //        //}
        //        //ServerName = ConfigurationManager.AppSettings["smtpServer"];
        //        char[] delimiters = new char[] { '\r', '\n', ',', ';' };
        //        string[] Recipients = strEMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

        //        foreach (string Recipient in Recipients)
        //        {
        //            string strRecipient = Recipient.ToString().Trim();
        //            if (!String.IsNullOrEmpty(strRecipient))
        //            {
        //                if (IsValidEmail(strRecipient))
        //                    mail.To.Add(strRecipient);
        //            }
        //        }

        //        char[] delimiterNew = new char[] { '^' };

        //        //Send CC mail
        //        if (string.IsNullOrEmpty(ccMailTo) == false)
        //        {
        //            string[] ccRecipients = ccMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
        //            foreach (string cRecipient in ccRecipients)
        //            {
        //                string strCrecipient = cRecipient.ToString().Trim();
        //                if (!String.IsNullOrEmpty(strCrecipient))
        //                {
        //                    if (IsValidEmail(strCrecipient))
        //                    {
        //                        MailAddress copy = new MailAddress(strCrecipient);
        //                        mail.CC.Add(copy);
        //                    }
        //                }
        //            }
        //        }

        //        if (mail.To.Count > 0)
        //        {
        //            mail.Subject = strEmailSubject;
        //            mail.IsBodyHtml = true;
        //            mail.Body = strEmailBody;

        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = smtpServer;
        //            if (PortNo != 0)
        //            {
        //                smtp.Port = PortNo;
        //            }
        //            if (TimeOut != 0)
        //            {
        //                smtp.Timeout = TimeOut;
        //            }
        //            smtp.Send(mail);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //ExceptionClass.LogError(ex, "ComplianceBL", "SendMail
        //        retVal = false;
        //    }
        //    return retVal;
        //}

        //public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, string AttachmentFilePath, string ServerName, int PortNo, int TimeOut, string MailLogFileName, int Counter = 1)
        //{

        //    MailLog(MailLogFileName, "=========== inSend Mail Function===========");
        //    bool retVal = true;
        //    try
        //    {
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress(strEmailFrom);

        //        smtpServer = ServerName;

        //        //if (string.IsNullOrEmpty(ServerName))
        //        //{

        //        //}
        //        //ServerName = ConfigurationManager.AppSettings["smtpServer"];
        //        char[] delimiters = new char[] { '\r', '\n', ',', ';' };
        //        string[] Recipients = strEMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

        //        foreach (string Recipient in Recipients)
        //        {
        //            string strRecipient = Recipient.ToString().Trim();
        //            if (!String.IsNullOrEmpty(strRecipient))
        //            {
        //                if (IsValidEmail(strRecipient))
        //                    mail.To.Add(strRecipient);
        //            }
        //        }

        //        char[] delimiterNew = new char[] { '^' };

        //        //Send CC mail
        //        if (string.IsNullOrEmpty(ccMailTo) == false)
        //        {
        //            string[] ccRecipients = ccMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
        //            foreach (string cRecipient in ccRecipients)
        //            {
        //                string strCrecipient = cRecipient.ToString().Trim();
        //                if (!String.IsNullOrEmpty(strCrecipient))
        //                {
        //                    if (IsValidEmail(strCrecipient))
        //                    {
        //                        MailAddress copy = new MailAddress(strCrecipient);
        //                        mail.CC.Add(copy);
        //                    }
        //                }
        //            }
        //        }

        //        if (mail.To.Count > 0)
        //        {

        //            mail.Subject = strEmailSubject;
        //            mail.IsBodyHtml = true;
        //            mail.Body = strEmailBody;

        //            System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(AttachmentFilePath, MediaTypeNames.Application.Zip);
        //            mail.Attachments.Add(attachment);
        //            MailLog(MailLogFileName, "File attached: " + attachment);
        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = smtpServer;
        //            MailLog(MailLogFileName, "SMTP Host: " + smtpServer + "Port no: " + PortNo + "TimeOut: " + TimeOut);
        //            if (PortNo != 0)
        //            {
        //                smtp.Port = PortNo;
        //            }
        //            if (TimeOut != 0)
        //            {
        //                smtp.Timeout = TimeOut;
        //            }
        //            MailLog(MailLogFileName, "Mail Send in Process");
        //            smtp.Send(mail);
        //            MailLog(MailLogFileName, "Mail send successfully");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //        using (var email = new MsgKit.Email(
        //        //new Sender(strEmailFrom, "COB_Support"),
        //        //            //new Representing("tinkerbell@neverland.com", "Tinkerbell"),
        //        //strEmailSubject))
        //        //        {
        //        //            email.Recipients.AddTo(strEMailTo);
        //        //            email.Recipients.AddCc(ccMailTo);
        //        //            email.Subject = strEmailSubject;
        //        //            email.BodyText = strEmailBody;
        //        //            email.BodyHtml = strEmailBody;
        //        //            //email.Importance = MsgKit.Enums.MessageImportance.IMPORTANCE_HIGH;
        //        //            //email.IconIndex = MsgKit.Enums.MessageIconIndex.ReadMail;
        //        //            email.Attachments.Add(AttachmentFilePath);

        //        //            email.Save(ConfigurationManager.AppSettings["saveemail"].ToString() + strEmailSubject.Replace(" ", "_").Replace(":", "") + ".msg");

        //        //            // Show the E-mail
        //        //            //System.Diagnostics.Process.Start(@"c:\email.msg");
        //        //        }
        //        //if (ex.ToString() == "Service not available, closing transmission channel. The server response was: 4.4.2 service timed out." && Counter <= 5)
        //        if (Counter <= 5)
        //        {
        //            retVal = SendMail(smtpServer, strEmailFrom, strEMailTo, ccMailTo, strEmailSubject, strEmailBody, AttachmentFilePath, ServerName, PortNo, TimeOut, MailLogFileName, Counter + 1);
        //        }
        //        else
        //        {
        //            //ExceptionClass.LogError(ex, strEmailSubject + " - " + "ComplianceBL", "SendMail");
        //            MailLog(MailLogFileName, ex.ToString());
        //            retVal = false;
        //        }


        //    }
        //    return retVal;
        //}

        //public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, List<string> AttachmentFileList, string ServerName, int PortNo, int TimeOut)
        //{
        //    bool retVal = true;
        //    try
        //    {
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress(strEmailFrom);

        //        smtpServer = ServerName;

        //        //if (string.IsNullOrEmpty(ServerName))
        //        //{

        //        //}
        //        //ServerName = ConfigurationManager.AppSettings["smtpServer"];
        //        char[] delimiters = new char[] { '\r', '\n', ',', ';' };
        //        string[] Recipients = strEMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

        //        foreach (string Recipient in Recipients)
        //        {
        //            string strRecipient = Recipient.ToString().Trim();
        //            if (!String.IsNullOrEmpty(strRecipient))
        //            {
        //                if (IsValidEmail(strRecipient))
        //                    mail.To.Add(strRecipient);
        //            }
        //        }

        //        char[] delimiterNew = new char[] { '^' };

        //        //Send CC mail
        //        if (string.IsNullOrEmpty(ccMailTo) == false)
        //        {
        //            string[] ccRecipients = ccMailTo.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
        //            foreach (string cRecipient in ccRecipients)
        //            {
        //                string strCrecipient = cRecipient.ToString().Trim();
        //                if (!String.IsNullOrEmpty(strCrecipient))
        //                {
        //                    if (IsValidEmail(strCrecipient))
        //                    {
        //                        MailAddress copy = new MailAddress(strCrecipient);
        //                        mail.CC.Add(copy);
        //                    }
        //                }
        //            }
        //        }

        //        if (mail.To.Count > 0)
        //        {
        //            mail.Subject = strEmailSubject;
        //            mail.IsBodyHtml = true;
        //            mail.Body = strEmailBody;

        //            foreach (string AttachmentFile in AttachmentFileList)
        //            {
        //                System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(AttachmentFile, MediaTypeNames.Application.Zip);
        //                mail.Attachments.Add(attachment);
        //            }

        //            SmtpClient smtp = new SmtpClient();
        //            smtp.Host = smtpServer;
        //            if (PortNo != 0)
        //            {
        //                smtp.Port = PortNo;
        //            }
        //            if (TimeOut != 0)
        //            {
        //                smtp.Timeout = TimeOut;
        //            }
        //            smtp.Send(mail);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //ExceptionClass.LogError(ex, "ComplianceBL", "SendMail");
        //        retVal = false;
        //    }
        //    return retVal;
        //}
        public bool IsValidEmail(string email)
        {
            try
            {
                System.Net.Mail.MailAddress addr = new System.Net.Mail.MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void MailLog(string intCaseID, string mailLog)
        {
            string path = _Configuration["myConfiguration:MailLog"].ToString() + intCaseID;
            //ConfigurationManager.AppSettings["MailLog"]
            if (!System.IO.Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path);
            }
            path = path + "\\" + intCaseID + ".txt";
            if (!System.IO.File.Exists(path))
            {
                System.IO.File.Create(path).Dispose();

                using (TextWriter tw = new StreamWriter(path))
                {
                    tw.WriteLine(mailLog);
                }

            }
            else if (System.IO.File.Exists(path))
            {
                //using (TextWriter tw = new StreamWriter(path))
                //{
                //    tw.(mailLog);
                //}
                using (StreamWriter w = System.IO.File.AppendText(path))
                {
                    w.WriteLine(mailLog);
                    w.Close();
                }
            }
        }
        public bool SendFeedbackEmail(string recipientEmail, string mailSubject, string mailBody, string attachment = null)
        {
            try
            {
                DataTable dataTable = GetEmailConfiguration("Feedback");

                using (MailMessage message = new MailMessage())
                {
                    message.From = new MailAddress(Convert.ToString(dataTable.Rows[0]["vcrFrom"]));
                    message.To.Add(new MailAddress(recipientEmail));

                    string addresses = Convert.ToString(dataTable.Rows[0]["vcrCC"]);
                    if (!string.IsNullOrWhiteSpace(addresses))
                        message.CC.Add(addresses);

                    message.Subject = mailSubject;
                    message.IsBodyHtml = true;
                    message.Body = mailBody;

                    if (!string.IsNullOrWhiteSpace(attachment))
                    {
                        message.Attachments.Add(new Attachment(attachment));
                    }

                    using (SmtpClient client = new SmtpClient())
                    {
                        client.Host = Convert.ToString(dataTable.Rows[0]["vcrSmtpHost"]);
                        client.Send(message);
                    }
                }
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "ComplianceBL", "SendFeedbackEmail");
                return false;
            }

            return true;
        }

        private DataTable GetEmailConfiguration(string module)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParam = new SqlParameter[1];
            sqlParam[0] = new SqlParameter("@vcrName", SqlDbType.VarChar, 100);
            sqlParam[0].Value = string.IsNullOrWhiteSpace(module) ? DBNull.Value : (object)module;
            DataSet dataSet = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "Usp_GetEmailConfiguration", sqlParam);
            return dataSet.Tables[0];
        }

    }
}
