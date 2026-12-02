using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private CmOutReachPortalDbContext _dbContext;
        public IConfiguration _Configuration { get; }

        public LoginRepository(CmOutReachPortalDbContext dbContext, IConfiguration configuration) : base()
        {
            _dbContext = dbContext;

            _Configuration = configuration;
        }

        public string FormsAuthentication(string _UserName, string _Password, string Ipaddress, string SessionID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] _SqlParams = new SqlParameter[9];
            _SqlParams[0] = new SqlParameter("@vcrUsername", SqlDbType.VarChar);
            _SqlParams[0].Value = _UserName;

            _SqlParams[2] = new SqlParameter("@vcrPassword", SqlDbType.VarChar);
            _SqlParams[2].Value = _Password;

            _SqlParams[3] = new SqlParameter("@vcrIPAddress", SqlDbType.VarChar);
            _SqlParams[3].Value = Ipaddress;

            _SqlParams[4] = new SqlParameter("@vcrSessionId", SqlDbType.VarChar);
            _SqlParams[4].Value = SessionID;

            _SqlParams[5] = new SqlParameter("@vcrReturnValue", SqlDbType.VarChar, 200);
            _SqlParams[5].Direction = ParameterDirection.Output;

            _SqlParams[6] = new SqlParameter("@vcrErrorMessage", SqlDbType.VarChar, 200);
            _SqlParams[6].Direction = ParameterDirection.Output;

            _SqlParams[7] = new SqlParameter("@LastLoginTime", SqlDbType.VarChar, 200);
            _SqlParams[7].Direction = ParameterDirection.Output;

            _SqlParams[8] = new SqlParameter("@intunsuccessfulattempt", SqlDbType.Int);
            _SqlParams[8].Direction = ParameterDirection.Output;


            SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "USP_Login_GeneralClient", _SqlParams);
            string ErrorMessage = string.Empty;
            string LastLoginTime = string.Empty;
            int UnsuccessulAttempts = 0;
            ErrorMessage = _SqlParams[6].Value.ToString();
            LastLoginTime = _SqlParams[7].Value.ToString();
            if (_SqlParams[8].Value.ToString().Length > 0)
            {
                UnsuccessulAttempts = Convert.ToInt32(_SqlParams[8].Value);
            }
            else
            {
                UnsuccessulAttempts = 0;
            }


            return _SqlParams[5].Value.ToString() + '~' + UnsuccessulAttempts;


        }

        public void UpdateUserLog(int UserId, string SessionID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] SqlParam = new SqlParameter[2];
            SqlParam[0] = new SqlParameter("@intUserId", SqlDbType.Int);
            SqlParam[0].Value = UserId;
            SqlParam[1] = new SqlParameter("@vcrSessionID", SqlDbType.VarChar);
            SqlParam[1].Value = SessionID;


            SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "usp_UpdateUserLog", SqlParam);
        }

        public void AccessViolationLog(string UserName, string WindowsFullName, string MachineName)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] _SqlParams = new SqlParameter[3];
            _SqlParams[0] = new SqlParameter("@vcrLoginName", SqlDbType.VarChar);
            _SqlParams[0].Value = UserName;
            _SqlParams[1] = new SqlParameter("@vcrWindowsFullName", SqlDbType.VarChar);
            _SqlParams[1].Value = WindowsFullName;
            _SqlParams[2] = new SqlParameter("@vcrMachineName", SqlDbType.VarChar);
            _SqlParams[2].Value = MachineName;
            SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "usp_Login_AccessViolationLog", _SqlParams);
        }

        public string ValidateLoginID(string strLoginName, string strEmail)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string _ReturnValue = "";
            SqlParameter[] _SqlParams = new SqlParameter[3];
            _SqlParams[0] = new SqlParameter("@strLoginName", SqlDbType.VarChar, 100);
            _SqlParams[0].Value = strLoginName;
            _SqlParams[1] = new SqlParameter("@strEmail", SqlDbType.VarChar, 200);
            _SqlParams[1].Value = strEmail;
            _SqlParams[2] = new SqlParameter("@vcrOutput", SqlDbType.VarChar, 500);//Added by Anup on 04-08-2015 for validating the user using password.
            _SqlParams[2].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_Login_Validate", _SqlParams);
            _ReturnValue = _SqlParams[2].Value.ToString();
            return _ReturnValue;

        }

        public string SetDefaultPassword(string strEmail, string strPassword)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string _ReturnValue = "";
            SqlParameter[] _SqlParams = new SqlParameter[3];
            _SqlParams[0] = new SqlParameter("@vcrEmail", SqlDbType.VarChar);
            _SqlParams[0].Value = strEmail;
            _SqlParams[1] = new SqlParameter("@vcrPassword", SqlDbType.VarChar);
            _SqlParams[1].Value = strPassword;
            _SqlParams[2] = new SqlParameter("@vcrOutPut", SqlDbType.VarChar, 200);
            _SqlParams[2].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_SetDefaultPassword", _SqlParams);
            _ReturnValue = _SqlParams[2].Value.ToString();
            return _ReturnValue;
        }

        public string ChangePassword(string UserName, string Password, string NewPassword)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string _ReturnValue = "";
            SqlParameter[] _SqlParams = new SqlParameter[4];
            _SqlParams[0] = new SqlParameter("@vcrUserName", SqlDbType.VarChar);
            _SqlParams[0].Value = UserName;
            _SqlParams[1] = new SqlParameter("@vcrPassword", SqlDbType.VarChar);
            _SqlParams[1].Value = Password;
            _SqlParams[2] = new SqlParameter("@vcrNewPassword", SqlDbType.VarChar);
            _SqlParams[2].Value = NewPassword;
            _SqlParams[3] = new SqlParameter("@vcrOutPut", SqlDbType.VarChar, 200);
            _SqlParams[3].Direction = ParameterDirection.Output;
            SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_ChangePassword", _SqlParams);
            _ReturnValue = _SqlParams[3].Value.ToString();
            return _ReturnValue;
        }


        public Random RNG = new Random();

        public string Create16DigitString()
        {
            var builder = new StringBuilder();
            while (builder.Length < 16)
            {
                builder.Append(RNG.Next(10).ToString());
            }
            return builder.ToString();
        }

        public HashSet<string> Results = new HashSet<string>();
        public string CreateUnique16DigitString()
        {
            var result = Create16DigitString();
            while (!Results.Add(result))
            {
                result = Create16DigitString();
            }

            return result;
        }

        public string DecryptStringAES(string cipherText, string key1)
        {
            //  var keybytes = Encoding.UTF8.GetBytes("8080808080808080");
            //var iv = Encoding.UTF8.GetBytes("8080808080808080");

            //string decriptedFromJavascript2 = string.Empty;

            //if (!string.IsNullOrEmpty(cipherText))
            //{


            var keybytes = Encoding.UTF8.GetBytes(key1);
            var iv = Encoding.UTF8.GetBytes(key1);

            var encrypted = Convert.FromBase64String(cipherText);
            var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
            //    decriptedFromJavascript2 = decriptedFromJavascript.ToString();
            //}

            return string.Format(decriptedFromJavascript);
        }

        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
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
                rijAlg.KeySize = 128;
                rijAlg.BlockSize = 128;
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
                catch (Exception ex)
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }

        public string GetLoginClientLogo()
        {
            string _ReturnValue = "";
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_GetLoginClientLogo");
            if (ds.Tables[0].Rows.Count > 0)
            {
                _ReturnValue = ds.Tables[0].Rows[0]["Logo"].ToString();
            }

            return _ReturnValue;
        }
    }
}
