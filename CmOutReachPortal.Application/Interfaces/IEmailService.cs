using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Application.Interfaces
{
    public interface IEmailService
    {
        public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, string streamPDF =null, bool isBCC = false);
    }
}
