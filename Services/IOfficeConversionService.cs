namespace DocShare.Services
{
    public interface IOfficeConversionService
    {
        Task<byte[]> ConvertToPdfAsync(string inputPath);
    }
}
