namespace DocShare.Services
{
    public interface IPdfService
    {
        byte[] AddWatermark(byte[] pdfBytes, string watermarkText);
    }
}
