using System.Diagnostics;

namespace DocShare.Services
{

    //Sunucuda LibreOffice olmalı.
    public class OfficeConversionService : IOfficeConversionService
    {
        private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "docconv");

        public OfficeConversionService()
        {
            if (!Directory.Exists(_tempDir)) Directory.CreateDirectory(_tempDir);
        }

        public async Task<byte[]> ConvertToPdfAsync(string inputPath)
        {
            var fi = new FileInfo(inputPath);
            var psi = new ProcessStartInfo
            {
                FileName = "soffice",
                Arguments = $"--headless --convert-to pdf --outdir \"{_tempDir}\" \"{fi.FullName}\"",
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using var p = Process.Start(psi) ?? throw new InvalidOperationException("LibreOffice başlatılamadı.");
            await p.WaitForExitAsync();

            var outFile = Path.Combine(_tempDir, Path.GetFileNameWithoutExtension(fi.Name) + ".pdf");
            if (!File.Exists(outFile)) throw new Exception("Dönüştürme başarısız: çıktı bulunamadı.");

            var bytes = await File.ReadAllBytesAsync(outFile);
            File.Delete(outFile);
            return bytes;
        }
    }
}
