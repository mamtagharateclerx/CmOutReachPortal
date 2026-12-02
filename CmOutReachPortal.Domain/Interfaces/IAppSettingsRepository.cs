using CmOutReachPortal.Domain.Models;

namespace CmOutReachPortal.Domain.Interfaces
{
    public interface IAppSettingsRepository
    {
        DocuSignConfig GetDocuSignConfig();
    }
}
