using System.Text;
using HuffmanCompressor.Models;

namespace HuffmanCompressor.Services;

public class HuffmanDecompressorService
{
    public DecompressionResult Decompress(byte[] compressedData)
    {
        var reader = new BitReader(compressedData);

        ushort leafCount = reader.ReadUShort();

        string originalFileName = string.Empty;
        ushort fileNameLength = 0;

        try
        {
            fileNameLength = reader.ReadUShort();
        }
        catch
        {
            reader.SetPosition(2, 0);
        }

        if (fileNameLength > 0)
        {
            var remainingBytes = compressedData.Length - reader.GetBytePosition();
            if (fileNameLength <= remainingBytes)
            {
                var nameBytes = new byte[fileNameLength];
                int bytesRead = 0;
                for (int i = 0; i < fileNameLength; i++)
                {
                    if (!reader.HasMoreData())
                        break;

                    nameBytes[i] = reader.ReadByte();
                    bytesRead++;
                }
                originalFileName = Encoding.UTF8.GetString(nameBytes, 0, bytesRead);
            }
            else
            {
                reader.SetPosition(2, 0);
                fileNameLength = 0;
            }
        }

        if (leafCount == 0)
        {
            return new DecompressionResult
            {
                Data = Array.Empty<byte>(),
                OriginalFileName = originalFileName
            };
        }

        int leafIndex = 0;
        var leafSymbols = new byte[leafCount];

        var root = DeserializeTree(reader, leafSymbols, ref leafIndex, leafCount);

        leafSymbols = new byte[leafCount];
        for (int i = 0; i < leafCount; i++)
        {
            leafSymbols[i] = reader.ReadByte();
        }

        leafIndex = 0;
        AssignSymbolsToLeaves(root, leafSymbols, ref leafIndex);

        var decodedData = new byte[1024];
        int decodedSize = 0;
        int capacity = 1024;

        var currentNode = root;

        while (reader.HasMoreData())
        {
            try
            {
                bool bit = reader.ReadBit();

                currentNode = bit ? currentNode.Right : currentNode.Left;

                if (currentNode == null)
                    break;

                if (currentNode.IsLeaf)
                {
                    if (decodedSize >= capacity)
                    {
                        capacity *= 2;
                        var newData = new byte[capacity];
                        for (int i = 0; i < decodedSize; i++)
                        {
                            newData[i] = decodedData[i];
                        }
                        decodedData = newData;
                    }

                    decodedData[decodedSize++] = currentNode.Symbol;
                    currentNode = root;
                }
            }
            catch
            {
                break;
            }
        }

        var result = new byte[decodedSize];
        for (int i = 0; i < decodedSize; i++)
        {
            result[i] = decodedData[i];
        }

        return new DecompressionResult
        {
            Data = result,
            OriginalFileName = originalFileName
        };
    }

    private HuffmanNode DeserializeTree(BitReader reader, byte[] leafSymbols, ref int leafIndex, int totalLeaves)
    {
        if (leafIndex >= totalLeaves)
            return null;

        bool isLeaf = reader.ReadBit();

        if (isLeaf)
        {
            leafIndex++;
            return new HuffmanNode(0, 0);
        }
        else
        {
            var left = DeserializeTree(reader, leafSymbols, ref leafIndex, totalLeaves);
            var right = DeserializeTree(reader, leafSymbols, ref leafIndex, totalLeaves);
            return new HuffmanNode(0, left, right);
        }
    }

    private void AssignSymbolsToLeaves(HuffmanNode node, byte[] leafSymbols, ref int leafIndex)
    {
        if (node == null)
            return;

        if (node.IsLeaf)
        {
            node.Symbol = leafSymbols[leafIndex++];
            return;
        }

        AssignSymbolsToLeaves(node.Left, leafSymbols, ref leafIndex);
        AssignSymbolsToLeaves(node.Right, leafSymbols, ref leafIndex);
    }
}
