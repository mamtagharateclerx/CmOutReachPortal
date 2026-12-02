using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmOutReachPortal.Application.Services
{
    public class ClientOnboardingService : IClientOnboardingService
    {
        private readonly IClientOnboardingRepository _ClientOnboarding;

        public ClientOnboardingService(IClientOnboardingRepository ClientOnboardingRepository)
        {
            _ClientOnboarding = ClientOnboardingRepository;
        }

        public ClientOnboardingSaveResult SaveClientOnboardingData(List<ClientOnboardingRecord> Records, List<ClientOnboardingfiledetails> filedetails, int userid, string action, List<ClientOnboardingJsonfiletobedeleteddetails> filetodeletedb, string entityid, SaveCaptureData[] obj)
        {
            return _ClientOnboarding.SaveClientOnboardingData(Records, filedetails, userid, action, filetodeletedb, entityid, obj);
        }
        //public List<(string Value, string Text)> GetCountryList()
        //{
        //    return _ClientOnboarding.GetCountryList();
        //}
        public ClientOnboardingLoadResult LoadClientOnboardingData(int userid, int intCaseID, int entityid)
        {
            return _ClientOnboarding.LoadClientOnboardingData(userid, intCaseID, entityid);
        }
        public RequirementDetails GetRequirmentDetails(int intCaseID)
        {
            return _ClientOnboarding.GetRequirmentDetails(intCaseID);
        }
        public string DeleteMultiAttributeRow(int rowID, int EntityID, int intRequirementID)
        {
            return _ClientOnboarding.DeleteMultiAttributeRow(rowID, EntityID, intRequirementID);
        }
        public List<AttributeControls> GetDerivedValues(int intID)
        {
            return _ClientOnboarding.GetDerivedValues(intID);
        }
        public void InsertClientOnboardingPdf(int entityId, int requirementId, string fileName, int userId)
        {
            _ClientOnboarding.InsertClientOnboardingPdf(entityId, requirementId, fileName, userId);
        }
    }
}

