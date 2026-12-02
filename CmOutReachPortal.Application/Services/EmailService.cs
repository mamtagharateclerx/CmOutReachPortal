using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Application.Services
{
  public  class EmailService :IEmailService
    {
        private IEmailRepository _EmailRepository;

        public  EmailService(IEmailRepository EmailRepository)
        {
            _EmailRepository = EmailRepository;
        }

        public bool SendMail(string smtpServer, string strEmailFrom, string strEMailTo, string ccMailTo, string strEmailSubject, string strEmailBody, string streamPDF, bool isBCC)
        {
            bool output ;
            output = _EmailRepository.SendMail( smtpServer,strEmailFrom, strEMailTo, ccMailTo, strEmailSubject, strEmailBody, streamPDF, isBCC);
            return output;

        }
    }
}
