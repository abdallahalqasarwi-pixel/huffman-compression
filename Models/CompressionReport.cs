namespace HuffmanCompressor.Models;

public class CompressionReport
{
    // Frequency table data (using arrays instead of collections)
    public int[] ByteFrequencies { get; set; } // Size 256
    public int UniqueSymbolCount { get; set; }

    // Original file metadata
    public string OriginalFileName { get; set; } = string.Empty;
    public string OriginalExtension { get; set; } = string.Empty;
    
    // Tree information
    public int LeafNodeCount { get; set; }
    public int TreeHeight { get; set; }
    public int TotalNodeCount { get; set; }
    
    // Header information
    public int HeaderSizeBytes { get; set; }
    public int TreeStructureBits { get; set; }
    public int LeafSymbolsCount { get; set; }
    public int PaddingBits { get; set; }
    public byte[] HeaderBytes { get; set; } = Array.Empty<byte>();
    
    // Compression statistics
    public long OriginalSizeBytes { get; set; }
    public long CompressedSizeBytes { get; set; }
    public double CompressionRatio { get; set; }
    public double SpaceSavedPercentage { get; set; }

    public CompressionReport()
    {
        ByteFrequencies = new int[256];
    }
}
