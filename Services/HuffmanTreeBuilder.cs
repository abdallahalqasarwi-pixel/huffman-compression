using HuffmanCompressor.Models;

namespace HuffmanCompressor.Services;

public class HuffmanTreeBuilder
{
    public HuffmanNode BuildTree(int[] frequencies)
    {
        int count = 0;
        for (int i = 0; i < 256; i++)
        {
            if (frequencies[i] > 0)
                count++;
        }

        if (count == 0)
            return null;

        if (count == 1)
        {
            for (int i = 0; i < 256; i++)
            {
                if (frequencies[i] > 0)
                {
                    var leaf = new HuffmanNode((byte)i, frequencies[i]);
                    return new HuffmanNode(frequencies[i], leaf, null);
                }
            }
        }

        var heap = new MinHeap(count);

        for (int i = 0; i < 256; i++)
        {
            if (frequencies[i] > 0)
            {
                heap.Insert(new HuffmanNode((byte)i, frequencies[i]));
            }
        }

        while (heap.Size > 1)
        {
            var left = heap.GetMin();
            var right = heap.GetMin();

            var parent = new HuffmanNode(left.Frequency + right.Frequency, left, right);
            heap.Insert(parent);
        }

        return heap.GetMin();
    }

    public void GenerateCodes(HuffmanNode root, bool[] currentCode, int depth, bool[][] codes)
    {
        if (root == null)
            return;

        if (root.IsLeaf)
        {
            codes[root.Symbol] = new bool[depth];
            for (int i = 0; i < depth; i++)
            {
                codes[root.Symbol][i] = currentCode[i];
            }
            return;
        }

        if (depth >= currentCode.Length)
        {
            var newCode = new bool[currentCode.Length * 2];
            for (int i = 0; i < currentCode.Length; i++)
            {
                newCode[i] = currentCode[i];
            }
            currentCode = newCode;
        }

        currentCode[depth] = false;
        GenerateCodes(root.Left, currentCode, depth + 1, codes);

        currentCode[depth] = true;
        GenerateCodes(root.Right, currentCode, depth + 1, codes);
    }

    public int CalculateTreeHeight(HuffmanNode node)
    {
        if (node == null)
            return 0;

        if (node.IsLeaf)
            return 1;

        int leftHeight = CalculateTreeHeight(node.Left);
        int rightHeight = CalculateTreeHeight(node.Right);

        return 1 + (leftHeight > rightHeight ? leftHeight : rightHeight);
    }

    public int CountNodes(HuffmanNode node)
    {
        if (node == null)
            return 0;

        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }
}
