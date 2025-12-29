using System.Text;
using HuffmanCompressor.Models;

namespace HuffmanCompressor.Services;

public class HuffmanCompressorService
{
    public CompressionResult Compress(byte[] data, string originalFileName)
    {
        var report = new CompressionReport();
        report.OriginalSizeBytes = data.Length;
        var safeFileName = originalFileName ?? string.Empty;
        safeFileName = Path.GetFileName(safeFileName);
        report.OriginalFileName = string.IsNullOrWhiteSpace(safeFileName) ? "output" : safeFileName;
        report.OriginalExtension = Path.GetExtension(report.OriginalFileName);
        var fileNameBytes = Encoding.UTF8.GetBytes(report.OriginalFileName);

        var frequencies = new int[256];
        for (int i = 0; i < data.Length; i++)
        {
            frequencies[data[i]]++;
        }

        for (int i = 0; i < 256; i++)
        {
            report.ByteFrequencies[i] = frequencies[i];
            if (frequencies[i] > 0)
                report.UniqueSymbolCount++;
        }

        var treeBuilder = new HuffmanTreeBuilder();
        var root = treeBuilder.BuildTree(frequencies);

        if (root != null)
        {
            report.TreeHeight = treeBuilder.CalculateTreeHeight(root);
            report.TotalNodeCount = treeBuilder.CountNodes(root);
            report.LeafNodeCount = report.UniqueSymbolCount;
        }

        var codes = new bool[256][];
        if (root != null)
        {
            var currentCode = new bool[256];
            treeBuilder.GenerateCodes(root, currentCode, 0, codes);
        }

        var writer = new BitWriter();

        ushort leafCount = (ushort)report.UniqueSymbolCount;
        writer.WriteUShort(leafCount);

        var fileNameLength = (ushort)Math.Min(fileNameBytes.Length, ushort.MaxValue);
        writer.WriteUShort(fileNameLength);
        for (int i = 0; i < fileNameLength; i++)
        {
            writer.WriteByte(fileNameBytes[i]);
        }

        var treeStructureStart = writer.GetBitPosition();
        var leafSymbols = new byte[leafCount];
        int leafIndex = 0;
        if (root != null)
        {
            SerializeTree(root, writer, leafSymbols, ref leafIndex);
        }
        
        var treeStructureEnd = writer.GetBitPosition();
        report.TreeStructureBits = treeStructureEnd - treeStructureStart;

        for (int i = 0; i < leafCount; i++)
        {
            writer.WriteByte(leafSymbols[i]);
        }

        report.LeafSymbolsCount = leafCount;

        var dataStartBit = writer.GetBitPosition();
        
        if (root != null)
        {
            for (int i = 0; i < data.Length; i++)
            {
                var code = codes[data[i]];
                if (code != null)
                {
                    writer.WriteBits(code);
                }
            }
        }

        report.PaddingBits = writer.GetPaddingBits();

        var compressedData = writer.ToArray();
        report.CompressedSizeBytes = compressedData.Length;

        var headerLength = (dataStartBit + 7) / 8;
        report.HeaderSizeBytes = headerLength;
        report.HeaderBytes = new byte[headerLength];
        Array.Copy(compressedData, report.HeaderBytes, headerLength);

        report.CompressionRatio = report.OriginalSizeBytes > 0
            ? (double)report.CompressedSizeBytes / report.OriginalSizeBytes
            : 0;
        report.SpaceSavedPercentage = report.OriginalSizeBytes > 0
            ? (1 - report.CompressionRatio) * 100
            : 0;

        return new CompressionResult
        {
            CompressedData = compressedData,
            Report = report
        };
    }

    private void SerializeTree(HuffmanNode node, BitWriter writer, byte[] leafSymbols, ref int leafIndex)
    {
        if (node == null)
            return;

        if (node.IsLeaf)
        {
            writer.WriteBit(true); // 1 for leaf
            leafSymbols[leafIndex++] = node.Symbol;
        }
        else
        {
            writer.WriteBit(false); // 0 for internal node
            SerializeTree(node.Left, writer, leafSymbols, ref leafIndex);
            SerializeTree(node.Right, writer, leafSymbols, ref leafIndex);
        }
    }
}
