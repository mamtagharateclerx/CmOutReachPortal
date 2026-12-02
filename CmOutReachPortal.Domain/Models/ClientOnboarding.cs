using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CmOutReachPortal.Domain.Models
{
    public class ClientOnboarding
    {
    }

    public class ClientOnboardingSaveResult
    {
        public string result { get; set; }
        public string error { get; set; }
    }

    public class ClientOnboardingdetail
    {
        public List<ClientOnboardingRecord> Records { get; set; }
    }

    public class ClientOnboardingRecord
    {
        public string requirementid { get; set; }
        public string externalcomments { get; set; }


    }

    public class ClientOnboardingfiledetails
    {
        public int pendingrequirementid { get; set; }
        public string filename { get; set; }

    }
    
    public class ClientOnboardingJsonfiledetails
    {
        public int pendingrequirementid { get; set; }
        public string filename { get; set; }

    }

    public class ClientOnboardingJsonfiletobedeleteddetails
    {
        public int pendingrequirementid { get; set; }
        public string filename { get; set; }
        public string documentid { get; set; }

    }
    public class RequirementDetails
    {
        public List<MasterValues> MasterValues { get; set; }
        public List<CaseRequirementTransIDs> TransID { get; set; }
    }

    public class ClientOnboardingLoadResult
    {
        public List<ClientOnboardingAttribute> Attributes { get; set; }
        public List<ClientRequirementComment> Comments { get; set; }
        public List<ClientRequirementDocument> Documents { get; set; }
        public int intEntityStatusID { get; set; }


    }
 public class CaseRequirementTransIDs
    {
        public int RequirementTransId { get; set; }
        public int intCaseRequirementID { get; set; }
    }
    public class ClientOnboardingAttribute
    {
        public int intAttributeID { get; set; }
        public string UpdatedValue { get; set; }
        public int RowID { get; set; }
        public int RequirementTransId { get; set; }
        public int intCaseRequirementID { get; set; }
        //public string Comments { get; set; }
        //public string Documents { get; set; }
    }

    public class ClientRequirementComment
    {
        public int RequirementId { get; set; }
        public int RequirementTransId { get; set; }
        public string ClientComment { get; set; }
        public string Admincomment { get; set; }
        public string RequirementName { get; set; }
        public string RequirementDetail { get; set; }
    }

    public class ClientRequirementDocument
    {
        public int RequirementId { get; set; }
        public string DocumentName { get; set; }
    }

    //public class SaveCaptureData
    //{
    //    public int intAttributeID { get; set; }
    //    public string UpdatedValue { get; set; }
    //    //public string UploadFile { get; set; }
    //    //public string UploadFileName { get; set; }
    //    public int SectionID { get; set; }
    //    public int RowID { get; set; }
    //    public bool IsMultiple { get; set; }
    //    public int RequirementTransId { get; set; }
    //    public int intCasePendingRequirementID { get; set; }
    //    //public string InternalComments { get; set; }
    //    //public string ExternalComments { get; set; }
    //    public string NextAction { get; set; }
    //    public int intActionStatus { get; set; }

    //    //public string isPopup { get; set; } // Added new for Party Master Changes

    //    //public bool IsRiskCalculate { get; set; }
    //}
}
