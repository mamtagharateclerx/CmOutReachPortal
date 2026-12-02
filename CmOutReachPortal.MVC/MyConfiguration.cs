namespace CmOutReachPortal.MVC
{
    public class MyConfiguration
    {
        public string EmailFromRecipient { get; set; }
        public string appURL { get; set; }
        public string smtpServer { get; set; }
        public string MailLog { get; set; }
        public int SessionExpireNotificationMinutes { get; set; }
        public int ExpireMinutes { get; set; }
        public string IsDocuSignApplicable { get; set; }
    }
}