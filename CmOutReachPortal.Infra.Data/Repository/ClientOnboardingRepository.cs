using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
//using Microsoft.AspNetCore.Mvc.Rendering;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class ClientOnboardingRepository : IClientOnboardingRepository
    {
        private CmOutReachPortalDbContext _dbContext;
        public IConfiguration _Configuration { get; }

        public ClientOnboardingRepository(IConfiguration configuration, CmOutReachPortalDbContext dbContext)
        {
            _Configuration = configuration;
            _dbContext = dbContext;
        }

        public ClientOnboardingSaveResult SaveClientOnboardingData(List<ClientOnboardingRecord> Records, List<ClientOnboardingfiledetails> filedetails, int userid, string action, List<ClientOnboardingJsonfiletobedeleteddetails> filetodeletedb, string entityid, SaveCaptureData[] obj)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            ClientOnboardingSaveResult res = new ClientOnboardingSaveResult();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            if (Records != null)
            {
                dt = ToDataTable(Records);
            }


            if (filedetails != null)
            {
                dt1 = ToDataTable(filedetails);
            }

            if (filetodeletedb != null)
            {
                dt2 = ToDataTable(filetodeletedb);
            }


            if (obj.Length > 0)
            {
                dt3 = ConvertToDataTable(obj);
            }
            else
            {
                dt3 = new DataTable();
                dt3.Columns.Add("intAttributeID", typeof(int));
                dt3.Columns.Add("intCaseOutreachCycleID", typeof(int));
                dt3.Columns.Add("PresentValue", typeof(string));
                dt3.Columns.Add("UpdatedValue", typeof(string));
                dt3.Columns.Add("OutreachValue", typeof(string));
                dt3.Columns.Add("SectionID", typeof(int));
                dt3.Columns.Add("RowID", typeof(int));
                dt3.Columns.Add("IsMultiple", typeof(bool));
                dt3.Columns.Add("RequirementTransId", typeof(int));
                dt3.Columns.Add("intActionStatus", typeof(int));
                dt3.Columns.Add("intCaseRequirementTransOutreachCycleID", typeof(int));


            }
            //}
            try
            {

                SqlParameter[] sqlParameters = new SqlParameter[7];
                sqlParameters[0] = new SqlParameter("@intuserid", SqlDbType.Int);
                sqlParameters[0].Value = userid;
                sqlParameters[1] = new SqlParameter("@pendingrequirementdetails", SqlDbType.Structured);
                sqlParameters[1].TypeName = "[dbo].[PendingRequirementSave]";
                sqlParameters[1].Value = dt;
                sqlParameters[2] = new SqlParameter("@documentlist", SqlDbType.Structured);
                sqlParameters[2].TypeName = "[dbo].[PendingRequirementDocumentSave]";
                sqlParameters[2].Value = dt1;
                sqlParameters[3] = new SqlParameter("@action", SqlDbType.VarChar);
                sqlParameters[3].Value = action;
                sqlParameters[4] = new SqlParameter("@SaveCaptureData", SqlDbType.Structured);
                sqlParameters[4].TypeName = "[dbo].[tblSaveClientOutreachCaptureData]";
                sqlParameters[4].Value = dt3;
                sqlParameters[5] = new SqlParameter("@entityid", SqlDbType.Int);
                sqlParameters[5].Value = Convert.ToInt32(entityid);
                sqlParameters[6] = new SqlParameter("@documentdeletelist", SqlDbType.Structured);
                sqlParameters[6].TypeName = "[dbo].[PendingRequirementDocumentDeleted]";
                sqlParameters[6].Value = dt2;


                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_SavePendingRequirements]", sqlParameters);
                //DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_SavePendingRequirements_Baird_Nikhil]", sqlParameters);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
                }
                else
                {
                    res.error = "dataset returned null in usp_SavePendingRequirements_Baird sp ";
                }

            }
            catch (Exception ex)
            {
                res.error = ex.Message.ToString();
            }

            return res;
        }

        public DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties by using reflection   
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names  
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {

                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        public DataTable ConvertToDataTable(SaveCaptureData[] obj)
        {
            // Create a new DataTable
            DataTable dt = new DataTable();

            // Add columns based on the properties of SaveCaptureData

            dt.Columns.Add("intAttributeID", typeof(int));
            dt.Columns.Add("intCaseOutreachCycleID", typeof(int));
            dt.Columns.Add("PresentValue", typeof(string));
            dt.Columns.Add("UpdatedValue", typeof(string));
            dt.Columns.Add("OutreachValue", typeof(string));
            dt.Columns.Add("SectionID", typeof(int));
            dt.Columns.Add("RowID", typeof(int));
            dt.Columns.Add("IsMultiple", typeof(bool));
            dt.Columns.Add("RequirementTransId", typeof(int));
            dt.Columns.Add("intActionStatus", typeof(int));
            dt.Columns.Add("intCaseRequirementTransOutreachCycleID", typeof(int));


            // Iterate over the array and add each SaveCaptureData object as a row
            foreach (var item in obj)
            {
                DataRow row = dt.NewRow();

                row["intAttributeID"] = item.intAttributeID;
                row["intCaseOutreachCycleID"] = item.intCaseOutreachCycleID;
                row["PresentValue"] = item.PresentValue;
                row["UpdatedValue"] = item.UpdatedValue;
                row["OutreachValue"] = item.OutreachValue;
                row["SectionID"] = item.SectionID;
                row["RowID"] = item.RowID;
                row["IsMultiple"] = item.IsMultiple;
                row["RequirementTransId"] = item.RequirementTransId;
                row["intActionStatus"] = item.intActionStatus;
                row["intCaseRequirementTransOutreachCycleID"] = item.intCaseRequirementTransOutreachCycleID;

                // Add the row to the DataTable
                dt.Rows.Add(row);
            }
            return dt;
        }

        //public List<(string Value, string Text)> GetCountryList()
        //{
        //    DataSet ds = SqlHelper.ExecuteDataset( _dbContext.GetConn("ClientDatabase"),CommandType.StoredProcedure, "USP_GetDropDownDetailsForOnboarding");

        //    var list = new List<(string, string)>();

        //    foreach (DataRow row in ds.Tables[2].Rows)
        //    {
        //        list.Add((
        //            row["intCountryID"].ToString(),
        //            row["vcrCountry"].ToString()
        //        ));
        //    }
        //    return list;
        //}

        //public ClientOnboardingLoadResult LoadClientOnboardingData(int userid, int intCaseID, int entityid)
        //{
        //    string connstr = _dbContext.GetConn("ClientDatabase");

        //    SqlParameter[] sqlParameters = new SqlParameter[3];
        //    sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int) { Value = intCaseID };
        //    //sqlParameters[1] = new SqlParameter("@intuserid", SqlDbType.Int) { Value = userid };
        //    sqlParameters[2] = new SqlParameter("@entityid", SqlDbType.Int) { Value = entityid };

        //    DataSet ds = SqlHelper.ExecuteDataset(connstr,CommandType.StoredProcedure, "[dbo].[usp_GetClientInformation_Baird]", sqlParameters);

        //    ClientOnboardingLoadResult result = new ClientOnboardingLoadResult
        //    {
        //        Attributes = new List<ClientOnboardingAttribute>()
        //    };

        //    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //    {
        //        foreach (DataRow row in ds.Tables[0].Rows)
        //        {
        //            result.Attributes.Add(new ClientOnboardingAttribute
        //            {
        //                intAttributeID = Convert.ToInt32(row["intAttributeID"]),
        //                UpdatedValue = Convert.ToString(row["vcrOutreachValue"]),
        //                RowID = Convert.ToInt32(row["intRowNo"]),
        //                RequirementTransId = 0
        //            });
        //        }
        //    }
        //    return result;
        //}

        public ClientOnboardingLoadResult LoadClientOnboardingData(int userid, int intCaseID, int entityid)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");

            SqlParameter[] sqlParameters = new SqlParameter[2];

            sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int)
            {
                Value = intCaseID
            };

            sqlParameters[1] = new SqlParameter("@entityid", SqlDbType.Int)
            {
                Value = entityid
            };

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetClientInformation]", sqlParameters);

            ClientOnboardingLoadResult result = new ClientOnboardingLoadResult
            {
                Attributes = new List<ClientOnboardingAttribute>(),
                Comments = new List<ClientRequirementComment>(),
                Documents = new List<ClientRequirementDocument>()
            };

            // Attributes
            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    result.Attributes.Add(new ClientOnboardingAttribute
                    {
                        intAttributeID = Convert.ToInt32(row["intAttributeID"]),
                        UpdatedValue = Convert.ToString(row["vcrOutreachValue"]),
                        RowID = Convert.ToInt32(row["intRowNo"]),
                        RequirementTransId = Convert.ToInt32(row["intCaseRequirementTransID"]),
                        intCaseRequirementID = Convert.ToInt32(row["intCaseRequirementID"]),
                    });
                }
            }

            // Comments
            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    result.Comments.Add(new ClientRequirementComment
                    {

                        RequirementId = Convert.ToInt32(row["intCaseRequirementID"]),
                        ClientComment = Convert.ToString(row["vcrClientcomment"]),
                        Admincomment = Convert.ToString(row["vcrAdmincomment"]),
                        RequirementTransId = Convert.ToInt32(row["CaseRequirementTransID"]),
                        RequirementName = Convert.ToString(row["RequirementName"]),
                        RequirementDetail = Convert.ToString(row["RequirementDetail"])
                    });
                }
            }

            //Documents
            if (ds.Tables.Count > 2)
            {
                foreach (DataRow row in ds.Tables[2].Rows)
                {
                    result.Documents.Add(new ClientRequirementDocument
                    {
                        RequirementId = Convert.ToInt32(row["intCaseRequirementID"]),
                        DocumentName = Convert.ToString(row["vcrDocumentName"])
                    });
                }
            }
            if (ds.Tables.Count > 3)
            {
                result.intEntityStatusID = Convert.ToInt32(ds.Tables[3].Rows[0][0]);                       
                    
            }
            

            return result;
        }
        public List<MasterValues> GetallMasterValues()
        {


            string connstr = _dbContext.GetConn("ClientDatabase");


            DataSet ds = SqlHelper.ExecuteDataset(
                connstr,
                CommandType.StoredProcedure,
                "USP_GetMasterValues"
            );

            List<MasterValues> lst = new List<MasterValues>();

            if (ds?.Tables.Count > 0)
            {

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    // Safely parse integers
                    int id = row["intMasterValueID"] != DBNull.Value && int.TryParse(row["intMasterValueID"].ToString(), out int tempID)
                        ? tempID
                        : 0;

                    int attributeID = row["intAttributeID"] != DBNull.Value && int.TryParse(row["intAttributeID"].ToString(), out int tempAttrID) && tempAttrID != 0
                        ? tempAttrID
                        : id; // fallback to ID if AttributeID is null or 0

                    int parentID = row["intParentAttributeID"] != DBNull.Value && int.TryParse(row["intParentAttributeID"].ToString(), out int tempParentID)
                        ? tempParentID
                        : 0;

                    string value = row["vcrValue"] != DBNull.Value
                        ? row["vcrValue"].ToString()
                        : string.Empty; // fallback to empty string

                    lst.Add(new MasterValues
                    {
                        ID = id,
                        AttributeID = attributeID,
                        ParentAttributeID = parentID,
                        Values = value
                    });
                }



            }
            return lst;
        }


        public RequirementDetails GetRequirmentDetails(int intCaseID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int) { Value = intCaseID };

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetRequirmentDetails_Baird]", sqlParameters);
            RequirementDetails result = new RequirementDetails
            {
                MasterValues = new List<MasterValues>(),
                TransID = new List<CaseRequirementTransIDs>()
            };
            result.MasterValues = GetallMasterValues();

            //Documents
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    result.TransID.Add(new CaseRequirementTransIDs
                    {
                        RequirementTransId = Convert.ToInt32(row["intCaseRequirementTransID"]),
                        intCaseRequirementID = Convert.ToInt32(row["intRequirementID"]),
                    });
                }
            }

            return result;
        }
        public string DeleteMultiAttributeRow(int rowID, int EntityID, int intRequirementID)
        {

            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[3];
            sqlParameters[0] = new SqlParameter("@intRowID", SqlDbType.Int);
            sqlParameters[0].Value = rowID;
            sqlParameters[1] = new SqlParameter("@intEntityID", SqlDbType.Int);
            sqlParameters[1].Value = EntityID;
            sqlParameters[2] = new SqlParameter("@intRequirementID", SqlDbType.Int);
            sqlParameters[2].Value = intRequirementID;

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_DeleteMultiAttributeRow]", sqlParameters);
            return "Success";
        }
        public List<AttributeControls> GetDerivedValues(int intID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arrParams = new SqlParameter[1];
            arrParams[0] = new SqlParameter("@intParentID", SqlDbType.Int);
            arrParams[0].Value = intID;

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[Usp_GetDeriveValues]", arrParams);

            List<AttributeControls> lstChildAttribute = new List<AttributeControls>();

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    AttributeControls attributeControl = new AttributeControls
                    {
                        intAttributeID = Convert.ToInt32(row["intParentAttributeID"]),
                        VcrFieldCaption = row["vcrValue"].ToString(),
                        intid = Convert.ToInt32(row["intMasterValueID"])
                    };

                    lstChildAttribute.Add(attributeControl);
                }
            }

            return lstChildAttribute;


        }
        public void InsertClientOnboardingPdf(int entityId, int requirementId, string fileName, int userId)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");

            SqlParameter[] sqlParameters = new SqlParameter[4];

            sqlParameters[0] = new SqlParameter("@entityId", SqlDbType.Int);
            sqlParameters[0].Value = entityId;

            sqlParameters[1] = new SqlParameter("@requirementId", SqlDbType.Int);
            sqlParameters[1].Value = requirementId;

            sqlParameters[2] = new SqlParameter("@fileName", SqlDbType.VarChar);
            sqlParameters[2].Value = fileName;

            sqlParameters[3] = new SqlParameter("@userId", SqlDbType.Int);
            sqlParameters[3].Value = userId;

            SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "[dbo].[usp_InsertClientOnboardingPdf]", sqlParameters);
        }
    }
}
