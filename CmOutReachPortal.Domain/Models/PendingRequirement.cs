using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Domain.Models
{

    public class PendingRequirement
    {
        public string OutReachPurpose { get; set; }
        //public List<PendingReuirementCountList> pendingReuirementCountList { get; set; }
        public List<PendingRequirementLists> pendingRequirementLists { get; set; }
    }

    public class PendingRequirementLists
    {
        public string EntityId { get; set; }
        public int intCaseID { get; set; }
        public string vcrUniqueID { get; set; }
        public string LegalName { get; set; }
        public string RequirementDueDate { get; set; }
        public string RegistrationType { get; set; }
        public string Country { get; set; }
        public string Jurisdiction { get; set; }
        public string StatusID { get; set; }
        public string Status { get; set; }
        public int Count { get; set; }
        public string DueDateStatus { get; set; }
    }

    //public class PendingReuirementCountList
    //{
    //    public string CSID { get; set; }
    //    public string DisplayCSID { get; set; }
    //    public string Count { get; set; }
    //}

    public class EntityProcessHistoryList
    {
        public List<EntityProcessHistory> entityProcessHistory { get; set; }
    }
    public class EntityProcessHistory
    {
        public string SentTo { get; set; }
        public string MailID { get; set; }
        public string EntityID { get; set; }
        public string CreatedOn { get; set; }
        public string SentOn { get; set; }
        public string intCaseID { get; set; }
        public string vcrUniqueID { get; set; }
    }

    public class PendingRequirementDataList
    {
        public int intCaseID { get; set; }
        public string vcrUniqueID { get; set; }
        public string LegalName { get; set; }
        public int EntityStatusId { get; set; }
        public string ElectronicSubmissionDeclaration { get; set; }

        public string ElectronicRecipientStatement { get; set; }

        public List<PendingRequirementList> PendingRequirementList { get; set; }
        public List<DocumentList> DocumentList { get; set; }
         
        public PendingRequirementMaster RequirementMaster { get; set; }
       

    }
    public class PendingRequirementMaster
    {
        public List<AttributeControls> listAttribute { get; set; }
        public List<MasterValues> MasterValues { get; set; }
        public int intMaxRowno { get; set; }
        public int intMinRowno { get; set; }
        public bool isDummyRefrence { get; set; }

    }

    public class PendingRequirementList
    {
        public int CasePendingRequirementID { get; set; }
        public int CaseRequirementID { get; set; }
        public string RequirementName { get; set; }
        public string RequirementDetail { get; set; }
        public string Comment { get; set; }
        public string ClientComment { get; set; }
        public int RequirementStatusID { get; set; }
        public string AcceptableDocument { get; set; }

    }

    public class DocumentList
    {
        public int DocumentID { get; set; }
        public string DocumentName { get; set; }
        public int CasePendingRequirementID { get; set; }
    }

    public class PendingRequirementSaveResult
    {
        public string result { get; set; }
        public string error { get; set; }

        public List<DocumentList> doclist { get; set; }
        public List<AddPopupDocumentList> doclist1 { get; set; }
    }

    public class ChatHistory
    {
        public string RequirementName { get; set; }
        public string DateDisplay { get; set; }

        public string errormsg { get; set; }
        public List<ChatHistoryDetails> chatHistoryDetails { get; set; }
    }

    public class ChatHistoryDetails
    {
        public string Comment { get; set; }
        public string CommentFrom { get; set; }
        public string CommentBy { get; set; }

        public string name { get; set; }
        public string CommentDate { get; set; }

    }

    public class ComplainceManagerUpdate
    {
        public int intCaseID { get; set; }
        public string SignedBy { get; set; }

        public List<ExternalCommentUpdate> ExternalCommentUpdate { get; set; }
        public List<FileUploadUpdate> FileUploadUpdate { get; set; }

        public List<SaveCaptureData> SaveCaptureData { get; set; }


        public string errormsg { get; set; }
        public List<SaveOutreachTransRows> SaveOutreachTransRows { get; set; }
        public List<MultiAttributeFileUploadUpdate> MultiAttributeFileUploadUpdate { get; set; }
    }
    public class SaveOutreachTransRows
    {
        public int intCaseID { get; set; }
        public int intCaseRequirementTransID { get; set; }
        public int RowNo { get; set; }
        public string vcrUniqueID { get; set; }


    }
    public class ExternalCommentUpdate
    {
        public int CaseRequirementTransID { get; set; }
        public string ClientComment { get; set; }

    }

    public class FileUploadUpdate
    {
        public int CaseRequirementTransID { get; set; }
        public string DocumentName { get; set; }

    }

    public class ComplainceManagerOutput
    {
        public string result { get; set; }
        public string errormsg { get; set; }

    }

    public class detail
    {
        public List<Record> Records { get; set; }

    }

    public class Record
    {
        public string requirementid { get; set; }
        public string externalcomments { get; set; }

    }

    public class filedetails
    {
        public int pendingrequirementid { get; set; }
        public string filename { get; set; }

    }

    public class Jsonfiledetails
    {
        public string pendingrequirementid { get; set; }
        public string filename { get; set; }

    }

    public class Jsonfiletobedeleteddetails
    {
        public string pendingrequirementid { get; set; }
        public string filename { get; set; }
        public string documentid { get; set; }

    }

    public class PendingRequirementDetailPopup
    {
        public string RequirementDetail { get; set; }
        public string AcceptableDocument { get; set; }
        public string StartDate { get; set; }
        public string DueDate { get; set; }
    }

    public class ValidationErrorMsz {
        public string vcrRequirementName { get; set; }
        public string Errormsg { get; set; }
    }
    //public class AdminUpdate
    //{
    //    public string CSID { get; set; }
    //    public string SignedBy { get; set; }
    //    public List<ExternalCommentUpdate> ExternalCommentUpdate { get; set; }
    //    public List<FileUploadUpdate> FileUploadUpdate { get; set; }
    //    public string errormsg { get; set; }
    //}
    //public class ExternalCommentUpdate
    //{
    //    public int RequirementTransID { get; set; }
    //    public string ClientComments { get; set; }
    //}
    //public class FileUploadUpdate
    //{
    //    public int RequirementTransID { get; set; }
    //    public string DocumentName { get; set; }
    //}
    public class ShowPartyDetails
    {
        public int intSectionId { get; set; }
        public string vcrFieldName { get; set; }
        public string vcrFieldCaption { get; set; }
        public int intControlId { get; set; }
        public int intRowNo { get; set; }
        public int intAttributeID { get; set; }
        public string vcrAnUpdatedValue { get; set; }
        public bool isheader { get; set; }
        public int intOrder { get; set; }
        public bool bitMultiple { get; set; }
        public string vcrControlJavascriptText { get; set; }
        public string vcrControlJavascriptEvent { get; set; }
        public string PartyOwnerCaseID { get; set; } // string as giving error in dynamic query
        public string vcrPartyOwnerUniqueID { get; set; }
        public int intAutomationRowNumer { get; set; } = 0;
        public string vcrPresentValue { get; set; } = "";
        public List<ShowPartyDetails> objShowPartyDetails { get; set; }
        public bool isViewOnly { get; set; } = false;
        public string PartyUniqueID { get; set; }
        public bool IsScreeningInProgress { get; set; }
        public string vcrExcludedUniqueID { get; set; }
        public string vcrSourceType { get; set; }
        public string vcrGCIPartyOwner { get; set; }
    }
    public class ReviewDocumentVM
    {
        public string EntityName { get; set; }
        public string UserName { get; set; }
        public int intCaseID { get; set; }
        public int entityId { get; set; }
    }
    public class AddPopupDocumentList
    {
        public int DocumentID { get; set; }
        public string vcrFileName { get; set; }
        public string vcrUploadedFileName { get; set; }
        public int CasePendingRequirementID { get; set; }
    }
    public class AlertTye
    {
        public int intAlertType { get; set; }
        public string vcrAlertMessage { get; set; }
    }

    public class MultiAttributeFileUploadUpdate
    {
        public int intRequirementTransID { get; set; }
        public string vcrUniqueID { get; set; }
        public string vcrFileName { get; set; }
        public string DocumentName { get; set; }
        public bool bitIsDelete { get; set; }
        //public int intAddedBy { get; set; }
        //public string dtmAddedOn { get; set; }
        //public string dtmUpdatedOn { get; set; }
        //public int intUpdatedBy { get; set; }
        public int intCaseID { get; set; }
        public int intSectionID { get; set; }
        public int intRowID { get; set; }

    }
}
