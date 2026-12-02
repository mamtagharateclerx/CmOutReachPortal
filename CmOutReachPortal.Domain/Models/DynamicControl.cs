using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Domain.Models
{ 
        public class DynamicControl
        {
            public int id { get; set; }
            public int sectionID { get; set; }
            //public int RequirementID { get; set; }
            public List<AttributeControls> ParentList { get; set; }
            public List<AttributeControls> listAttribute { get; set; }
            //public HttpPostedFileBase strUploadFile { get; set; }
            //public List<HttpPostedFileBase> MultiplePostedFiles { get; set; }
            public string UploadFile { get; set; }
            public string strFileName { get; set; }
            //public bool ismultiple { get; set; }
            public int? intattributeid { get; set; }
            //public HttpPostedFileBase UploadFile1 { get; set; }
            //public HttpPostedFileBase UploadFile2 { get; set; }
            //public HttpPostedFileBase UploadFile3 { get; set; }
            public string UploadFileName1 { get; set; }
            public string UploadFileName2 { get; set; }
            public string UploadFileName3 { get; set; }
            public string UploadAttr1 { get; set; }
            public string UploadAttr2 { get; set; }
            public string UploadAttr3 { get; set; }
            //public string AttributeType { get; set; }
            //public string strChild { get; set; }
            //public string ChildAttributeName { get; set; }
            //public bool chkChildReview { get; set; }
            //public string PartyName { get; set; }
            //public string PartyRole { get; set; }
            //public string owership { get; set; }
            //public string SSN { get; set; }
            //public string Attachment { get; set; }
            //public string DateOfBirth { get; set; }
            //public int RowID { get; set; }
            //public string EmploymentType { get; set; }
            public List<int> lstRow { get; set; }
            //public List<Document> lstDoc { get; set; }
            public int intCaseID { get; set; }
            public string Link { get; set; }
            public string Tags { get; set; }
            public string SourceType { get; set; }
            //public int DocumentFrom { get; set; }

            //public CaseDetails CaseDetail { get; set; }
            //public List<SectionMaster> lstSection { get; set; }
            //public List<CaseDetails> lstCaseDetail { get; set; }
            //public List<ClientDetails> lstClientDetail { get; set; }
            //public List<AttributeControls> listClientOverviewAttr { get; set; }
            //public string ClientID { get; set; }
            //public string ClientName { get; set; }
            //public string dtmLastReviewDate { get; set; }
            //public string Checker { get; set; }
            //public string Maker { get; set; }
            //public string RiskClassification { get; set; }
            //public string ManagementSummary { get; set; }
            //public double RiskScore { get; set; }
            public int FromRequirementPage { get; set; }
            public int RequirementTransID { get; set; }
            public int CaseMappingID { get; set; }
            public int FunctionID { get; set; }
            //public bool IsSubProductList { get; set; }
           // public List<SubProduct> SubProduct { get; set; }
            public string IssueDate { get; set; }
            public string ExpiryDate { get; set; }
            public List<AttributeControls> lstClientOverviewAttr { get; set; }
            public int EntityID { get; set; }
            public string IsPartyId { get; set; }
            public int CaseStatusID { get; set; }
            //public int IsAnyLegalProduct { get; set; } //Added to validate if any legal product 
            //public int IsAnyCreditProduct { get; set; } //Added to validate if any credit product 
            //public int IsAnyAccountSetupProduct { get; set; } //Added to validate if any AccountSetup product 
            //                                                  //public  ApprovedProductEntity approvedEntities { get; set; }
            public string vcrCaseID_CaseSubID { get; set; }
            //public List<DUComments> lstDUComment { get; set; } // Added to Get DataUpdateUser Comments
            //public DUSection duSection { get; set; }
            //public List<DUUserList> lstDUUserList { get; set; } // Added to Get Data Update User list
            //public List<DUReviewerUserList> lstDUReviewerUserList { get; set; } // Added to Get Data Update Reviewer User list

            //public List<DUContactDetails> lstDUContactDetails { get; set; } // Added to Get Data Update contact list
        }

    //public class SectionMaster
    //{
    //    public int intId { get; set; }
    //    public int intOrder { get; set; }
    //    public string SectionNAme { get; set; }
    //    public bool IsMultiple { get; set; }
    //}
    public class AttributeControls
    {
            
        //public List<ChildAttribute> ChildList { get; set; }
        public int intCaseID { get; set; }
        //public List<ChildAttribute> ChildList1 { get; set; }
        //public List<int> lstChildRow { get; set; }
        //public List<ChildAttribute> lstChildSelected { get; set; }
        public string strMsg { get; set; }
        //public Contact objContact { get; set; }
        public int? intAttributeID { get; set; }
        public int? intParentID { get; set; }
        public int? intFieldID { get; set; }
        //public bool? bihasChild { get; set; }
        public int intSectionID { get; set; }
        //public int RequirementID { get; set; }
        public int intid { get; set; }
        public string StrFieldName { get; set; }
        //public string TabName { get; set; }
        // public string SectionName { get; set; }
        public string VcrFieldCaption { get; set; }
        public int IntControlID { get; set; }
        public string StrControlType { get; set; }
        public string StrControlGroupName { get; set; }
        public string StrControlName { get; set; }
        public string StrHtml { get; set; }
        public string strPresentValue { get; set; }
        //[AllowHtml]
        public string strUpdatedValue { get; set; }
        //public List<string> strUploadFile { get; set; }
        //public bool chkUnableToReview { get; set; }
        //public string ReivewComment { get; set; }
        public string strAnUploadFile { get; set; }
        //public string strAnUploadFile2 { get; set; }
        //public string strAnUploadFile3 { get; set; }
        public string strAnUploadFileName { get; set; }
        //public string strAnUploadFileName2 { get; set; }
        //public string strAnUploadFileName3 { get; set; }
        public int RowID { get; set; }
        public List<MasterValues> lstMaster { get; set; }
        public List<AssociateParties> lstAssociateParties { get; set; }
        public List<ScreeningOwner> lstScreeningOwner { get; set; }
        //public int cnt { get; set; }
        //public bool Checked { get; set; }
        public bool isHeader { get; set; }
        public bool IsHidden { get; set; }
        public bool IsInitiateSelfScreening { get; set; }
        //public List<MasterValues> lstStatus { get; set; }
        //public string CheckerReivewComment { get; set; }
        //public string CheckerReivewStatus { get; set; }
        //public bool IsReviewEntity { get; set; }
        //public string strPreviousImg { get; set; }
        //public string strPreviousImgFileName { get; set; }
        //public bool IsPrevSelected { get; set; }
        //public bool ISC6Fetch { get; set; }
        //public bool ISRPA { get; set; }
        //public bool IsDerived { get; set; }
        public string RAG { get; set; }
        public bool? IsSourceConflict { get; set; }
        public bool? IsAuditTrail { get; set; }
        //public bool? bitCheckerEdit { get; set; }
        //public string Link { get; set; }
        public bool? bitMultiple { get; set; }
        //public string CheckerRag { get; set; }
        //public bool? Edit { get; set; }
        //public bool? bitSignOff { get; set; }
        //public string ReviewAction { get; set; }
        public int bitPresentValue { get; set; }
        public string vcrControlJavascriptText { get; set; }
        public string vcrControlJavascriptEvent { get; set; }
        public bool? isFieldUpdateOnly { get; set; }
        public string strFileName { get; set; }
        public List<string> MultipleFileNames { get; set; }
        public List<string> MultipleFilePaths { get; set; }
        public string multipleFilesToMerger { get; set; }
        public bool? IsCobaltAPIHit { get; set; } // Added By anand to check if API has been hit
        public int intCaseDetailID { get; set; }
        public int intMaxRowNo { get; set; }
        //public bool bitIsMultiDDLReadOnly { get; set; }
        public bool IsReadOnlyAttribute { get; set; }
        public bool BitReadOnly { get; set; }
        // Below Properties are added for Data Update Case
        public int intDUCaseMappingID { get; set; }
        public string AttributeUpdatedOn { get; set; }
        public string AttributeUpdatedBy { get; set; }
        public int intActionstatus { get; set; }
        public string vcrActionstatus { get; set; }
        public string strActionstatus { get; set; }
        public int intActionApprovalStatus { get; set; }
        public bool? bitIsMarkError { get; set; }
        public int IsSectionEditable { get; set; }
        public int IsNewRow { get; set; }
        public bool? isDummyReference { get; set; }
        public bool IsDataUpdateRequest { get; set; }
        public bool IsDataUpdateReviewer { get; set; }
        public int intCaseRequirementTransID { get; set; }
    }
    //public class AttributeBL
    //{
    //    private string _ControlGroupName;
    //    public List<ChildAttribute> ChildList { get; set; }
    //    public List<ChildAttribute> ChildList1 { get; set; }
    //    public List<ChildAttribute> ChildList2 { get; set; }


    //    public string ControlGroupName
    //    {
    //        get { return _ControlGroupName; }
    //        set { _ControlGroupName = value; }
    //    }
    //    private string _FieldName;

    //    public string FieldName
    //    {
    //        get { return _FieldName; }
    //        set { _FieldName = value; }
    //    }

    //    public int intAttributeID { get; set; }


    //    public int SelectedID { get; set; }
    //    public string StrHtml { get; set; }

    //    public int intSectionID { get; set; }
    //    public int RowID { get; set; }

    //    public int cnt { get; set; }
    //    public bool Checked { get; set; }
    //}
    public class MasterValues    {
        public int ID { get; set; }
        public string Values { get; set; }

        public int AttributeID { get; set; }

        public int ParentAttributeID { get; set; }


    }
    public class AssociateParties
    {
        public int ID { get; set; }

        public string Values { get; set; }

        public string Code { get; set; }

        public int AttributeID { get; set; }

        public int ParentAttributeID { get; set; }


    }
    //public class EnabledDisableParties
    //{
    //    public int intAttributeID { get; set; }
    //    public int intMasterValueID { get; set; }
    //    public string vcrAttrIDsDisable { get; set; }
    //    public string vcrAttrIDsEnable { get; set; }
    //}
    //public class ChildAttribute
    //{

    //    public int intFieldID { get; set; }

    //    public string StrFieldName { get; set; }
    //    public int intRowID { get; set; }

    //    //   public string StrFieldName { get; set; }

    //    public List<int> lstChildRow { get; set; }
    //    public string VcrFieldCaption { get; set; }

    //    public int IntControlID { get; set; }


    //    public string StrControlGroupCaption { get; set; }

    //    public string StrControlGroupName { get; set; }


    //    public string StrControlName { get; set; }



    //    //public string StrHtml { get; set; }

    //    [AllowHtml]
    //    public string strPresentValue { get; set; }
    //    [AllowHtml]
    //    public string strUpdatedValue { get; set; }

    //    public string strChildUploadFile { get; set; }

    //    public string strChildAnUploadFile2 { get; set; }
    //    public string strChildAnUploadFile3 { get; set; }

    //    public string strChildUploadFileName { get; set; }
    //    public string strChildUploadFileName2 { get; set; }
    //    public string strChildUploadFileName3 { get; set; }

    //    public bool ChildchkUnableToReview { get; set; }
    //    public string ChildchkUnableToReviewComment { get; set; }
    //    // public string ReivewComment { get; set; }

    //    //public string Employementype { get; set; }

    //    // public string strParentAttributeName { get; set; }
    //    public List<MasterValues> lstMaster { get; set; }

    //    public string StrHtml { get; set; }

    //    public string ChildCheckerReivewComment { get; set; }

    //    public string ChildCheckerReivewStatus { get; set; }
    //    public int Rnk { get; set; }

    //    public bool ISRPA { get; set; }

    //    public int intParentID { get; set; }


    //    public string RAG { get; set; }

    //    public string ChildLink { get; set; }

    //    public string CheckerRag { get; set; }

    //    public bool? bitSignOff { get; set; }

    //    //public bool? bitEdit { get; set; } //Commented by swati

    //    public string vcrControlJavascriptText { get; set; }
    //    public string vcrControlJavascriptEvent { get; set; }

    //    public bool bitHasChild { get; set; }

    //    public bool IsHeader { get; set; }

    //    //public bool? OnLoadTrigger { get; set; }
    //    public bool isMultiple { get; set; }
    //    public int bitPresentValue { get; set; }

    //    //public bool? IsAuditTrail { get; set; }

    //    //public bool? IsSourceConflict { get; set; }
    //}
    //public class Document
    //{
    //    public int ID { get; set; }
    //    public string DocumentName { get; set; }
    //    public DateTime LastUpdatedOn { get; set; }
    //    public string LastUpdatedBy { get; set; }
    //    public string DocumentAttachment { get; set; }
    //    public string Link { get; set; }
    //    public List<AttributeBL> listAttribute { get; set; }
    //    public HttpPostedFileBase strUploadFile { get; set; }
    //    public string strFileName { get; set; }
    //    public string strTags { get; set; }
    //    public string strSourceType { get; set; }
    //    public string strType { get; set; }
    //    public string IssueDate { get; set; }
    //    public string ExpiryDate { get; set; }
    //    public int intParentAttributeID { get; set; }
    //    public string UploadedOn { get; set; }
    //}
    //public class UploadedFiles
    //{
    //    public int ID { get; set; }
    //    public string DocumentName { get; set; }
    //    public DateTime LastUpdatedOn { get; set; }

    //    public string LastUpdatedBy { get; set; }
    //    public string DocumentAttachment { get; set; }

    //    public string Link { get; set; }
    //    public List<AttributeBL> listAttribute { get; set; }

    //    public HttpPostedFileBase strUploadFile { get; set; }

    //    public string strFileName { get; set; }

    //    public string strSetFileName { get; set; }

    //    public string TildeSeparatedFiles { get; set; }
    //    public string Tags { get; set; }
    //    public string SourceType { get; set; }
    //    public int DocumentFrom { get; set; }

    //    public int FromRequirementPage { get; set; }
    //    public int RequirementTransID { get; set; }

    //    public string IssueDate { get; set; }
    //    public string ExpiryDate { get; set; }
    //}
    //public class Contact
    //{
    //    public string AdderessLine1 { get; set; }
    //    public string AdderessLine2 { get; set; }
    //    public string AdderessLine3 { get; set; }

    //    public string City { get; set; }

    //    public string State { get; set; }

    //    public string Country { get; set; }

    //    public string ZipCode { get; set; }

    //    //public string AdderessLine1 { get; set; }
    //    //public string AdderessLine1 { get; set; }
    //    //public string AdderessLine1 { get; set; }
    //    //public string AdderessLine1 { get; set; }
    //}
    //public class GetMakerFieldReqValidation
    //{

    //    public string RequirementName { get; set; }
    //    public string ErrorMsg { get; set; }
    //}
    //public class ReadOnlyScreen
    //{
    //    public string CSID { get; set; }
    //    public string vcrClientLegalName { get; set; }
    //    public string vcrState { get; set; }
    //    public string vcrCountry { get; set; }
    //    public string vcrmessageid { get; set; }
    //    public string StatusDesc { get; set; }
    //    public string Industry { get; set; }
    //    public string intPriorityId { get; set; }
    //    public string vcrMsgId { get; set; }
    //    public string PDFName { get; set; }
    //}
    public class SavePartyRequest
    {
        public List<SaveCaptureData> SaveCaptureData { get; set; }
        public int intEntityID { get; set; }
    }
    public class SaveCaptureData
    {
        public int intAttributeID { get; set; }
        public string PresentValue { get; set; }
        public string UpdatedValue { get; set; }
        public string OutreachValue { get; set; }
       public int SectionID { get; set; }
        public int RowID { get; set; }
        public bool IsMultiple { get; set; }
        public int RequirementTransId { get; set; }
        public int intCasePendingRequirementID { get; set; }
        public string NextAction { get; set; }
        public int intActionStatus { get; set; }

        public int intCaseOutreachCycleID { get; set; }
        public int intCaseRequirementTransOutreachCycleID { get; set; }



    }
    //public class ClientDetails
    //{
    //    public string LegalName { get; set; }
    //    public string UniqueID { get; set; }
    //    public int CaseID { get; set; }
    //    public string Priority { get; set; }
    //    public string vcrHexColor { get; set; }
    //    public bool IsKYCCompleted { get; set; }
    //    public string ExistingNRD { get; set; }
    //    public int DUEntityStatus { get; set; }
    //    public int IsCOBCompleted { get; set; }
    //}
    //public class CaseDetails
    //{
    //    public string LegalName { get; set; }
    //    public string vcrCaseUniqueID { get; set; }
    //    public string Country { get; set; }
    //    public string EntityType { get; set; }
    //    public string DueDate { get; set; }
    //    public string CountryCode { get; set; }
    //    public string Priority { get; set; }
    //    public int EntityID { get; set; }
    //    public bool IsQcRejectionRequired { get; set; }
    //    public string FunctionAsccess { get; set; }
    //    public bool bitScreeningParallel { get; set; }
    //    public bool bitOutreachParallel { get; set; }
    //    public string EntityUniqueID { get; set; }

    //    public string ScreeningOwnerCase { get; set; }
    //    public bool IsScreeningRevokeApplicable { get; set; }
    //    public string vcrHexColor { get; set; }

    //    public string strDisplayUniqueID { get; set; } //fo sub case it will be sub case uniqueID

    //    public bool bitEntityAlternateTogetherTriggerScreening { get; set; }
    //    public bool IsReInitiateScreeningApplicable { get; set; }
    //    public string vcrFunction { get; set; }
    //    public List<ProductOverviewDetails> OverviewDetails { get; set; }
    //}
    //public class ShowPartyDetails
    //{
    //    public int intSectionId { get; set; }
    //    public string vcrFieldName { get; set; }
    //    public string vcrFieldCaption { get; set; }
    //    public int intControlId { get; set; }
    //    public int intRowNo { get; set; }
    //    public int intAttributeID { get; set; }
    //    public string vcrAnUpdatedValue { get; set; }
    //    public bool isheader { get; set; }
    //    public int intOrder { get; set; }
    //    public bool bitMultiple { get; set; }
    //    public string vcrControlJavascriptText { get; set; }
    //    public string vcrControlJavascriptEvent { get; set; }
    //    public string PartyOwnerCaseID { get; set; } // string as giving error in dynamic query
    //    public string vcrPartyOwnerUniqueID { get; set; }
    //    public int intAutomationRowNumer { get; set; } = 0;
    //    public string vcrPresentValue { get; set; } = "";
    //    public List<ShowPartyDetails> objShowPartyDetails { get; set; }
    //    public bool isViewOnly { get; set; } = false;
    //    public string PartyUniqueID { get; set; }
    //    public bool IsScreeningInProgress { get; set; }
    //    public string vcrExcludedUniqueID { get; set; }
    //}
    //public class PartyMasterColNames
    //{

    //    public string vcrUniqueID { get; set; }
    //    public string vcrPartyType { get; set; }
    //    public string vcrPartyRole { get; set; }
    //    public string vcrLegalName { get; set; }
    //    public string vcrTitle { get; set; }
    //    public string vcrFirstName { get; set; }
    //    public string vcrMiddleInitial { get; set; }
    //    public string vcrLastName { get; set; }
    //    public string vcrRegisteredAddress_Address1 { get; set; }
    //    public string vcrRegisteredAddress_Address2 { get; set; }
    //    public string vcrRegisteredAddress_Address3 { get; set; }
    //    public string vcrRegisteredAddress_Address4 { get; set; }
    //    public string vcrRegisteredAddress_City { get; set; }
    //    public string vcrRegisteredAddress_State_Province { get; set; }
    //    public string vcrRegisteredAddress_ZipCode_Postal { get; set; }
    //    public string vcrRegisteredAddress_Country { get; set; }
    //    public string vcrResidentialAddress_Address1 { get; set; }
    //    public string vcrResidentialAddress_Address2 { get; set; }
    //    public string vcrResidentialAddress_Address3 { get; set; }
    //    public string vcrResidentialAddress_Address4 { get; set; }
    //    public string vcrResidentialAddress_City { get; set; }
    //    public string vcrResidentialAddress_State_Province { get; set; }
    //    public string vcrResidentialAddress_ZipCode_Postal { get; set; }
    //    public string vcrResidentialAddress_Country { get; set; }
    //    public string vcrDateofBirth { get; set; }
    //    public string vcrCountryofIncorporation { get; set; }
    //    public string vcrOperatinginHighRiskCountries { get; set; }
    //    public string vcrEntityType { get; set; }
    //    public string vcrOperatinginHighRiskIndustry { get; set; }
    //    public string vcrIsthePartyaHighorUltraHighNetworthIndividual { get; set; }
    //    public string vcrSourceofFunds { get; set; }
    //    public string vcrSourceofWealth { get; set; }
    //    public string vcrSourceofIncome { get; set; }
    //    public string vcrCountryofNationality { get; set; }
    //    public string vcrRegistrationNumber { get; set; }
    //    public string vcrIsentitylistedonanapprovedexchange { get; set; }
    //    public string vcrPrimaryExchangeoflisting { get; set; }
    //    public string vcrTickerSymbol { get; set; }
    //    public string vcrIdentificationType { get; set; }
    //    public string vcrIdentificationNumber { get; set; }
    //    public string vcrGeographicRisk { get; set; }
    //    public string vcrEntityTypeRisk { get; set; }
    //    public string vcrIndustryRisk { get; set; }
    //    public string vcrHNI_UHNIRisk { get; set; }
    //    public string vcrOutsideRiskAppetite { get; set; }
    //    public string vcrPEPRisk { get; set; }
    //    public string vcrSanctionsRisk { get; set; }
    //    public string vcrSOERisk { get; set; }
    //    public string vcrAdverseMediaRisk { get; set; }
    //    public string vcrProductRisk { get; set; }
    //    public string vcrOtherRisks { get; set; }
    //    public string vcrRiskComments { get; set; }
    //    public string vcrHighRiskCountries { get; set; }
    //    public string vcrPrimaryIndustrySICcode { get; set; }
    //    public string vcrHighRiskIndustries { get; set; }
    //    public string vcrLegalEntityIdentifier_LEI { get; set; }
    //    public string vcrLEINextRenewalDate { get; set; }
    //    public string vcrLEIRegistrationStatus { get; set; }
    //    public string vcrLEIEntityStatus { get; set; }
    //    public string vcrRCAOFPEP { get; set; }
    //    public string vcrVersion { get; set; }
    //    public string DtAddedOn { get; set; }
    //    public string vcrGender { get; set; } //New Party Master Changes
    //    public string vcrAge { get; set; }
    //    public string vcrCountryofBirth { get; set; }
    //    public string vcrTaxStatus { get; set; }
    //    public string vcrTaxIDNumber { get; set; }
    //    public string vcrTaxCountryofIssuance { get; set; }
    //    public string vcrAssociatedEntity { get; set; }
    //    public string vcrAssociationType { get; set; }
    //    public string vcrRoleoftheOfficial { get; set; }
    //    public string vcrRoleoftheOfficial_Other { get; set; }
    //    public string vcrBeneficialOwner { get; set; }
    //    public string vcrEffectiveOwnershipPercentage { get; set; }
    //    public string vcrGuardian_CaretakerNameifBeneficiaryoftheTrustisMinor { get; set; }
    //    public string vcrIstheSWFgovernedorbackedbyanindividual_dropdown { get; set; }
    //    public string vcrStakeholderType { get; set; }
    //    public string intEntityID { get; set; }
    //    public string vcrGDCTransactionID { get; set; }
    //    public string vcrPartyName { get; set; }
    //}
    //public class PartyMasterColNames_LN
    //{
    //    public string vcrUniqueID { get; set; }
    //    public string vcrPartyType { get; set; }
    //    public string vcrPartyRole { get; set; }
    //    public string vcrPartyGCI { get; set; }
    //    public string vcrLegalName { get; set; }
    //    public string vcrTitle { get; set; }
    //    public string vcrFirstName { get; set; }
    //    public string vcrMiddleInitial { get; set; }
    //    public string vcrLastName { get; set; }
    //    public string vcrRegisteredAddress_Address1 { get; set; }
    //    public string vcrRegisteredAddress_Address2 { get; set; }
    //    public string vcrRegisteredAddress_Address3 { get; set; }
    //    public string vcrRegisteredAddress_Address4 { get; set; }
    //    public string vcrRegisteredAddress_City { get; set; }
    //    public string vcrRegisteredAddress_State_Province { get; set; }
    //    public string vcrRegisteredAddress_ZipCode_Postal { get; set; }
    //    public string vcrRegisteredAddress_Country { get; set; }
    //    public string vcrResidentialAddress_Address1 { get; set; }
    //    public string vcrResidentialAddress_Address2 { get; set; }
    //    public string vcrResidentialAddress_Address3 { get; set; }
    //    public string vcrResidentialAddress_Address4 { get; set; }
    //    public string vcrResidentialAddress_City { get; set; }
    //    public string vcrResidentialAddress_State_Province { get; set; }
    //    public string vcrResidentialAddress_ZipCode_Postal { get; set; }
    //    public string vcrResidentialAddress_Country { get; set; }
    //    public string vcrDateofBirth { get; set; }
    //    public string vcrCountryofIncorporation { get; set; }
    //    public string vcrOperatinginHighRiskCountries { get; set; }
    //    public string vcrEntityRegistrationType { get; set; }
    //    public string vcrOperatinginHighRiskIndustry { get; set; }
    //    public string vcrIsthePartyaHighorUltraHighNetworthIndividual { get; set; }
    //    public string vcrSourceofFunds { get; set; }
    //    public string vcrSourceofWealth { get; set; }
    //    public string vcrSourceofIncome { get; set; }
    //    public string vcrCountryofNationality { get; set; }
    //    public string vcrRegistrationNumber { get; set; }
    //    public string vcrIsentitylistedonanapprovedexchange { get; set; }
    //    public string vcrPrimaryExchangeoflisting { get; set; }
    //    public string vcrTickerSymbol { get; set; }
    //    public string vcrIdentificationType { get; set; }
    //    public string vcrIdentificationNumber { get; set; }
    //    public string vcrGeographicRisk { get; set; }
    //    public string vcrEntityTypeRisk { get; set; }
    //    public string vcrIndustryRisk { get; set; }
    //    public string vcrHNI_UHNIRisk { get; set; }
    //    public string vcrOutsideRiskAppetite { get; set; }
    //    public string vcrPEPRisk { get; set; }
    //    public string vcrSanctionsRisk { get; set; }
    //    public string vcrSOERisk { get; set; }
    //    public string vcrAdverseMediaRisk { get; set; }
    //    public string vcrProductRisk { get; set; }
    //    public string vcrOtherRisks { get; set; }
    //    public string vcrRiskComments { get; set; }
    //    public string vcrHighRiskCountries { get; set; }
    //    public string vcrPrimaryIndustrySICcode { get; set; }
    //    public string vcrHighRiskIndustries { get; set; }
    //    public string vcrLegalEntityIdentifier_LEI { get; set; }
    //    public string vcrLEINextRenewalDate { get; set; }
    //    public string vcrLEIRegistrationStatus { get; set; }
    //    public string vcrLEIEntityStatus { get; set; }
    //    public string vcrRCAOFPEP { get; set; }
    //    public string vcrVersion { get; set; }
    //    public string DtAddedOn { get; set; }
    //    public string vcrGender { get; set; } //New Party Master Changes
    //    public string vcrAge { get; set; }
    //    public string vcrCountryofBirth { get; set; }
    //    public string vcrTaxStatus { get; set; }
    //    public string vcrTaxIDNumber { get; set; }
    //    public string vcrTaxCountryofIssuance { get; set; }
    //    public string vcrAssociatedEntity { get; set; }
    //    public string vcrAssociationType { get; set; }
    //    public string vcrRoleoftheOfficial { get; set; }
    //    public string vcrRoleoftheOfficial_Other { get; set; }
    //    public string vcrBeneficialOwner { get; set; }
    //    public string vcrEffectiveOwnershipPercentage { get; set; }
    //    public string vcrGuardian_CaretakerNameifBeneficiaryoftheTrustisMinor { get; set; }
    //    public string vcrIstheSWFgovernedorbackedbyanindividual_dropdown { get; set; }
    //    public string vcrStakeholderType { get; set; }
    //    public string intPartyGCI { get; set; }
    //    public string vcrGDCTransactionID { get; set; }
    //    public string vcrPartyName { get; set; }

    //    public string vcrPartyOwner { get; set; }
    //}
    //public class markErrorRequirement
    //{
    //    public int intRequirementID { get; set; }
    //    public string Error { get; set; }
    //    public string Comments { get; set; }
    //}
    //public class IDanVDetails
    //{
    //    // public string vcrAttributeName { get; set; }
    //    // public string vcrAnUpdatedValue { get; set; }

    //    public string UniqueID { get; set; }   // Need to check
    //    public int intEntityID { get; set; }
    //    public int intCaseID { get; set; }
    //    public int intPartyOwnerCaseID { get; set; }
    //    public string vcrOwnerUniqueID { get; set; }
    //    public int intSectionID { get; set; }
    //    public string vcrMessageID { get; set; }
    //    public int intRowNo { get; set; }
    //    public string Party_Name { get; set; }
    //    public string FirstName { get; set; } //New Party Master Changes
    //    public string MiddleInitial { get; set; }
    //    public bool IsMiddleInitialChecked { get; set; }
    //    public string LastName { get; set; }
    //    public string Address1 { get; set; }
    //    public string Address2 { get; set; }
    //    public string City { get; set; }
    //    public string State { get; set; }
    //    public string ZipCode { get; set; }
    //    public string Country { get; set; }
    //    public string DOB { get; set; }
    //    public string IdentificationNumber { get; set; }
    //    public string RequestedBy { get; set; }

    //    public string MatchStatus { get; set; }
    //    public string PartyType { get; set; }
    //    public bool Isitblank { get; set; }
    //    public string CountryCode { get; set; }
    //    public int intRequirementTransID { get; set; }
    //}
    //public class response_data
    //{
    //    public string value { get; set; }
    //    public string path { get; set; }
    //}
    //public class GdcSourceMatchDetails
    //{
    //    public string Source { get; set; }
    //    public string Attribute { get; set; }
    //    public string matchvalue { get; set; }
    //    public string CodeReliablity { get; set; }

    //    public string MatchStatus { get; set; }
    //    public string ApiFlag { get; set; }
    //    public string CountryFlag { get; set; }
    //    public string GDCTransactionId { get; set; }
    //}
    ////new Party Master CHanges
    //public class GCIPartyOwners
    //{
    //    public string vcrUniqueID { get; set; }
    //    public string vcrPartyName { get; set; }
    //    public string OwnerUniqueID { get; set; }
    //}
    //public class IDanVDetails_PI
    //{
    //    public string UniqueID { get; set; }
    //    public int intCaseID { get; set; } // vcrMessageId to intCaseID
    //    public int intEntityID { get; set; }  // vcrMessageId to intEntityID
    //    public int intInvestorTypeID { get; set; }
    //    public string InvestorName { get; set; }
    //    public string InvestorFirstName { get; set; }
    //    public string InvestorMiddleInitial { get; set; }
    //    public bool IsMiddleInitialChecked { get; set; }
    //    public string InvestorLastName { get; set; }
    //    public string InvestorType { get; set; }
    //    public string DOB { get; set; }
    //    public string Address1 { get; set; }
    //    public string Address2 { get; set; }
    //    public string City { get; set; }
    //    public string State { get; set; }
    //    public string PostalCode { get; set; }
    //    public string Country { get; set; }
    //    public string RequestedBy { get; set; }
    //    public string MatchStatus { get; set; }
    //    public bool Isitblank { get; set; }
    //    public string CountryCode { get; set; }
    //    public string InvestorFlag { get; set; }
    //    public int intRequirementTransID { get; set; }
    //}
    //public class GdcApiDetails
    //{
    //    public string ApiTenant { get; set; }
    //    public string ApiUsername { get; set; }
    //    public string ApiPassword { get; set; }
    //    public string ApiUrl { get; set; }
    //}
    //public class EMails
    //{
    //    public string FromMail { get; set; }
    //    public string ToMail { get; set; }
    //    public string CCMail { get; set; }

    //    public string GCINo { get; set; }
    //    public string Country { get; set; }
    //    public string EntityType { get; set; }
    //    public string Priority { get; set; }
    //    public string Date { get; set; }
    //    public string vcrRequestType { get; set; }
    //    public string IsApproval { get; set; }
    //    public string LegalName { get; set; }
    //    public string ApproveType { get; set; }
    //    public string vcrUniqueID { get; set; }
    //    public string vcrNextActionOwner { get; set; }
    //    public string Reason { get; set; }
    //    public string UserEmail { get; set; }
    //    public string UserName { get; set; }
    //    public int intEntityID { get; set; }

    //}
    //public class GDSCode
    //{
    //    public string vcrCode { get; set; }
    //    public string vcrDescription { get; set; }
    //}
    //public class SourceType
    //{
    //    public string vcrSourceType { get; set; }
    //}
    //public class CommentHistoryDetails
    //{
    //    public string Type { get; set; }
    //    public string UserName { get; set; }

    //    public string Comments { get; set; }
    //    public string DocumentName { get; set; }
    //    public string Date { get; set; }
    //}
    //public class FunctionMaster
    //{
    //    public int FunctionID { get; set; }
    //    public string FunctionName { get; set; }
    //}
    //public class CaseReject
    //{

    //    public int intRejectToFunctionID { get; set; }
    //    public string vcrComment { get; set; }

    //}
    //public class CaseRejectHistory
    //{
    //    public int intCaserejectID { get; set; }

    //    public string CaseRejectedTo { get; set; }
    //    public string CaseRejectedBy { get; set; }
    //    public string CaseRejectedOn { get; set; }
    //    public string CaseRejectedComments { get; set; }

    //}
    //public class FinalSummaryData
    //{
    //    public string vcrManagementSummary { get; set; }
    //    public int CaseMappingID { get; set; }
    //    public int FunctionID { get; set; }
    //    public int OutreachDeferred { get; set; }
    //    public bool IsCheckerReSubmit { get; set; }
    //    public bool IsQCValidate { get; set; }
    //    public bool IsSendToReScreening { get; set; }
    //    public int ScreeningSubCaseID { get; set; }
    //    public int UserID { get; set; }
    //    public string UpdatedNRD { get; set; }

    //    public bool IsDataUpdateChangesAmended { get; set; }
    //}
    //public class TaskTrackingProcess
    //{
    //    public int intCaseID { get; set; }
    //    public string intRPA { get; set; }
    //    public int intFunctionID { get; set; }
    //    public int intCaseMappingID { get; set; }
    //    public int intSubCaseID { get; set; }
    //    public int intSubCaseTypeID { get; set; }
    //    public string strCountry { get; set; }
    //    public string strState { get; set; }
    //    public string strClientNAme { get; set; }
    //    public string strDisplayUniqueID { get; set; }
    //    public int intCaseTypeID { get; set; }

    //}

    //public class CaseSummary
    //{
    //    public string ExistingNRD { get; set; }
    //    public string NextNRD { get; set; }
    //    public string UpdatedNRD { get; set; }
    //    public int IsShowNextReviewDetails { get; set; }
    //    public bool IsAuditTrail { get; set; }
    //    public int intSubCaseId { get; set; }
    //    public int FunctionID { get; set; }
    //    public List<CaseSummaryDetails> lstCaseSummaryDetails { get; set; }
    //}
    //public class CaseSummaryDetails
    //{
    //    public int CaseID { get; set; }
    //    public string FinalComment { get; set; }
    //    public string Stage { get; set; }
    //    public string UserName { get; set; }
    //    public string StartDate { get; set; }
    //    public string CompletionDate { get; set; }
    //}
    public class ScreeningOwner
    {
        public string UniqueID { get; set; }
        public string ScreeningOwnerCase { get; set; }
        public string PartyOwnerCase { get; set; }
        public bool IsScreeningRevokeApplicable { get; set; }
        public string ScreeningownerUserName { get; set; }
    }
    //public class ScreeningtHistory
    //{
    //    public int intScreeningtHistoryID { get; set; }
    //    public string LastScreeningDate { get; set; }
    //    public string ScreeningOwner { get; set; }
    //}
    //public class UserDetailsByFunction
    //{
    //    public int UserId { get; set; }
    //    public string Name { get; set; }
    //    public string vcrRole { get; set; }
    //    public int IsSelected { get; set; }
    //    public string designatedRM { get; set; }
    //}
    //public class CaseTrackingProcess
    //{
    //    public int intCaseID { get; set; }
    //    public string strDisplayUniqueID { get; set; }
    //    public int intFunctionID { get; set; }
    //    public int intCaseMappingID { get; set; }
    //    public int intSubCaseID { get; set; }
    //    public int intSubCaseTypeID { get; set; }
    //    public string CaseAssignedTo { get; set; }
    //    public int CaseStatusID { get; set; }
    //    public string vcrCaseID_CaseSubID { get; set; }
    //    public bool IsKYCCompleted { get; set; }
    //    public int intCaseTypeID { get; set; }
    //    public string CaseAssigedUserID { get; set; }
    //}
    //public class RiskCaseDetails
    //{
    //    public int Count { get; set; }
    //    public string RiskStatus { get; set; }
    //    public string VcrHexColor { get; set; }
    //}
    //public class DUComments
    //{
    //    public string DUComment { get; set; }
    //    public string DUUserName { get; set; }
    //    public int intParentAttributeID { get; set; }
    //    public string DUAddedOn { get; set; }
    //}
    //public class DUSection
    //{
    //    public bool IsDUOnClientDetail { get; set; }
    //    public bool IsDUOnAssociatedParty { get; set; }
    //    public bool IsDUOnProduct { get; set; }
    //    public bool IsDUOnContact { get; set; }
    //}

    //public class DUUserList
    //{
    //    public int intDUCaseMappingID { get; set; }
    //    public int intDUCaseID { get; set; }
    //    public string vcrDataUpdateBy { get; set; }
    //    public string vcrDataUpdateOn { get; set; }
    //}

    //public class DUReviewerUserList
    //{
    //    public int intDUCaseMappingID { get; set; }
    //    public int intDUCaseID { get; set; }
    //    public string vcrDataUpdateBy { get; set; }
    //    public string vcrDataUpdateOn { get; set; }
    //    public string vcrFinalComment { get; set; }
    //    public List<DUUserList> lstDUUserLists { get; set; }
    //}

    //public class AttributeValueMultipleSource
    //{
    //    public string vcrSource { get; set; }
    //    public string vcrAttributeValue { get; set; }
    //    public int intControlId { get; set; }

    //    public List<AttributeValueMultipleSource> lstAttributeValueMultipleSources { get; set; }


    //}

    public class StateOfIncorporation
    {
        public int StateId { get; set; }
        public string StateName { get; set; }

    }
}
