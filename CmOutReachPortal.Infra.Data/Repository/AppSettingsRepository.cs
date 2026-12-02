using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;
using CmOutReachPortal.Infra.Data.ContextDB;
using Microsoft.ApplicationBlocks.Data;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CmOutReachPortal.Infra.Data.Repository
{
    public class AppSettingsRepository : IAppSettingsRepository
    {
        private readonly CmOutReachPortalDbContext _dbContext;
        public IConfiguration _Configuration { get; }

        public AppSettingsRepository(IConfiguration configuration, CmOutReachPortalDbContext dbContext)
        {
            _Configuration = configuration;
            _dbContext = dbContext;
        }

        public DocuSignConfig GetDocuSignConfig()
        {
            string connstr = _dbContext.GetConn("ClientDatabase");

            DataSet ds = SqlHelper.ExecuteDataset(connstr, CommandType.StoredProcedure,
                "[dbo].[USP_GetAppSettingData_Docusign]");

            if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                return new DocuSignConfig();

            var row = ds.Tables[0].Rows[0];
            return new DocuSignConfig
            {
                ClientId           = row["IP_DocusignClientId"]?.ToString()           ?? "",
                ImpersonatedUserId = row["IP_DocusignImpersonatedUserID"]?.ToString() ?? "",
                AuthServer         = row["IP_DocusignAuthServer"]?.ToString()         ?? "account-d.docusign.com",
                PrivateKeyFile     = row["IP_DocusignPrivateKeyFile"]?.ToString()     ?? "",
                ReminderDelay      = row["IP_DocusignReminderDelay"]?.ToString()      ?? "3",
                ReminderFrequency  = row["IP_DocusignReminderFrequency"]?.ToString()  ?? "2",
                ExpireAfter        = row["IP_DocusignExpireAfter"]?.ToString()        ?? "20",
                ExpireWarn         = row["IP_DocusignExpireWarn"]?.ToString()         ?? "2",
                ToEmailId          = row["IP_DocusignToEmailId"]?.ToString()          ?? ""
            };
        }
    }
}
