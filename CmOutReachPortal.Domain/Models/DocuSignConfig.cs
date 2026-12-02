namespace CmOutReachPortal.Domain.Models
{
    public class DocuSignConfig
    {
        public string ClientId { get; set; }
        public string ImpersonatedUserId { get; set; }
        public string AuthServer { get; set; }
        public string PrivateKeyFile { get; set; }
        public string ReminderDelay { get; set; }
        public string ReminderFrequency { get; set; }
        public string ExpireAfter { get; set; }
        public string ExpireWarn { get; set; }
        public string ToEmailId { get; set; }
    }
}
