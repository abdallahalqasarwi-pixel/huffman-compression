namespace HuffmanCompressor.Models;

public class CompressionViewModel
{
    public CompressionReport Report { get; set; }
    public string CompressedFileName { get; set; }
    public string CompressedDataBase64 { get; set; }
    public string Error { get; set; }
}
