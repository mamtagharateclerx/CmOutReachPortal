namespace CmOutReachPortal.Application.Interfaces
{
    public interface IDocuSignService
    {
        string SendEnvelope(string signerEmail, string signerName, string emailSubject, string emailBlurb, byte[] pdfBytes);
    }
}
