using Microsoft.AspNetCore.Mvc;
using HuffmanCompressor.Services;
using HuffmanCompressor.Models;

namespace HuffmanCompressor.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var model = new CompressionViewModel();
        if (TempData["Error"] is string error)
        {
            model.Error = error;
        }

        return View(model);
    }

    [HttpPost]
    public IActionResult Compress(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return View("Index", new CompressionViewModel
            {
                Error = "Please select a file to compress."
            });
        }

        try
        {
            byte[] fileData;
            using (var memoryStream = new MemoryStream())
            {
                file.CopyTo(memoryStream);
                fileData = memoryStream.ToArray();
            }

            var compressor = new HuffmanCompressorService();
            var result = compressor.Compress(fileData, file.FileName);

            var model = new CompressionViewModel
            {
                Report = result.Report,
                CompressedFileName = Path.GetFileNameWithoutExtension(file.FileName) + ".huf",
                CompressedDataBase64 = Convert.ToBase64String(result.CompressedData)
            };

            return View("Index", model);
        }
        catch (Exception ex)
        {
            return View("Index", new CompressionViewModel
            {
                Error = $"Compression failed: {ex.Message}"
            });
        }
    }

    [HttpPost]
    public IActionResult Decompress(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please select a .huf file to decompress.";
            return RedirectToAction("Index");
        }

        if (!file.FileName.EndsWith(".huf"))
        {
            TempData["Error"] = "Please select a valid .huf file.";
            return RedirectToAction("Index");
        }

        try
        {
            byte[] fileData;
            using (var memoryStream = new MemoryStream())
            {
                file.CopyTo(memoryStream);
                fileData = memoryStream.ToArray();
            }

            var decompressor = new HuffmanDecompressorService();
            var decompressedData = decompressor.Decompress(fileData);

            var originalFileName = !string.IsNullOrWhiteSpace(decompressedData.OriginalFileName)
                ? decompressedData.OriginalFileName
                : Path.GetFileNameWithoutExtension(file.FileName);
            
            return File(decompressedData.Data, "application/octet-stream", originalFileName);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Decompression failed: {ex.Message}";
            return RedirectToAction("Index");
        }
    }
}
