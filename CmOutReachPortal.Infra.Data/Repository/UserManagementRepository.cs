using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class UserManagementRepository : IUserManagementRepository
    {
        public IConfiguration _Configuration { get; }

        private CmOutReachPortalDbContext _dbContext;
        public UserManagementRepository(IConfiguration configuration, CmOutReachPortalDbContext dbContext)
        {
            _Configuration = configuration;
            _dbContext = dbContext;
        }

        public UserManagementData GetUserData(int UserID)
        {
            #region 'Call SP'
            string strconn = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@intUserId", SqlDbType.Int);
            sqlParameters[0].Value = UserID;

            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "[dbo].[usp_GetUserList]", sqlParameters);
            #endregion

            UserManagementData obj = new UserManagementData();
            List<UserManagement> userManagementList = new List<UserManagement>();

            #region 'Table With User Data'
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var data = new UserManagement();

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["intUserId"].ToString()))
                        data.UserId = Convert.ToInt32(ds.Tables[0].Rows[i]["intUserId"].ToString());
                    else
                        data.UserId = 0;
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrLoginName"].ToString()))
                        data.LoginName = ds.Tables[0].Rows[i]["vcrLoginName"].ToString();
                    else
                        data.LoginName = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrFirstName"].ToString()))
                        data.FirstName = ds.Tables[0].Rows[i]["vcrFirstName"].ToString();
                    else
                        data.FirstName = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrLastName"].ToString()))
                        data.LastName = ds.Tables[0].Rows[i]["vcrLastName"].ToString();
                    else
                        data.LastName = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrStatus"].ToString()))
                        data.Status = ds.Tables[0].Rows[i]["vcrStatus"].ToString();
                    else
                        data.Status = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrEmail"].ToString()))
                        data.Email = ds.Tables[0].Rows[i]["vcrEmail"].ToString();
                    else
                        data.Email = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrPassword"].ToString()))
                        data.Password = ds.Tables[0].Rows[i]["vcrPassword"].ToString();
                    else
                        data.Password = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["Roles"].ToString()))
                        data.Roles = ds.Tables[0].Rows[i]["Roles"].ToString();
                    else
                        data.Roles = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["RoleIds"].ToString()))
                        data.RoleIds = ds.Tables[0].Rows[i]["RoleIds"].ToString().Replace(" ", "");
                    else
                        data.RoleIds = "";

                    userManagementList.Add(data);
                }
            }
            #endregion

            obj.UserManagementList = userManagementList;

            return obj;
        }

        public string AddUpdateUserDetails(AddUpdateUser addUpdateUser)
        {
            string result = string.Empty;
            string strconn = _dbContext.GetConn("ClientDatabase");
            #region 'Call SP'
            SqlParameter[] sqlParameters = new SqlParameter[9];
            sqlParameters[0] = new SqlParameter("@intUserId", SqlDbType.Int);
            sqlParameters[0].Value = addUpdateUser.UserId;
            sqlParameters[1] = new SqlParameter("@vcrFirstName", SqlDbType.VarChar);
            sqlParameters[1].Value = addUpdateUser.FirstName;
            sqlParameters[2] = new SqlParameter("@vcrLastName", SqlDbType.VarChar);
            sqlParameters[2].Value = addUpdateUser.LastName;
            sqlParameters[3] = new SqlParameter("@vcrLoginName", SqlDbType.VarChar);
            sqlParameters[3].Value = addUpdateUser.LoginName;
            sqlParameters[4] = new SqlParameter("@vcrStatus", SqlDbType.VarChar);
            sqlParameters[4].Value = addUpdateUser.Status;
            sqlParameters[5] = new SqlParameter("@vcrEmail", SqlDbType.VarChar);
            sqlParameters[5].Value = addUpdateUser.Email;
            sqlParameters[6] = new SqlParameter("@vcrPassword", SqlDbType.VarChar);
            sqlParameters[6].Value = addUpdateUser.Password;
            sqlParameters[7] = new SqlParameter("@Roles", SqlDbType.VarChar);
            sqlParameters[7].Value = addUpdateUser.Roles;
            sqlParameters[8] = new SqlParameter("@intAddedByUserId", SqlDbType.Int);
            sqlParameters[8].Value = addUpdateUser.AddedByUserId;


            DataSet ds = SqlHelper.ExecuteDataset(strconn, CommandType.StoredProcedure, "[dbo].[usp_AddUpdateUser]", sqlParameters);
            #endregion

            #region 'Table With User Data'
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Result"].ToString()))
                {
                    result = ds.Tables[0].Rows[0]["Result"].ToString();
                }
            }
            #endregion

            return result;
        }
    }
}
