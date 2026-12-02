using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Collections.Specialized.BitVector32;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class PendingRequirementRepository : IPendingRequirementRepository
    {
        private CmOutReachPortalDbContext _dbContext;
        public IConfiguration _Configuration { get; }



        public PendingRequirementRepository(IConfiguration configuration, CmOutReachPortalDbContext dbContext)
        {
            _Configuration = configuration;
            _dbContext = dbContext;
        }

        public PendingRequirement GetPendingRequirementData(int UserID)
        {
            #region 'Call SP'
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@intUserId", SqlDbType.Int);
            sqlParameters[0].Value = UserID;

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetEntityList]", sqlParameters);
            #endregion

            PendingRequirement lstdata = new PendingRequirement();

            #region 'Table With User Data'
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstdata.pendingRequirementLists = new List<PendingRequirementLists>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var data = new PendingRequirementLists();

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["EntityId"].ToString()))
                        data.EntityId = ds.Tables[0].Rows[i]["EntityId"].ToString();
                    else
                        data.EntityId = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["intCaseID"].ToString()))
                        data.intCaseID = Convert.ToInt32(ds.Tables[0].Rows[i]["intCaseID"]);
                    //else
                    //data.intCaseID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrUniqueID"].ToString()))
                        data.vcrUniqueID = ds.Tables[0].Rows[i]["vcrUniqueID"].ToString();
                    else
                        data.vcrUniqueID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["LegalName"].ToString()))
                        data.LegalName = ds.Tables[0].Rows[i]["LegalName"].ToString();
                    else
                        data.LegalName = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["RequirementDueDate"].ToString()))
                        data.RequirementDueDate = ds.Tables[0].Rows[i]["RequirementDueDate"].ToString();
                    else
                        data.RequirementDueDate = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["RegistrationType"].ToString()))
                        data.RegistrationType = ds.Tables[0].Rows[i]["RegistrationType"].ToString();
                    else
                        data.RegistrationType = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["Country"].ToString()))
                        data.Country = ds.Tables[0].Rows[i]["Country"].ToString();
                    else
                        data.Country = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["Jurisdiction"].ToString()))
                        data.Jurisdiction = ds.Tables[0].Rows[i]["Jurisdiction"].ToString();
                    else
                        data.Jurisdiction = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["StatusID"].ToString()))
                        data.StatusID = ds.Tables[0].Rows[i]["StatusID"].ToString();
                    else
                        data.StatusID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["Status"].ToString()))
                        data.Status = ds.Tables[0].Rows[i]["Status"].ToString();
                    else
                        data.Status = "";

                    data.Count = 0;
                    if (ds.Tables[1].Rows.Count > 0)
                    {
                        var filter = ds.Tables[1].AsEnumerable().
                       Where(x => x.Field<string>("vcrUniqueID") == data.vcrUniqueID).ToList();
                        if (filter.Count > 0)
                        {
                            data.Count = Convert.ToInt32(filter.ToList()[0]["COunt"]);
                        }
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["DueDateStatus"].ToString()))
                        data.DueDateStatus = ds.Tables[0].Rows[i]["DueDateStatus"].ToString();
                    else
                        data.DueDateStatus = "";

                    lstdata.pendingRequirementLists.Add(data);
                }
            }

            //if (ds.Tables[1].Rows.Count > 0)
            //{
            //    lstdata.pendingReuirementCountList = new List<PendingReuirementCountList>();
            //    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            //    {
            //        var data = new PendingReuirementCountList();

            //        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CSID"].ToString()))
            //            data.CSID = ds.Tables[1].Rows[i]["CSID"].ToString();
            //        else
            //            data.CSID = "";
            //        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["DisplayCSID"].ToString()))
            //            data.DisplayCSID = ds.Tables[1].Rows[i]["DisplayCSID"].ToString();
            //        else
            //            data.DisplayCSID = "";
            //        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["Count"].ToString()))
            //            data.Count = ds.Tables[1].Rows[i]["Count"].ToString();
            //        else
            //            data.Count = "";
            //    }
            //}

            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[2].Rows[0]["OutReachPurpose"].ToString()))
                    lstdata.OutReachPurpose = ds.Tables[2].Rows[0]["OutReachPurpose"].ToString();
                else
                    lstdata.OutReachPurpose = "";
            }
            #endregion





            return lstdata;
        }

        public EntityProcessHistoryList GetEntityProcessHistoryData(int UserID, string vcrUniqueID)
        {
            #region 'Call SP'
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@intUserId", SqlDbType.Int);
            sqlParameters[0].Value = UserID;
            sqlParameters[1] = new SqlParameter("@vcrUniqueID", SqlDbType.VarChar, 500);
            sqlParameters[1].Value = vcrUniqueID;

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetEntityProcessHistory]", sqlParameters);
            #endregion

            EntityProcessHistoryList lstdata = new EntityProcessHistoryList();

            #region 'Table With User Data'
            if (ds.Tables[0].Rows.Count > 0)
            {
                lstdata.entityProcessHistory = new List<EntityProcessHistory>();
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    var data = new EntityProcessHistory();

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["SentTo"].ToString()))
                        data.SentTo = ds.Tables[0].Rows[i]["SentTo"].ToString();
                    else
                        data.SentTo = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["MailID"].ToString()))
                        data.MailID = ds.Tables[0].Rows[i]["MailID"].ToString();
                    else
                        data.MailID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["EntityID"].ToString()))
                        data.EntityID = ds.Tables[0].Rows[i]["EntityID"].ToString();
                    else
                        data.EntityID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["CreatedOn"].ToString()))
                        data.CreatedOn = ds.Tables[0].Rows[i]["CreatedOn"].ToString();
                    else
                        data.CreatedOn = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["SentOn"].ToString()))
                        data.SentOn = ds.Tables[0].Rows[i]["SentOn"].ToString();
                    else
                        data.SentOn = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["intCaseID"].ToString()))
                        data.intCaseID = ds.Tables[0].Rows[i]["intCaseID"].ToString();
                    else
                        data.intCaseID = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["vcrUniqueID"].ToString()))
                        data.vcrUniqueID = ds.Tables[0].Rows[i]["vcrUniqueID"].ToString();
                    else
                        data.vcrUniqueID = "";

                    lstdata.entityProcessHistory.Add(data);
                }
            }

            return lstdata;
            #endregion
        }

        public PendingRequirementDataList PendingRequirementDataList(int UserID, int intCaseID, int entityid, bool forPreview = false)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            PendingRequirementDataList obj = new PendingRequirementDataList();
            List<PendingRequirementList> PendingRequirementList = new List<PendingRequirementList>();
            List<DocumentList> DocumentList = new List<DocumentList>();
            SqlParameter[] sqlParameters = new SqlParameter[4];
            sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int);
            sqlParameters[0].Value = intCaseID;
            sqlParameters[1] = new SqlParameter("@intuserid", SqlDbType.Int);
            sqlParameters[1].Value = UserID;
            sqlParameters[2] = new SqlParameter("@entityid", SqlDbType.Int);
            sqlParameters[2].Value = entityid;
            sqlParameters[3] = new SqlParameter("@forPreview", SqlDbType.Bit);
            sqlParameters[3].Value = forPreview;
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetPendingRequirements]", sqlParameters);



            #region 'Table With Pending Req Data'
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["intCaseID"].ToString()))
                    obj.intCaseID = Convert.ToInt32(ds.Tables[0].Rows[0]["intCaseID"]);
                //else
                //    obj.intCaseID = "";

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vcrUniqueID"].ToString()))
                    obj.vcrUniqueID = ds.Tables[0].Rows[0]["vcrUniqueID"].ToString();
                else
                    obj.vcrUniqueID = "";

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["LegalName"].ToString()))
                    obj.LegalName = ds.Tables[0].Rows[0]["LegalName"].ToString();
                else
                    obj.LegalName = "";

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ElectronicSubmissionDeclaration"].ToString()))
                    obj.ElectronicSubmissionDeclaration = ds.Tables[0].Rows[0]["ElectronicSubmissionDeclaration"].ToString();
                else
                    obj.ElectronicSubmissionDeclaration = "";


                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ElectronicRecipientStatement"].ToString()))
                    obj.ElectronicRecipientStatement = ds.Tables[0].Rows[0]["ElectronicRecipientStatement"].ToString();
                else
                    obj.ElectronicRecipientStatement = "";


                if (Convert.ToInt32(ds.Tables[0].Rows[0]["EntityStatusId"]) > 0)
                    obj.EntityStatusId = Convert.ToInt32(ds.Tables[0].Rows[0]["EntityStatusId"]);
                else
                    obj.EntityStatusId = -1;
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PendingRequirementList p = new PendingRequirementList();

                    if (Convert.ToInt32(ds.Tables[1].Rows[i]["CasePendingRequirementID"]) > 0)
                        p.CasePendingRequirementID = Convert.ToInt32(ds.Tables[1].Rows[i]["CasePendingRequirementID"]);
                    else
                        p.CasePendingRequirementID = -1;

                    if (Convert.ToInt32(ds.Tables[1].Rows[i]["CaseRequirementTransID"]) > 0)
                        p.CaseRequirementID = Convert.ToInt32(ds.Tables[1].Rows[i]["CaseRequirementTransID"]);
                    else
                        p.CaseRequirementID = -1;

                    if (Convert.ToInt32(ds.Tables[1].Rows[i]["RequirementStatusID"]) > 0)
                        p.RequirementStatusID = Convert.ToInt32(ds.Tables[1].Rows[i]["RequirementStatusID"]);
                    else
                        p.RequirementStatusID = -1;


                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["RequirementName"].ToString()))
                        p.RequirementName = ds.Tables[1].Rows[i]["RequirementName"].ToString();
                    else
                        p.RequirementName = "";

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["RequirementDetail"].ToString()))
                        p.RequirementDetail = ds.Tables[1].Rows[i]["RequirementDetail"].ToString();
                    else
                        p.RequirementDetail = "";

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["Comment"].ToString()))
                        p.Comment = ds.Tables[1].Rows[i]["Comment"].ToString();
                    else
                        p.Comment = "";

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["ClientComment"].ToString()))
                        p.ClientComment = ds.Tables[1].Rows[i]["ClientComment"].ToString();
                    else
                        p.ClientComment = "";

                    if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["AcceptableDocument"].ToString()))
                        p.AcceptableDocument = ds.Tables[1].Rows[i]["AcceptableDocument"].ToString();
                    else
                        p.AcceptableDocument = "";

                    PendingRequirementList.Add(p);
                }

            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                {
                    DocumentList d = new DocumentList();

                    if (Convert.ToInt32(ds.Tables[2].Rows[i]["DocumentID"]) > 0)
                        d.DocumentID = Convert.ToInt32(ds.Tables[2].Rows[i]["DocumentID"]);
                    else
                        d.DocumentID = -1;

                    if (Convert.ToInt32(ds.Tables[2].Rows[i]["CasePendingRequirementID"]) > 0)
                        d.CasePendingRequirementID = Convert.ToInt32(ds.Tables[2].Rows[i]["CasePendingRequirementID"]);
                    else
                        d.CasePendingRequirementID = -1;


                    if (!string.IsNullOrEmpty(ds.Tables[2].Rows[i]["DocumentName"].ToString()))
                        d.DocumentName = ds.Tables[2].Rows[i]["DocumentName"].ToString();
                    else
                        d.DocumentName = "";

                    DocumentList.Add(d);
                }
            }

            string vcrCaseRequirementTransIDs = "";
            if (ds.Tables.Count > 3)
            {
                vcrCaseRequirementTransIDs = Convert.ToString(ds.Tables[3].Rows[0]["vcrCaseRequirementTransIDs"]);
            }

            AttributeControls objAtt = new AttributeControls();
            List<AttributeControls> objAttList = new List<AttributeControls>();
            List<MasterValues> lstMastervalues = GetallMasterValues();//GetMastervalues(vcrCaseRequirementTransIDs);//Get Master values by Requirement id (By Anand)
            
            List<AssociateParties> lstAssociateParties = GetAssociateParty(vcrCaseRequirementTransIDs);

            if (ds.Tables.Count > 4)
            {
                DataTable dt = new DataTable();
                dt = ds.Tables[4];
                for (int i = 0; i < ds.Tables[4].Rows.Count; i++)
                {
                    objAtt = new AttributeControls();
                    objAtt.intSectionID = Convert.ToInt32(dt.Rows[i]["intSectionId"]);
                    objAtt.VcrFieldCaption = Convert.ToString(dt.Rows[i]["VcrFieldCaption"]);
                    objAtt.IntControlID = Convert.ToInt32(dt.Rows[i]["intControlId"]);
                    objAtt.RowID = Convert.ToInt32(dt.Rows[i]["intRowNo"]);
                    objAtt.StrControlGroupName = Convert.ToString(dt.Rows[i]["vcrControlGroupName"]);

                    objAtt.StrControlName = Convert.ToString(dt.Rows[i]["vcrControlName"]);

                    objAtt.intFieldID = Convert.ToInt32(dt.Rows[i]["intAttributeID"]);    //**DO NOT CORRECT THIS WE ARE USING intFieldID as intAttributeID In ALL HTML PAGE**//
                    objAtt.intAttributeID = Convert.ToInt32(dt.Rows[i]["intAttributeID"]);
                    objAtt.strPresentValue = Convert.ToString(dt.Rows[i]["vcrPresentvalue"]);
                    objAtt.strUpdatedValue = Convert.ToString(dt.Rows[i]["vcrUpdatedValue"]);
                    objAtt.isHeader = Convert.ToBoolean(dt.Rows[i]["isheader"] is DBNull ? false : dt.Rows[i]["isheader"]);
                    objAtt.bitMultiple = Convert.ToBoolean(dt.Rows[i]["bitMultiple"]);
                    objAtt.intParentID = Convert.ToInt32(dt.Rows[i]["IntParentID"]);
                    //objAtt.bitEdit = Convert.ToInt32(dt.Rows[i]["bitEdit"]); //Commented by swati
                    //objAtt.IsSourceConflict = Convert.ToBoolean(dt.Rows[i]["IsSourceConflict"]);
                    //objAtt.RAG = Convert.ToString(dt.Rows[i]["RAG"]);
                    objAtt.StrFieldName = Convert.ToString(dt.Rows[i]["vcrFieldName"]);
                    objAtt.isFieldUpdateOnly = Convert.ToBoolean(dt.Rows[i]["isFieldUpdateOnly"] is DBNull ? false : dt.Rows[i]["isFieldUpdateOnly"]);
                    objAtt.vcrControlJavascriptText = Convert.ToString(dt.Rows[i]["vcrControlJavascriptText"]);
                    objAtt.intCaseID = intCaseID;// Convert.ToInt32(dt.Rows[i]["IntCaseID"]);
                    //objAtt.isDummyReference = Convert.ToBoolean(dt.Rows[i]["isDummyReference"]);
                    //objAtt.IsCobaltAPIHit = Convert.ToBoolean(dt.Rows[i]["IsCobaltAPIHit"]); //Added by anand
                    //objAtt.IsHidden = Convert.ToBoolean(dt.Rows[i]["IsHidden"]);
                    //objAtt.bitIsMarkError = Convert.ToBoolean(dt.Rows[i]["bitIsMarkError"]);

                    objAtt.lstMaster = lstMastervalues.FindAll(m => m.ParentAttributeID == Convert.ToInt32(dt.Rows[i]["intAttributeID"]));//Bind the master value data from lstMastervalues (By Anand)
                    DataRow[] drAddedParties = dt.Select("vcrFieldName='vcrUniqueID' and intRowNo =" + objAtt.RowID);
                    if (drAddedParties.Length > 0)
                    {
                        objAtt.lstAssociateParties = lstAssociateParties.FindAll(m => m.Code != Convert.ToString(drAddedParties[0]["vcrUpdatedValue"]));
                    }
                    else
                    {
                        objAtt.lstAssociateParties = lstAssociateParties;
                    }

                    objAtt.intCaseDetailID = Convert.ToInt32(dt.Rows[i]["intCaseDetailID"]);
                    objAtt.intCaseRequirementTransID = Convert.ToInt32(dt.Rows[i]["intCaseRequirementTransID"]);

                    //objAtt.intMaxRowNo = (maxRowNo > 0) ? maxRowNo : objAtt.RowID; commented as not required for now
                    //if (objAtt.intFieldID == 0 || objAtt.intFieldID == 656)//Party and AlternateUniqueID{
                    //{
                    //    objAtt.lstScreeningOwner = dynamicControlBL.GetScreeningWIPEntity(intCaseID);
                    //}
                    if (dt.Columns.Contains("bitInitiateSelfScreening") && dt.Rows[i]["bitInitiateSelfScreening"] != DBNull.Value)
                    {
                        objAtt.IsInitiateSelfScreening = Convert.ToBoolean(dt.Rows[i]["bitInitiateSelfScreening"]);
                    }
                    if (dt.Columns.Contains("isReadOnlyAttribute") && dt.Rows[i]["isReadOnlyAttribute"] != DBNull.Value)
                    {
                        objAtt.IsReadOnlyAttribute = Convert.ToBoolean(dt.Rows[i]["isReadOnlyAttribute"]);
                    }
                    if (dt.Columns.Contains("bitReadOnly") && dt.Rows[i]["bitReadOnly"] != DBNull.Value)
                    {
                        objAtt.BitReadOnly = Convert.ToBoolean(dt.Rows[i]["bitReadOnly"]);
                    }
                    else
                    {
                        objAtt.BitReadOnly = false; // or some default/fallback value
                    }
                    objAtt.isDummyReference = Convert.ToBoolean(dt.Rows[i]["isDummyReference"]);

                    if (dt.Columns.Contains("intOureachActionStatus") && dt.Rows[i]["intOureachActionStatus"] != DBNull.Value)
                        objAtt.intActionstatus = Convert.ToInt32(dt.Rows[i]["intOureachActionStatus"]);

                    objAttList.Add(objAtt);

                }

            }


            obj.PendingRequirementList = PendingRequirementList;
            obj.DocumentList = DocumentList;

            PendingRequirementMaster pending = new PendingRequirementMaster();

            if (ds.Tables.Count > 5)
            {
                pending.intMaxRowno = Convert.ToInt32(ds.Tables[5].Rows[0][0].ToString());
                pending.intMinRowno = Convert.ToInt32(ds.Tables[5].Rows[0][1].ToString());
                pending.isDummyRefrence = Convert.ToBoolean(ds.Tables[5].Rows[0][2]);
            }

            pending.listAttribute = objAttList;
            pending.MasterValues = lstMastervalues; // GetallMasterValues();
            obj.RequirementMaster = pending;

            //PendingRequirmentMasterData pendingRequirmentMasters = new PendingRequirmentMasterData();
            //pendingRequirmentMasters.listAttribute = objAttList;
            //pendingRequirmentMasters.MasterValues = GetallMasterValues();

            //obj.pendingRequirmentMasters = pendingRequirmentMasters;
            #endregion

            return obj;
        }

        public PendingRequirementSaveResult SavePendingRequirementData(List<Record> Records, List<filedetails> filedetails, int userid, string action, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid, SaveCaptureData[] obj, int IsDummyRefrence)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            if (Records.Count > 0)
            {
                dt = ToDataTable(Records);
            }


            //if (filedetails.Count > 0)
            //{
            dt1 = ToDataTable(filedetails);
            dt2 = ToDataTable(filetodeletedb);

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

                SqlParameter[] sqlParameters = new SqlParameter[8];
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
                sqlParameters[4] = new SqlParameter("@documentdeletelist", SqlDbType.Structured);
                sqlParameters[4].TypeName = "[dbo].[PendingRequirementDocumentDeleted]";
                sqlParameters[4].Value = dt2;
                sqlParameters[5] = new SqlParameter("@SaveCaptureData", SqlDbType.Structured);
                sqlParameters[5].TypeName = "[dbo].[tblSaveClientOutreachCaptureData]";
                sqlParameters[5].Value = dt3;
                sqlParameters[6] = new SqlParameter("@entityid", SqlDbType.Int);
                sqlParameters[6].Value = Convert.ToInt32(entityid);
                sqlParameters[7] = new SqlParameter("@IsDummyRefrence", SqlDbType.Int);
                sqlParameters[7].Value = Convert.ToInt32(IsDummyRefrence);

                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_SavePendingRequirements]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
                }
                else
                {
                    res.error = "dataset returned null in usp_SavePendingRequirements sp ";
                }

            }
            catch (Exception ex)
            {
                res.error = ex.Message.ToString();
            }

            return res;
        }


        public PendingRequirementSaveResult SubmitPendingRequirementData(string UserName, string signeddate, string IDs, int userid)
        {
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            string connstr = _dbContext.GetConn("ClientDatabase");
            try
            {

                SqlParameter[] sqlParameters = new SqlParameter[4];
                sqlParameters[0] = new SqlParameter("@intuserid", SqlDbType.Int);
                sqlParameters[0].Value = userid;

                sqlParameters[1] = new SqlParameter("@signedby", SqlDbType.VarChar);
                sqlParameters[1].Value = UserName;
                sqlParameters[2] = new SqlParameter("@signeddate", SqlDbType.DateTime);
                sqlParameters[2].Value = Convert.ToDateTime(signeddate);
                sqlParameters[3] = new SqlParameter("@CasePendingRequirementID", SqlDbType.VarChar);
                sqlParameters[3].Value = IDs;

                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_SubmitPendingRequirement]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
                }
                else
                {
                    res.error = "dataset returned null in usp_SavePendingRequirements sp ";
                }

            }
            catch (Exception ex)
            {
                res.error = ex.Message.ToString();
            }

            return res;

        }

        public PendingRequirementSaveResult SavePendingRequirementDocs(List<filedetails> filedetails, int userid, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();

            dt = ToDataTable(filedetails);
            dt2 = ToDataTable(filetodeletedb);

            try
            {

                SqlParameter[] sqlParameters = new SqlParameter[4];
                sqlParameters[0] = new SqlParameter("@intuserid", SqlDbType.Int);
                sqlParameters[0].Value = userid;
                sqlParameters[1] = new SqlParameter("@documentlist", SqlDbType.Structured);
                sqlParameters[1].TypeName = "[dbo].[PendingRequirementDocumentSave]";
                sqlParameters[1].Value = dt;
                sqlParameters[2] = new SqlParameter("@documentdeletelist", SqlDbType.Structured);
                sqlParameters[2].TypeName = "[dbo].[PendingRequirementDocumentDeleted]";
                sqlParameters[2].Value = dt2;
                sqlParameters[3] = new SqlParameter("@entityid", SqlDbType.Int);
                sqlParameters[3].Value = Convert.ToInt32(entityid);
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_SavePendingRequirementDocs]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
                }
                else
                {
                    res.error = "dataset returned null in usp_SavePendingRequirementDocs sp ";
                }

                List<DocumentList> documents = new List<DocumentList>();

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        documents.Add(new DocumentList
                        {
                            DocumentID = Convert.ToInt32(row["intCasePendingRequirementDocumentID"]),
                            DocumentName = row["vcrDocumentName"].ToString(),
                            CasePendingRequirementID = Convert.ToInt32(row["intCasePendingRequirementID"])
                        });
                    }
                }
                res.doclist = documents;

            }
            catch (Exception ex)
            {
                res.error = ex.Message.ToString();
            }

            return res;

        }

        public PendingRequirementSaveResult DeletePendingRequirementDoc(int userid, int docid, int CasePendingRequirementID)
        {
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            string connstr = _dbContext.GetConn("ClientDatabase");
            try
            {

                SqlParameter[] sqlParameters = new SqlParameter[3];
                sqlParameters[0] = new SqlParameter("@intuserid", SqlDbType.Int);
                sqlParameters[0].Value = userid;
                sqlParameters[1] = new SqlParameter("@DocId", SqlDbType.Int);
                sqlParameters[1].Value = docid;
                sqlParameters[2] = new SqlParameter("@intCasePendingRequirementID", SqlDbType.Int);
                sqlParameters[2].Value = CasePendingRequirementID;


                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_DeletePendingRequirementsDoc]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
                }
                else
                {
                    res.error = "dataset returned null in DeletePendingRequirementDoc sp ";
                }

            }
            catch (Exception ex)
            {
                res.error = ex.Message.ToString();
            }

            return res;

        }
        public ChatHistory GetChatHistory(int intCasePendingRequirementID, int CaseRequirementTransID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            ChatHistory res = new ChatHistory();
            List<ChatHistoryDetails> chatHistoryDetails = new List<ChatHistoryDetails>();

            SqlParameter[] sqlParameters = new SqlParameter[2];
            sqlParameters[0] = new SqlParameter("@intCasePendingRequirementID", SqlDbType.Int);
            sqlParameters[0].Value = intCasePendingRequirementID;
            sqlParameters[1] = new SqlParameter("@intCaseRequirementTransID", SqlDbType.Int);
            sqlParameters[1].Value = CaseRequirementTransID;
            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetChatHistory]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["RequirementName"].ToString()))
                        res.RequirementName = ds.Tables[0].Rows[0]["RequirementName"].ToString();
                    else
                        res.RequirementName = "";

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["DateDisplay"].ToString()))
                        res.DateDisplay = ds.Tables[0].Rows[0]["DateDisplay"].ToString();
                    else
                        res.DateDisplay = "";

                }

                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        ChatHistoryDetails c = new ChatHistoryDetails();

                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["Comment"].ToString()))
                            c.Comment = ds.Tables[1].Rows[i]["Comment"].ToString();
                        else
                            c.Comment = "";

                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CommentFrom"].ToString()))
                            c.CommentFrom = ds.Tables[1].Rows[i]["CommentFrom"].ToString();
                        else
                            c.CommentFrom = "";

                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CommentBy"].ToString()))
                        {
                            c.CommentBy = ds.Tables[1].Rows[i]["CommentBy"].ToString();
                            string[] name = c.CommentBy.Split(" ");
                            string k = "";
                            for (int j = 0; j < name.Length; j++)
                            {

                                if (name[j].ToString() != "")
                                {
                                    k = k + name[j][0].ToString();
                                }
                            }
                            c.name = k;
                        }
                        else
                            c.CommentBy = "";

                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CommentDate"].ToString()))
                        {
                            string commentdate = ds.Tables[1].Rows[i]["CommentDate"].ToString();
                            string[] dd = commentdate.Split("/");
                            string datediff = ds.Tables[1].Rows[i]["Datediff"].ToString();
                            string commenttime = ds.Tables[1].Rows[i]["CommentTime"].ToString();
                            if (datediff != "")
                            {
                                c.CommentDate = commenttime + " , " + datediff;
                            }
                            else
                            {
                                if (dd[2].ToString() == DateTime.Now.Year.ToString())
                                    c.CommentDate = commenttime + " , " + dd[0] + " " + GetMonth(dd[1]);
                                else
                                    c.CommentDate = commenttime + " ," + dd[0] + " " + GetMonth(dd[1]) + " " + dd[2];
                            }

                        }
                        else
                            c.CommentDate = "";

                        chatHistoryDetails.Add(c);
                    }

                }

                res.chatHistoryDetails = chatHistoryDetails;
            }

            catch (Exception ex)
            {
                res.errormsg = ex.Message.ToString();
            }


            return res;
        }

        public ComplainceManagerUpdate GetSubmittedRecord(int entityid)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            ComplainceManagerUpdate cmu = new ComplainceManagerUpdate();
            List<ExternalCommentUpdate> ExternalCommentUpdate = new List<ExternalCommentUpdate>();
            List<FileUploadUpdate> FileUploadUpdate = new List<FileUploadUpdate>();
            List<MultiAttributeFileUploadUpdate> multiAttributeFileUploadUpdate = new List<MultiAttributeFileUploadUpdate>();
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@entityid", SqlDbType.Int);
            sqlParameters[0].Value = entityid;

            try
            {
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetSubmittedRecord]", sqlParameters);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["intCaseID"].ToString()))
                        cmu.intCaseID = Convert.ToInt32(ds.Tables[0].Rows[0]["intCaseID"]);
                    //else
                    //    cmu.intCaseID = ;

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["SignedBy"].ToString()))
                        cmu.SignedBy = ds.Tables[0].Rows[0]["SignedBy"].ToString();
                    else
                        cmu.SignedBy = "";
                }


                if (ds.Tables[1].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                    {
                        ExternalCommentUpdate e = new ExternalCommentUpdate();
                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["CaseRequirementTransID"].ToString()))
                            e.CaseRequirementTransID = Convert.ToInt32(ds.Tables[1].Rows[i]["CaseRequirementTransID"]);
                        else
                            e.CaseRequirementTransID = -1;

                        if (!string.IsNullOrEmpty(ds.Tables[1].Rows[i]["ClientComment"].ToString()))
                            e.ClientComment = ds.Tables[1].Rows[i]["ClientComment"].ToString();
                        else
                            e.ClientComment = "";
                        ExternalCommentUpdate.Add(e);
                    }

                }

                if (ds.Tables[2].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[2].Rows.Count; i++)
                    {
                        FileUploadUpdate f = new FileUploadUpdate();
                        if (!string.IsNullOrEmpty(ds.Tables[2].Rows[i]["CaseRequirementTransID"].ToString()))
                            f.CaseRequirementTransID = Convert.ToInt32(ds.Tables[2].Rows[i]["CaseRequirementTransID"]);
                        else
                            f.CaseRequirementTransID = -1;

                        if (!string.IsNullOrEmpty(ds.Tables[2].Rows[i]["DocumentName"].ToString()))
                            f.DocumentName = ds.Tables[2].Rows[i]["DocumentName"].ToString();
                        else
                            f.DocumentName = "";
                        FileUploadUpdate.Add(f);
                    }

                }

                if (ds.Tables[3].Rows.Count > 0)
                {
                    DataTable dtoutreachvalue = ds.Tables[3];

                    List<SaveCaptureData> list = dtoutreachvalue.AsEnumerable()
      .Select(row => new SaveCaptureData
      {
          RequirementTransId = row.Field<int>("intCaseRequirementTransID"),
          intCaseOutreachCycleID = row.Field<int>("intCaseOutreachCycleID"),
          intAttributeID = row.Field<int>("intAttributeID"),
          PresentValue = row.Field<string>("vcrPresentValue"),
          UpdatedValue = row.Field<string>("vcrUpdatedValue"),
          OutreachValue = row.Field<string>("vcrOutreachValue"),
          RowID = row.Field<int>("intRowNo"),
          IsMultiple = row.Field<bool?>("IsMultiple") ?? false,
          SectionID = row.Field<int>("intsectionID"),
          intActionStatus = row.Field<int>("intActionStatus") ,
          intCaseRequirementTransOutreachCycleID= row.Field<int>("intCaseRequirementTransOutreachCycleID")

      })
      .ToList();
                    cmu.SaveCaptureData = list;
                }

                if (ds.Tables[4].Rows.Count > 0)
                {
                    DataTable dtoutreachvalue = ds.Tables[4];

                    List<SaveOutreachTransRows> listtransrows = dtoutreachvalue.AsEnumerable()
      .Select(row => new SaveOutreachTransRows
      {
          intCaseID = row.Field<int>("intCaseID"),
          intCaseRequirementTransID = row.Field<int>("intCaseRequirementTransID"),
          RowNo = row.Field<int>("intRowNo"),
          vcrUniqueID = row.Field<string>("vcrUniqueID"),


      })
      .ToList();
                    cmu.SaveOutreachTransRows = listtransrows;
                }
                if (ds.Tables[5].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[5].Rows.Count; i++)
                    {
                        MultiAttributeFileUploadUpdate f = new MultiAttributeFileUploadUpdate();
                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["intRequirementTransID"].ToString()))
                            f.intRequirementTransID = Convert.ToInt32(ds.Tables[5].Rows[i]["intRequirementTransID"]);
                        else
                            f.intRequirementTransID = -1;

                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["vcrUniqueID"].ToString()))
                            f.vcrUniqueID = ds.Tables[5].Rows[i]["vcrUniqueID"].ToString();
                        else
                            f.vcrUniqueID = "";

                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["vcrFileName"].ToString()))
                            f.vcrFileName = ds.Tables[5].Rows[i]["vcrFileName"].ToString();
                        else
                            f.vcrFileName = "";

                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["DocumentName"].ToString()))
                            f.DocumentName = ds.Tables[5].Rows[i]["DocumentName"].ToString();
                        else
                            f.DocumentName = "";

                        if (ds.Tables[5].Rows[i]["bitIsDelete"] != DBNull.Value)
                            f.bitIsDelete = Convert.ToBoolean(ds.Tables[5].Rows[i]["bitIsDelete"]);
                        else
                            f.bitIsDelete = false;
                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["intCaseID"].ToString()))
                            f.intCaseID = Convert.ToInt32(ds.Tables[5].Rows[i]["intCaseID"]);
                        else
                            f.intCaseID = 0;

                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["intSectionID"].ToString()))
                            f.intSectionID = Convert.ToInt32(ds.Tables[5].Rows[i]["intSectionID"]);
                        else
                            f.intSectionID = 0;

                        if (!string.IsNullOrEmpty(ds.Tables[5].Rows[i]["intRowID"].ToString()))
                            f.intRowID = Convert.ToInt32(ds.Tables[5].Rows[i]["intRowID"]);
                        else
                            f.intRowID = 0;

                        multiAttributeFileUploadUpdate.Add(f);
                    }

                }

                cmu.ExternalCommentUpdate = ExternalCommentUpdate;
                cmu.FileUploadUpdate = FileUploadUpdate;
                cmu.MultiAttributeFileUploadUpdate = multiAttributeFileUploadUpdate;

            }
            catch (Exception ex)
            {
                cmu.errormsg = ex.Message.ToString();
            }

            return cmu;
        }

        public PendingRequirementDetailPopup GetPendingRequirementDetail(int CaseRequirementTransID)
        {
            PendingRequirementDetailPopup lst = new PendingRequirementDetailPopup();
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@intCaseRequirementTransID", SqlDbType.Int);
            sqlParameters[0].Value = CaseRequirementTransID;

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetPendingRequirementDetail]", sqlParameters);

            if (ds.Tables[0].Rows.Count > 0)
            {
                lst.RequirementDetail = ds.Tables[0].Rows[0]["RequirementDetail"].ToString();
                lst.AcceptableDocument = ds.Tables[0].Rows[0]["AcceptableDocument"].ToString();
                lst.StartDate = ds.Tables[0].Rows[0]["StartDate"].ToString();
                lst.DueDate = ds.Tables[0].Rows[0]["DueDate"].ToString();

            }

            return lst;
        }

        public DataSet GetExeDocumentsDetails(int EntityID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataSet result = new DataSet();
            try
            {

                SqlParameter[] arParams = new SqlParameter[2];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = EntityID;
                result = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetExeDocuments]", arParams);
            }

            catch (Exception ex)
            {
                //res.error = ex.Message.ToString();
                result.Tables[0].Columns[0].DefaultValue = ex.Message.ToString();
            }

            return result;



        }


        #region common functions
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

        public string GetMonth(string month)

        {
            string res = string.Empty;
            month = month.Trim();
            if (month == "1" || month == "01")
            {
                res = "Jan";
            }
            else if (month == "2" || month == "02")
            {
                res = "Feb";
            }
            else if (month == "3" || month == "03")
            {
                res = "Mar";
            }
            else if (month == "4" || month == "04")
            {
                res = "Apr";
            }
            else if (month == "5" || month == "05")
            {
                res = "May";
            }
            else if (month == "6" || month == "06")
            {
                res = "Jun";
            }
            else if (month == "7" || month == "07")
            {
                res = "Jul";
            }
            else if (month == "8" || month == "08")
            {
                res = "Aug";
            }
            else if (month == "9" || month == "09")
            {
                res = "Sep";
            }
            else if (month == "10")
            {
                res = "Oct";
            }
            else if (month == "11")
            {
                res = "Nov";
            }
            else if (month == "12")
            {
                res = "Dec";
            }

            return res;

        }
        public DataSet GetSecretKey()
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataSet objDS = new DataSet();
            string SecretKey = string.Empty;
            objDS = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_GetSecretKey");
            return objDS;
        }
        public string UpdateOutreachEntityStatus(int EntityID)
        {
            string result = string.Empty;
            try
            {
                string connstr = _dbContext.GetConn("ClientDatabase");

                SqlParameter[] arParams = new SqlParameter[2];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = EntityID;
                arParams[1] = new SqlParameter("@intStatus", SqlDbType.Int);
                arParams[1].Value = 3;
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_UpdateExeEntityStatus]", arParams);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        result = ds.Tables[0].Rows[0]["Result"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                //ExceptionLog("GetExeDocumentsDetails: " + ex.Message + " - " + ex.InnerException);
            }
            return result;
        }
        public string RollbackOutreachEntityStatus(int EntityID)
        {
            string response = string.Empty;
            try
            {
                string connstr = _dbContext.GetConn("ClientDatabase");

                SqlParameter[] arParams = new SqlParameter[1];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = EntityID;
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_RollbackUpdateExeEntityStatus]", arParams);
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        response = ds.Tables[0].Rows[0]["Result"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                //ExceptionLog("GetExeDocumentsDetails: " + ex.Message + " - " + ex.InnerException);
            }
            return response;

        }

        #endregion
        public List<MasterValues> GetMastervalues(string vcrCaseRequirementTransID)
        {
            DataTable objDT = GetMasterbyRequirementValues(vcrCaseRequirementTransID);
            var lst1 = objDT.AsEnumerable()
                    .Select(row => new MasterValues
                    {
                        ParentAttributeID = row.Field<int?>("intParentAttributeID") ?? 0,

                        AttributeID = (row.Field<int?>("intAttributeID") ?? 0) == 0
                                      ? row.Field<int>("intMasterValueID")
                                      : row.Field<int>("intAttributeID"),

                        Values = row.Field<string>("vcrValue"),

                        ID = row.Field<int>("intMasterValueID")
                    })
                    .ToList();

            return lst1;
        }
        public DataTable GetMasterbyRequirementValues(string vcrCaseRequirementTransID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arParams1 = new SqlParameter[1];
            arParams1[0] = new SqlParameter("@vcrCaseRequirementTransID", SqlDbType.VarChar);
            arParams1[0].Value = Convert.ToString(vcrCaseRequirementTransID);
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "USP_GetMasterValues", arParams1);

            return ds.Tables[0];
        }
        public List<AssociateParties> GetAssociateParty(string vcrCaseRequirementTransID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arParams = new SqlParameter[1];
            arParams[0] = new SqlParameter("@vcrCaseRequirementTransID", SqlDbType.VarChar);
            arParams[0].Value = Convert.ToString(vcrCaseRequirementTransID);

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_GetAssociatePartyListForOutreachedRequirement", arParams);
            DataTable objDT = ds.Tables[0];

            var lst1 = objDT.AsEnumerable()
         .Select(row => new AssociateParties
         {
             ParentAttributeID = row.Field<int?>("intParentAttributeID") ?? 0,

             AttributeID = (row.Field<int?>("intAttributeID") ?? 0) == 0
                           ? row.Field<int>("intMasterValueID")
                           : row.Field<int>("intAttributeID"),

             Values = row.Field<string>("vcrValue"),

             ID = row.Field<int>("intMasterValueID")
         })
         .ToList();

            return lst1;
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

            //if (ds?.Tables.Count > 0)
            //{

            //    foreach (DataRow row in ds.Tables[0].Rows)
            //    {
            //        // Safely parse integers
            //        int id = row["intMasterValueID"] != DBNull.Value && int.TryParse(row["intMasterValueID"].ToString(), out int tempID)
            //            ? tempID
            //            : 0;

            //        int attributeID = row["intAttributeID"] != DBNull.Value && int.TryParse(row["intAttributeID"].ToString(), out int tempAttrID) && tempAttrID != 0
            //            ? tempAttrID
            //            : id; // fallback to ID if AttributeID is null or 0

            //        int parentID = row["intParentAttributeID"] != DBNull.Value && int.TryParse(row["intParentAttributeID"].ToString(), out int tempParentID)
            //            ? tempParentID
            //            : 0;

            //        string value = row["vcrValue"] != DBNull.Value
            //            ? row["vcrValue"].ToString()
            //            : string.Empty; // fallback to empty string

            //        lst.Add(new MasterValues
            //        {
            //            ID = id,
            //            AttributeID = attributeID,
            //            ParentAttributeID = parentID,
            //            Values = value
            //        });
            //    }



            //}

            if (ds?.Tables.Count > 0)
            {
                lst = ds.Tables[0].AsEnumerable()
                    .Select(row =>
                    {
                        int id = row.Field<int?>("intMasterValueID") ?? 0;
                        int attrId = row.Field<int?>("intAttributeID") ?? 0;

                        return new MasterValues
                        {
                            ID = id,
                            AttributeID = attrId > 0 ? attrId : id,
                            ParentAttributeID = row.Field<int?>("intParentAttributeID") ?? 0,
                            Values = row.Field<string>("vcrValue") ?? string.Empty
                        };
                    })
                    .ToList();
            }
            return lst;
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
        public string DeleteMultiAttributeRow(int rowID, int EntityID, int isDummyRefrence, int intReqTransID)
        {

            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[4];
            sqlParameters[0] = new SqlParameter("@intRowID", SqlDbType.Int);
            sqlParameters[0].Value = rowID;
            sqlParameters[1] = new SqlParameter("@intEntityID", SqlDbType.Int);
            sqlParameters[1].Value = EntityID;
            sqlParameters[2] = new SqlParameter("@isDummyRefrence", SqlDbType.Int);
            sqlParameters[2].Value = isDummyRefrence;
            sqlParameters[3] = new SqlParameter("@intReqTransID", SqlDbType.Int);
            sqlParameters[3].Value = intReqTransID;
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_DeleteMultiAttributeRow]", sqlParameters);
            return "Success";
        }
        public ValidationErrorMsz ValidateRequirementEvidence(int intCaseID)
        {
            ValidationErrorMsz obj = new ValidationErrorMsz();
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] sqlParameters = new SqlParameter[1];
            sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int);
            sqlParameters[0].Value = intCaseID;


            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[USP_ValidateRequirementEvidence]", sqlParameters);
            if (ds != null && ds.Tables != null && ds.Tables.Count > 0)
            {
                obj = new ValidationErrorMsz();
                obj.vcrRequirementName = ds.Tables[0].Rows[0]["vcrRequirementName"].ToString();
                obj.Errormsg = ds.Tables[0].Rows[0]["ErrorMsg"].ToString();
            }

            return obj;

        }
        public List<ShowPartyDetails> GetShowPartyDetails(int intCaseID, string vcrUniqueID, bool isAddNewParty, bool isViewOnly, int intRequirementTransID ,int intRowno,int GetAllPartyFields)
        {

            ShowPartyDetails obj = new ShowPartyDetails();
            string connstr = _dbContext.GetConn("ClientDatabase");

            SqlParameter[] sqlParameters = new SqlParameter[7];
            sqlParameters[0] = new SqlParameter("@intCaseID", SqlDbType.Int);
            sqlParameters[0].Value = intCaseID;
            sqlParameters[1] = new SqlParameter("@vcrUniqueID", SqlDbType.VarChar);
            sqlParameters[1].Value = vcrUniqueID;
            sqlParameters[2] = new SqlParameter("@isAddNewParty", SqlDbType.Bit);
            sqlParameters[2].Value = isAddNewParty;
            sqlParameters[3] = new SqlParameter("@isViewOnly", SqlDbType.Bit);
            sqlParameters[3].Value = isViewOnly;
            sqlParameters[4] = new SqlParameter("@intRequirementTransID", SqlDbType.Int);
            sqlParameters[4].Value = intRequirementTransID;
            sqlParameters[5] = new SqlParameter("@GetAllPartyFields", SqlDbType.Int);
            sqlParameters[5].Value = GetAllPartyFields;
            sqlParameters[6] = new SqlParameter("@intRowno", SqlDbType.Int);
            sqlParameters[6].Value = intRowno;



            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[USP_ShowPartyDetailsbyUniqueID]", sqlParameters);
            DataTable objDT = ds.Tables[0];
            List<ShowPartyDetails> lst1 = objDT.AsEnumerable()
        .Select(row => new ShowPartyDetails
        {
            intSectionId = row.Field<int?>("intSectionId") ?? 0,
            vcrFieldName = row.Field<string>("vcrFieldName"),
            vcrFieldCaption = row.Field<string>("vcrFieldCaption"),
            intControlId = row.Field<int?>("intControlId") ?? 0,
            //intRowNo = row.Field<int?>("intRowNo") ?? 0,
            intAttributeID = row.Field<int?>("intAttributeID") ?? 0,
            vcrAnUpdatedValue = row.Field<string>("vcrAnUpdatedValue"),
            //isheader = row.Field<bool?>("isheader") ?? false,
            //intOrder = row.Field<int?>("intOrder") ?? 0,
            //bitMultiple = row.Field<bool?>("bitMultiple") ?? false,
            vcrControlJavascriptText = row.Field<string>("vcrControlJavascriptText"),
            vcrControlJavascriptEvent = row.Field<string>("vcrControlJavascriptEvent"),
            PartyOwnerCaseID = row.Field<string>("PartyOwnerCaseID"),
            vcrPartyOwnerUniqueID = row.Field<string>("vcrPartyOwnerUniqueID"),
            //intAutomationRowNumer = row.Field<int?>("intAutomationRowNumer") ?? 0,
            // vcrPresentValue = row.Field<string>("vcrPresentValue") ?? "",
            //  isViewOnly = row.Field<bool?>("isViewOnly") ?? false,
            // PartyUniqueID = row.Field<string>("PartyUniqueID"),
            // IsScreeningInProgress = row.Field<bool?>("IsScreeningInProgress") ?? false,
            //vcrExcludedUniqueID = row.Field<string>("vcrExcludedUniqueID"),
            //   vcrSourceType = row.Field<string>("vcrSourceType"),
            // vcrGCIPartyOwner = row.Field<string>("vcrGCIPartyOwner")
        })
        .ToList();

            return lst1;

        }
        public string SavePartyPopupData(SaveCaptureData[] objSave,int Clientid ,int EntityID, int intRowNo,int IsDummyReference)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string result = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                dt = ConvertToDataTable(objSave);

                SqlParameter[] arParams = new SqlParameter[5];
                arParams[0] = new SqlParameter("@intuserid", SqlDbType.Int);
                arParams[0].Value = Convert.ToInt32(Clientid);
                arParams[1] = new SqlParameter("@SaveCaptureData", SqlDbType.Structured);
                arParams[1].TypeName = "[dbo].[tblSaveClientOutreachCaptureData]";
                arParams[1].Value = dt;               
                arParams[2] = new SqlParameter("@entityid", SqlDbType.Int);
                arParams[2].Value = Convert.ToInt32(EntityID);
                arParams[3] = new SqlParameter("@intRowno", SqlDbType.Int);
                arParams[3].Value = Convert.ToInt32(intRowNo); 
                arParams[4] = new SqlParameter("@intIsDummyReference", SqlDbType.Int);
                arParams[4].Value = Convert.ToInt32(IsDummyReference);



                result = SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "[dbo].[usp_SavePartyPopupData]", arParams).ToString();
                result = "Success";
            }

            catch (Exception ex)
            {
                //res.error = ex.Message.ToString();
                result = ex.Message.ToString();
            }

            return result;
        }

        public DataSet GetAcknowledgement(int entityId)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arParams = new SqlParameter[1];
            arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
            arParams[0].Value = entityId;
            return SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetAcknowledgement]", arParams);
        }

        public string SaveAcknowledgement(int entityId, string ackDate, string ackName, string ackTitle)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string result = string.Empty;
            try
            {
                SqlParameter[] arParams = new SqlParameter[4];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = entityId;
                arParams[1] = new SqlParameter("@vcrAckDate", SqlDbType.DateTime);
                arParams[1].Value = DateTime.TryParse(ackDate, out DateTime parsedDate) ? (object)parsedDate : DBNull.Value;
                arParams[2] = new SqlParameter("@vcrAckName", SqlDbType.VarChar);
                arParams[2].Value = ackName ?? string.Empty;
                arParams[3] = new SqlParameter("@vcrAckTitle", SqlDbType.VarChar);
                arParams[3].Value = ackTitle ?? string.Empty;

                SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "[dbo].[usp_SaveAcknowledgement]", arParams);
                result = "Success";
            }
            catch (Exception ex)
            {
                result = ex.Message.ToString();
            }
            return result;
        }

        public string SaveEnvelopeId(int entityId, int caseId, string envelopeId, string signerEmail, int sentBy)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            string result = string.Empty;
            try
            {
                SqlParameter[] arParams = new SqlParameter[5];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = entityId;
                arParams[1] = new SqlParameter("@intCaseID", SqlDbType.Int);
                arParams[1].Value = caseId;
                arParams[2] = new SqlParameter("@vcrEnvelopeID", SqlDbType.NVarChar);
                arParams[2].Value = envelopeId ?? string.Empty;
                arParams[3] = new SqlParameter("@vcrSignerEmail", SqlDbType.NVarChar);
                arParams[3].Value = signerEmail ?? string.Empty;
                arParams[4] = new SqlParameter("@intSentBy", SqlDbType.Int);
                arParams[4].Value = sentBy;

                SqlHelper.ExecuteNonQuery(connstr, CommandType.StoredProcedure, "[dbo].[usp_SaveDocuSignEnvelopeId]", arParams);
                result = "Success";
            }
            catch (Exception ex)
            {
                result = ex.Message.ToString();
            }
            return result;
        }

        public string GetDocuSignStatus(int entityId)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            try
            {
                SqlParameter[] arParams = new SqlParameter[1];
                arParams[0] = new SqlParameter("@intEntityID", SqlDbType.Int);
                arParams[0].Value = entityId;
                DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetDocuSignStatus]", arParams);
                if (ds?.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    return ds.Tables[0].Rows[0]["vcrStatus"]?.ToString() ?? "";
                return "";
            }
            catch { return ""; }
        }

        public PendingRequirementSaveResult UploadPartyMasterFiles(string strUniqueID, string strPartyFileName, string strfinalPartyFileName, int intUserID, int intCaseID,int intRequirementTransID,int intSectionid,int intRowID)
        {
            PendingRequirementSaveResult res = new PendingRequirementSaveResult();
            string connstr = _dbContext.GetConn("ClientDatabase");

            SqlParameter[] arParams = new SqlParameter[9];
            arParams[0] = new SqlParameter("@vcrPartyUniqueID", SqlDbType.VarChar);
            arParams[0].Value = strUniqueID;
            arParams[1] = new SqlParameter("@vcrFileName", SqlDbType.VarChar);
            arParams[1].Value = strPartyFileName;
            arParams[2] = new SqlParameter("@vcrUploadedFile", SqlDbType.VarChar);
            arParams[2].Value = strfinalPartyFileName;
            arParams[3] = new SqlParameter("@intUserId", SqlDbType.Int);
            arParams[3].Value = intUserID;
            arParams[5] = new SqlParameter("@intCaseID", SqlDbType.Int);
            arParams[5].Value = intCaseID;
            arParams[6] = new SqlParameter("@intRequirementTransID", SqlDbType.Int);
            arParams[6].Value = intRequirementTransID;
            arParams[7] = new SqlParameter("@intSectionid", SqlDbType.Int);
            arParams[7].Value = intSectionid;
            arParams[8] = new SqlParameter("@intRowID", SqlDbType.Int);
            arParams[8].Value = intRowID;
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_SaveAddPopupDocs", arParams);

            if (ds.Tables[0].Rows.Count > 0)
            {
                res.result = ds.Tables[0].Rows[0]["MessageText"].ToString();
            }
            else
            {
                res.error = "dataset returned null in usp_SaveAddPopupDocs sp ";
            }

            List<AddPopupDocumentList> documents = new List<AddPopupDocumentList>();

            if (ds.Tables.Count > 1)
            {
                foreach (DataRow row in ds.Tables[1].Rows)
                {
                    documents.Add(new AddPopupDocumentList
                    {
                        DocumentID = Convert.ToInt32(row["DocumentID"]),
                        vcrFileName = row["vcrFileName"].ToString(),
                        vcrUploadedFileName = row["vcrUploadedFileName"].ToString(),
                        //CasePendingRequirementID = Convert.ToInt32(row["intCasePendingRequirementID"])
                    });
                }
            }
            res.doclist1 = documents;

            return res;
        }


        public List<AlertTye> DeletePartyFileName(int intCaseID, string vcrUniqueID, int intID)
        {
            List<AlertTye> res = new List<AlertTye>();
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataTable objDT;
            SqlParameter[] arParams = new SqlParameter[3];
            arParams[0] = new SqlParameter("@intDocumentID", SqlDbType.Int);
            arParams[0].Value = intID;
            arParams[1] = new SqlParameter("@vcrUniqueID", SqlDbType.VarChar);
            arParams[1].Value = vcrUniqueID;
            arParams[2] = new SqlParameter("@intCaseID", SqlDbType.Int);
            arParams[2].Value = intCaseID;
            objDT = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "USP_PM_DeletePartyFile", arParams).Tables[0];
            
            foreach (DataRow row in objDT.Rows)
            {
                res.Add(new AlertTye
                {
                    intAlertType = Convert.ToInt32(row["intAlertType"]),
                    vcrAlertMessage = row["vcrAlertMessage"].ToString(),
                });
            }

            return res;
        }

        public string BindPartyFileName()
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataTable objDT = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "USP_PM_bindPartyFileNames").Tables[0];
            string result = DataTableToJSONWithJavaScriptSerializer(objDT);
            return result;
        }

        public static string DataTableToJSONWithJavaScriptSerializer(DataTable table)
        {
            try
            {
                List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
                Dictionary<string, object> childRow;
                foreach (DataRow row in table.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in table.Columns)
                    {
                        childRow.Add(col.ColumnName, row[col]);
                    }
                    parentRow.Add(childRow);
                }
                return JsonSerializer.Serialize(parentRow);
            }
            catch (Exception ex)
            {
                //ExceptionClass.LogError(ex, "Common", "DataTableToJSONWithJavaScriptSerializer");
                throw;
            }
        }

        
        public List<AddPopupDocumentList> BindPartyFileUploaded(string vcrUniqueID, int intCaseID,int rowID, int requirementTransID, int sectionid)
        {
            List<AddPopupDocumentList> objDocumentList = new List<AddPopupDocumentList>();
            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arParams = new SqlParameter[5];
            arParams[0] = new SqlParameter("@vcrUniqueID", SqlDbType.VarChar);
            arParams[0].Value = vcrUniqueID;
            arParams[1] = new SqlParameter("@intCaseID", SqlDbType.Int);
            arParams[1].Value = intCaseID;
            arParams[2] = new SqlParameter("@intRowID", SqlDbType.Int);
            arParams[2].Value = rowID;
            arParams[3] = new SqlParameter("@intRequirementTransID", SqlDbType.Int);
            arParams[3].Value = requirementTransID;
            arParams[4] = new SqlParameter("@intSectionID", SqlDbType.Int);
            arParams[4].Value = sectionid;

            DataTable objDT = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "USP_PM_bindPartyFileUploaded", arParams).Tables[0];
            
                foreach (DataRow row in objDT.Rows)
                {
                objDocumentList.Add(new AddPopupDocumentList
                    {
                        DocumentID = Convert.ToInt32(row["DocumentID"]),
                        vcrFileName = row["vcrFileName"].ToString(),
                        vcrUploadedFileName = row["vcrUploadedFileName"].ToString(),
                        //CasePendingRequirementID = Convert.ToInt32(row["intCasePendingRequirementID"])
                    });
                }
            
            return objDocumentList;
        }

        public DataSet GetMultiAttributeExeDocumentsDetails(int intCaseID)
        {
            string connstr = _dbContext.GetConn("ClientDatabase");
            DataSet result = new DataSet();
            try
            {

                SqlParameter[] arParams = new SqlParameter[1];
                arParams[0] = new SqlParameter("@intCaseID", SqlDbType.Int);
                arParams[0].Value = intCaseID;
                result = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "[dbo].[usp_GetMultiAttributeExeDocuments]", arParams);
            }

            catch (Exception ex)
            {
                //res.error = ex.Message.ToString();
                result.Tables[0].Columns[0].DefaultValue = ex.Message.ToString();
            }

            return result;



        }

        public List<StateOfIncorporation> GetStateOfIncorporationsById(int intCountryId, int intParentAttributeID)
        {

            string connstr = _dbContext.GetConn("ClientDatabase");
            SqlParameter[] arrParams = new SqlParameter[2];
            arrParams[0] = new SqlParameter("@CountryId", SqlDbType.VarChar);
            arrParams[1] = new SqlParameter("@intParentAttributeID", SqlDbType.VarChar);
            arrParams[0].Value = intCountryId;
            arrParams[1].Value = intParentAttributeID;
            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure, "usp_GetStateById", arrParams);

            var stateofincorporations = new List<StateOfIncorporation>();
            foreach (DataTable table in ds.Tables)
            {
                foreach (DataRow row in table.Rows)
                {
                    stateofincorporations.Add(new StateOfIncorporation()
                    {
                        StateId = Convert.ToInt32(row["intStateID"]),
                        StateName = Convert.ToString(row["vcrStateName"]),
                    });
                }
            }
            return stateofincorporations;
        }


    }
}


