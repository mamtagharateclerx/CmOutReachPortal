using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace CmOutReachPortal.Application.Services
{
    public class LoginService : ILoginServices
    {
        private ILoginRepository _LoginRepository;

        public LoginService(ILoginRepository LoginRepository)
        {
            _LoginRepository = LoginRepository;
        }

        public string FormsAuthentication(string _UserName, string _Password, string Ipaddress, string SessionID)
        {
            string output = string.Empty;
            output = _LoginRepository.FormsAuthentication(_UserName, _Password, Ipaddress, SessionID);
            return output;

        }

        public string CreateUnique16DigitString()
        {
            string output = string.Empty;
            output = _LoginRepository.CreateUnique16DigitString();
            return output;
        }

        public string DecryptStringAES(string cipherText, string key)
        {
            string output = string.Empty;
            output = _LoginRepository.DecryptStringAES(cipherText, key);
            return output;
        }

        public void AccessViolationLog(string UserName, string WindowsFullName, string MachineName)
        {
            _LoginRepository.AccessViolationLog(UserName, WindowsFullName, MachineName);
        }

        public string ValidateLoginID(string strLoginName, string strEmail)
        {
            string output = string.Empty;
            output = _LoginRepository.ValidateLoginID(strLoginName, strEmail);
            return output;
        }

        public string SetDefaultPassword(string strEmail, string strPassword)
        {
            string output = string.Empty;
            output = _LoginRepository.SetDefaultPassword(strEmail, strPassword);
            return output;
        }

        public string ChangePassword(string UserName, string Password, string NewPassword)
        {
            string output = string.Empty;
            output = _LoginRepository.ChangePassword(UserName, Password, NewPassword);
            return output;

        }

        public void UpdateUserLog(int UserId, string SessionID)
        {
            _LoginRepository.UpdateUserLog(UserId, SessionID);
        }

        public string GetLoginClientLogo()
        {
            string result = string.Empty;
            result = _LoginRepository.GetLoginClientLogo();
            return result;
        }

    }
}

