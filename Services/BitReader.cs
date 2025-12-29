namespace HuffmanCompressor.Services;

// Custom BitReader for reading bits from a byte array
public class BitReader
{
    private byte[] _data;
    private int _bytePosition;
    private int _bitPosition;
    private int _totalBytes;

    public BitReader(byte[] data, int startByte = 0)
    {
        _data = data;
        _totalBytes = data.Length;
        _bytePosition = startByte;
        _bitPosition = 0;
    }

    public bool ReadBit()
    {
        if (_bytePosition >= _totalBytes)
            throw new InvalidOperationException("End of data reached");

        bool bit = (_data[_bytePosition] & (1 << (7 - _bitPosition))) != 0;
        
        _bitPosition++;
        if (_bitPosition == 8)
        {
            _bitPosition = 0;
            _bytePosition++;
        }

        return bit;
    }

    public byte ReadByte()
    {
        byte value = 0;
        for (int i = 7; i >= 0; i--)
        {
            if (ReadBit())
            {
                value |= (byte)(1 << i);
            }
        }
        return value;
    }

    public ushort ReadUShort()
    {
        byte high = ReadByte();
        byte low = ReadByte();
        return (ushort)((high << 8) | low);
    }

    public bool HasMoreData()
    {
        return _bytePosition < _totalBytes;
    }

    public int GetBytePosition()
    {
        return _bytePosition;
    }

    public void SetPosition(int bytePos, int bitPos)
    {
        _bytePosition = bytePos;
        _bitPosition = bitPos;
    }
}
