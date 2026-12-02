using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Domain.Interfaces
{
    public interface ILoginRepository
    {
        string FormsAuthentication(string _UserName, string _Password, string Ipaddress,string SessionID);
        public string CreateUnique16DigitString();
         public string ValidateLoginID(string strLoginName, string strEmail);
        public string SetDefaultPassword(string strEmail, string strPassword); 
        public string DecryptStringAES(string cipherText, string key);
        public string ChangePassword(string UserName, string Password, string NewPassword);
        public void AccessViolationLog(string UserName, string WindowsFullName, string MachineName);
        public void UpdateUserLog(int UserId, string SessionID);
        public string GetLoginClientLogo();
    }
}
