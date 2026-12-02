using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Application.Interfaces
{
    public interface ILoginServices
    {
        string FormsAuthentication(string _UserName, string _Password, string Ipaddress, string SessionID);
        string CreateUnique16DigitString();
        public string ValidateLoginID(string strLoginName, string strEmail);
        public string SetDefaultPassword(string strEmail, string strPassword);
        public string DecryptStringAES(string cipherText, string key);
        public void AccessViolationLog(string UserName, string WindowsFullName, string MachineName);
        public string ChangePassword(string UserName, string Password, string NewPassword);
        public void UpdateUserLog(int UserId, string SessionID);
        public string GetLoginClientLogo();
    }
}
