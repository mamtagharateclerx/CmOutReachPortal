using CmOutReachPortal.Application.Services;
using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmOutReachPortal.Application.Interfaces
{
    public interface IClientOnboardingService
    {
        //List<(string Value, string Text)> GetCountryList();
        ClientOnboardingSaveResult SaveClientOnboardingData(List<ClientOnboardingRecord> Records, List<ClientOnboardingfiledetails> filedetails, int userid, string action, List<ClientOnboardingJsonfiletobedeleteddetails> filetodeletedb, string entityid, SaveCaptureData[] obj);
        ClientOnboardingLoadResult LoadClientOnboardingData(int userid, int intCaseID, int entityid);
        public RequirementDetails GetRequirmentDetails(int intCaseID);
        public string DeleteMultiAttributeRow(int rowID, int EntityID, int intRequirementID);
        public List<AttributeControls>  GetDerivedValues(int intID);
        public void InsertClientOnboardingPdf(int entityId, int requirementId, string fileName, int userId);
    }
}
