using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace CmOutReachPortal.Application.Services
{
    public class PendingRequirementService : IPendingRequirementService
    {
        private readonly IPendingRequirementRepository _PendingRequirement;

        public PendingRequirementService(IPendingRequirementRepository PendingRequirementRepository)
        {
            _PendingRequirement = PendingRequirementRepository;
        }

        public PendingRequirement GetPendingRequirementData(int UserID)
        {
            PendingRequirement lst = new PendingRequirement();

            lst = _PendingRequirement.GetPendingRequirementData(UserID);

            return lst;
        }

        public EntityProcessHistoryList GetEntityProcessHistoryData(int UserID, string vcrUniqueID)
        {
            EntityProcessHistoryList lst = new EntityProcessHistoryList();

            lst = _PendingRequirement.GetEntityProcessHistoryData(UserID, vcrUniqueID);

            return lst;
        }

        public PendingRequirementDataList PendingRequirementDataList(int UserID, int intCaseID, int entityid, bool forPreview = false)
        {
            return _PendingRequirement.PendingRequirementDataList(UserID, intCaseID, entityid, forPreview);
        }

        public PendingRequirementSaveResult SavePendingRequirementData(List<Record> Records, List<filedetails> filedetails, int userid, string action, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid, SaveCaptureData[] obj, int IsDummyRefrence)
        {
            return _PendingRequirement.SavePendingRequirementData(Records, filedetails, userid, action, filetodeletedb, entityid, obj, IsDummyRefrence);
        }

        public ChatHistory GetChatHistory(int intCasePendingRequirementID, int CaseRequirementTransID)
        {
            return _PendingRequirement.GetChatHistory(intCasePendingRequirementID, CaseRequirementTransID);
        }

        public ComplainceManagerUpdate GetSubmittedRecord(int entityid)
        {
            return _PendingRequirement.GetSubmittedRecord(entityid);
        }

        public PendingRequirementSaveResult SubmitPendingRequirementData(string UserName, string signeddate, string IDs, int userid)
        {
            return _PendingRequirement.SubmitPendingRequirementData(UserName, signeddate, IDs, userid);
        }

        public PendingRequirementSaveResult SavePendingRequirementDocs(List<filedetails> filedetails, int userid, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid)
        {
            return _PendingRequirement.SavePendingRequirementDocs(filedetails, userid, filetodeletedb, entityid);
        }
        public PendingRequirementSaveResult DeletePendingRequirementDoc(int userid, int docid, int CasePendingRequirementID)
        {
            return _PendingRequirement.DeletePendingRequirementDoc(userid, docid, CasePendingRequirementID);
        }
        public PendingRequirementDetailPopup GetPendingRequirementDetail(int CaseRequirementTransID)
        {
            return _PendingRequirement.GetPendingRequirementDetail(CaseRequirementTransID);
        }

        public DataSet GetExeDocumentsDetails(int EntityID)
        {
            return _PendingRequirement.GetExeDocumentsDetails(EntityID);
        }
        public DataSet GetSecretKey()
        {
            return _PendingRequirement.GetSecretKey();
        }
        public string UpdateOutreachEntityStatus(int EntityID)
        {
            return _PendingRequirement.UpdateOutreachEntityStatus(EntityID);
        }
        public string RollbackOutreachEntityStatus(int EntityID)
        {
            return _PendingRequirement.RollbackOutreachEntityStatus(EntityID);
        }
        public string DeleteMultiAttributeRow(int rowID, int EntityID ,int isDummyRefrence, int intReqTransID)
        {
            return _PendingRequirement.DeleteMultiAttributeRow(rowID, EntityID, isDummyRefrence, intReqTransID);
        }
        public ValidationErrorMsz ValidateRequirementEvidence(int intCaseID)
        {
            return _PendingRequirement.ValidateRequirementEvidence(intCaseID);

        }
        public List<ShowPartyDetails> GetShowPartyDetails(int intCaseID, string vcrUniqueID, bool isAddNewParty, bool isViewOnly, int intRequirementTransID, int intRowno, int GetAllPartyFields)
        {
              return _PendingRequirement.GetShowPartyDetails(intCaseID, vcrUniqueID, isAddNewParty, isViewOnly, intRequirementTransID,intRowno, GetAllPartyFields);
        }
        public List<MasterValues> GetallMasterValues()
        {
            return _PendingRequirement.GetallMasterValues();
        }
        public string SavePartyPopupData(SaveCaptureData[] objSave ,int Clientid , int EntityID, int intRowNo, int IsDummyReference)
        {
            return _PendingRequirement.SavePartyPopupData(objSave , Clientid,  EntityID,intRowNo,  IsDummyReference);
        }

        public DataSet GetAcknowledgement(int entityId)
        {
            return _PendingRequirement.GetAcknowledgement(entityId);
        }

        public string SaveAcknowledgement(int entityId, string ackDate, string ackName, string ackTitle)
        {
            return _PendingRequirement.SaveAcknowledgement(entityId, ackDate, ackName, ackTitle);
        }

        public string SaveEnvelopeId(int entityId, int caseId, string envelopeId, string signerEmail, int sentBy)
        {
            return _PendingRequirement.SaveEnvelopeId(entityId, caseId, envelopeId, signerEmail, sentBy);
        }

        public string GetDocuSignStatus(int entityId)
        {
            return _PendingRequirement.GetDocuSignStatus(entityId);
        }

        public PendingRequirementSaveResult UploadPartyMasterFiles(string strUniqueID, string strPartyFileName, string strfinalPartyFileName, int intUserID, int intCaseID, int intRequirementTransID, int intSectionid, int intRowID)
        {
            return _PendingRequirement.UploadPartyMasterFiles(strUniqueID, strPartyFileName, strfinalPartyFileName, intUserID, intCaseID, intRequirementTransID, intSectionid, intRowID);
        }
        public string BindPartyFileName()
        {
            return _PendingRequirement.BindPartyFileName();
        }
        public List<AddPopupDocumentList> BindPartyFileUploaded(string vcrUniqueID, int intCaseID, int rowID, int requirementTransID, int sectionid)
        {
            return _PendingRequirement.BindPartyFileUploaded(vcrUniqueID, intCaseID, rowID, requirementTransID, sectionid);
        }
        public List<AlertTye> DeletePartyFileName(int intCaseID, string vcrUniqueID, int intID)
        { 
            return _PendingRequirement.DeletePartyFileName(intCaseID,vcrUniqueID,intID);
        }
        public DataSet GetMultiAttributeExeDocumentsDetails(int intCaseID)
        {
            return _PendingRequirement.GetMultiAttributeExeDocumentsDetails(intCaseID);
        }

        public List<StateOfIncorporation> GetStateOfIncorporationsById(int intCountryId, int intParentAttributeID)
        {
            return _PendingRequirement.GetStateOfIncorporationsById(intCountryId, intParentAttributeID);
        }
    }
}
