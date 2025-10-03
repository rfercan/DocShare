using DocShare.Models;
using DocShare.Options;
using DocShare.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DocShare.Controllers
{
    [Authorize]
    public class DocumentsController : Controller
    {
        private readonly DocumentOptions _opts;
        private readonly IPdfService _pdfService;
        private readonly IOfficeConversionService _conv;

        public DocumentsController(IOptions<DocumentOptions> options, IPdfService pdfService, IOfficeConversionService conv)
        {
            _opts = options.Value;
            _pdfService = pdfService;
            _conv = conv;
        }

        public IActionResult Index()
        {
            var root = Path.GetFullPath(_opts.DocumentRoot);
            if (!Directory.Exists(root)) return View(new List<DocumentItem>());

            var files = Directory.EnumerateFiles(root)
                .Select(p => new DocumentItem { FileName = Path.GetFileName(p), Size = new FileInfo(p).Length })
                .Where(d => _opts.AllowedExtensions.Contains(Path.GetExtension(d.FileName), StringComparer.OrdinalIgnoreCase))
                .ToList();

            return View(files);
        }

        public async Task<IActionResult> ViewFile(string fileName)
        {
            var path = SafeGetPath(fileName);
            if (path == null) return NotFound();

            var pdfBytes = await PreparePdfBytes(path);
            var wm = GetWatermarkText();
            var outBytes = _pdfService.AddWatermark(pdfBytes, wm);

            return File(outBytes, "application/pdf", enableRangeProcessing: true);
        }

        public async Task<IActionResult> Download(string fileName)
        {
            var path = SafeGetPath(fileName);
            if (path == null) return NotFound();

            var pdfBytes = await PreparePdfBytes(path);
            var wm = GetWatermarkText();
            var outBytes = _pdfService.AddWatermark(pdfBytes, wm);

            return File(outBytes, "application/pdf", Path.GetFileNameWithoutExtension(fileName) + ".pdf");
        }

        private string GetWatermarkText()
        {
            var user = User.Identity?.Name ?? "anonymous";
            return $"{user}"; //— {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} (UTC)
        }

        private string? SafeGetPath(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;
            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return null;

            var full = Path.GetFullPath(Path.Combine(_opts.DocumentRoot, fileName));
            var docRoot = Path.GetFullPath(_opts.DocumentRoot) + Path.DirectorySeparatorChar;
            if (!full.StartsWith(docRoot, StringComparison.OrdinalIgnoreCase)) return null;
            if (!System.IO.File.Exists(full)) return null;
            if (!_opts.AllowedExtensions.Contains(Path.GetExtension(full), StringComparer.OrdinalIgnoreCase)) return null;
            return full;
        }

        private async Task<byte[]> PreparePdfBytes(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (ext == ".pdf")
            {
                return await System.IO.File.ReadAllBytesAsync(filePath);
            }
            else
            {
                return await _conv.ConvertToPdfAsync(filePath);
            }
        }
    }
}
