using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CmOutReachPortal.Application.Interfaces
{
    public interface IPendingRequirementService
    {
        PendingRequirement GetPendingRequirementData(int UserID);
        EntityProcessHistoryList GetEntityProcessHistoryData(int UserID, string vcrUniqueID);

        PendingRequirementDataList PendingRequirementDataList(int UserID, int intCaseID, int entityid, bool forPreview = false);

        PendingRequirementSaveResult SavePendingRequirementData(List<Record> Records, List<filedetails> filedetails, int userid, string action, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid,  SaveCaptureData[] obj,int IsDummyRefrence);

        ChatHistory GetChatHistory(int intCasePendingRequirementID, int CaseRequirementTransID);

        PendingRequirementDetailPopup GetPendingRequirementDetail(int CaseRequirementTransID);

        ComplainceManagerUpdate GetSubmittedRecord(int entityid);

        PendingRequirementSaveResult SubmitPendingRequirementData(string UserName, string signeddate, string IDs, int userid);

        PendingRequirementSaveResult SavePendingRequirementDocs(List<filedetails> filedetails, int userid, List<Jsonfiletobedeleteddetails> filetodeletedb, string entityid);

        PendingRequirementSaveResult DeletePendingRequirementDoc(int userid, int docid, int CasePendingRequirementID);

        public DataSet GetExeDocumentsDetails(int EntityID);
        public DataSet GetSecretKey();
        public string UpdateOutreachEntityStatus(int EntityID);
        public string RollbackOutreachEntityStatus(int EntityID);

        public string  DeleteMultiAttributeRow(int rowID, int EntityID, int isDummyRefrence, int intReqTransID);
        public ValidationErrorMsz ValidateRequirementEvidence(int intCaseID);
        public List<ShowPartyDetails> GetShowPartyDetails(int intCaseID, string vcrUniqueID, bool isAddNewParty, bool isViewOnly, int intRequirementTransID, int intRowno, int GetAllPartyFields);
        public List<MasterValues> GetallMasterValues();
        public string SavePartyPopupData(SaveCaptureData[] objSave, int Clientid, int EntityID, int intRowNo, int IsDummyReference);
        public DataSet GetAcknowledgement(int entityId);
        public string SaveAcknowledgement(int entityId, string ackDate, string ackName, string ackTitle);
        public string SaveEnvelopeId(int entityId, int caseId, string envelopeId, string signerEmail, int sentBy);
        public PendingRequirementSaveResult UploadPartyMasterFiles(string strUniqueID, string strPartyFileName, string strfinalPartyFileName, int intUserID, int intCaseID, int intRequirementTransID, int intSectionid, int intRowID);
        public string BindPartyFileName();
        public List<AddPopupDocumentList> BindPartyFileUploaded(string vcrUniqueID, int intCaseID, int rowID, int requirementTransID, int sectionid);
        public List<AlertTye> DeletePartyFileName(int intCaseID, string vcrUniqueID, int intID);
        public DataSet GetMultiAttributeExeDocumentsDetails(int intCaseID);
        public string GetDocuSignStatus(int entityId);

        public List<StateOfIncorporation> GetStateOfIncorporationsById(int intCountryId, int intParentAttributeID);
    }
}
