namespace HuffmanCompressor.Models;

public class HuffmanNode
{
    public byte Symbol { get; set; }
    public int Frequency { get; set; }
    public HuffmanNode Left { get; set; }
    public HuffmanNode Right { get; set; }
    public bool IsLeaf => Left == null && Right == null;

    public HuffmanNode(byte symbol, int frequency)
    {
        Symbol = symbol;
        Frequency = frequency;
        Left = null;
        Right = null;
    }

    public HuffmanNode(int frequency, HuffmanNode left, HuffmanNode right)
    {
        Symbol = 0;
        Frequency = frequency;
        Left = left;
        Right = right;
    }
}
