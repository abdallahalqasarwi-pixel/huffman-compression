namespace HuffmanCompressor.Services;

public class BitWriter
{
    private byte[] _buffer;
    private int _capacity;
    private int _bytePosition;
    private int _bitPosition;

    public BitWriter(int initialCapacity = 1024)
    {
        _capacity = initialCapacity;
        _buffer = new byte[_capacity];
        _bytePosition = 0;
        _bitPosition = 0;
    }

    public void WriteBit(bool bit)
    {
        if (_bytePosition >= _capacity)
        {
            _capacity *= 2;
            var newBuffer = new byte[_capacity];
            for (int i = 0; i < _buffer.Length; i++)
            {
                newBuffer[i] = _buffer[i];
            }
            _buffer = newBuffer;
        }

        if (bit)
        {
            _buffer[_bytePosition] |= (byte)(1 << (7 - _bitPosition));
        }

        _bitPosition++;
        if (_bitPosition == 8)
        {
            _bitPosition = 0;
            _bytePosition++;
        }
    }

    public void WriteBits(bool[] bits)
    {
        for (int i = 0; i < bits.Length; i++)
        {
            WriteBit(bits[i]);
        }
    }

    public void WriteByte(byte value)
    {
        for (int i = 7; i >= 0; i--)
        {
            WriteBit((value & (1 << i)) != 0);
        }
    }

    public void WriteUShort(ushort value)
    {
        WriteByte((byte)(value >> 8));
        WriteByte((byte)(value & 0xFF));
    }

    public int GetBitPosition()
    {
        return _bytePosition * 8 + _bitPosition;
    }

    public byte[] ToArray()
    {
        int size = _bytePosition + (_bitPosition > 0 ? 1 : 0);
        var result = new byte[size];
        for (int i = 0; i < size; i++)
        {
            result[i] = _buffer[i];
        }
        return result;
    }

    public int GetPaddingBits()
    {
        return _bitPosition > 0 ? 8 - _bitPosition : 0;
    }
}
