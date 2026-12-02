using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CmOutReachPortal.Application.ViewModels
{
    public class AuthenticateUser
    {

        #region Constructor
        public AuthenticateUser()
        {
        }
        #endregion

        #region DataMembers
        private string _WindowsUser = "";
        private string _WindowsFullName = "";
        private string _MachineName = "";
        private string _UserPassword = "";
        private string _DomainName = "";
        private string _FilterAttribute = "";
        private string _ForgotUserName;
        private string _NewPassword;
        #endregion

        #region Properties


        [Required(ErrorMessage = "Please enter email address")]
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Please enter password")]
        public string Password { get; set; }

        public string hdnPassword { get; set; }

        [Required(ErrorMessage = "Please enter captcha")]
        public string CaptchaInputText { get; set; }

        //[Required(ErrorMessage = "Please Enter OTP")]
        public string OTP { get; set; }

        public string OTPInputText { get; set; }


        public string ForgotUserName
        {
            get { return _ForgotUserName; }
            set { _ForgotUserName = value; }
        }
        public string WindowsUser
        {
            get { return _WindowsUser; }
            set { _WindowsUser = value; }
        }
        public string WindowsFullName
        {
            get { return _WindowsFullName; }
            set { _WindowsFullName = value; }
        }
        public string UserPassword
        {
            get
            {
                return _UserPassword;
            }
            set
            {
                _UserPassword = value;
            }
        }
        public string DomainName
        {
            get
            {
                return _DomainName;
            }
            set
            {
                _DomainName = value;
            }
        }
        public string MachineName
        {
            get
            { return _MachineName; }
            set { _MachineName = value; }
        }
        public string FilterAttribute
        {
            get
            {
                return _FilterAttribute;
            }
            set
            {
                _FilterAttribute = value;
            }
        }

        public string NewPassword
        {
            get
            { return _NewPassword; }
            set { _NewPassword = value; }
        }
        #endregion
    }
}
