namespace CmOutReachPortal.MVC.Models
{
    public class PreviewDocumentRequest
    {
        public int intCaseID { get; set; }
        public int entityId { get; set; }
        public string ackDate { get; set; } = "";
        public string ackName { get; set; } = "";
        public string ackTitle { get; set; } = "";
        public bool isReviewDocument { get; set; } = false;
    }
}
