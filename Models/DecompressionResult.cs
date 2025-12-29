namespace HuffmanCompressor.Models;

public class DecompressionResult
{
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public string OriginalFileName { get; set; } = string.Empty;
}
