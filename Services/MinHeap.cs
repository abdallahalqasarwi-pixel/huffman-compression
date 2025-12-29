using HuffmanCompressor.Models;

namespace HuffmanCompressor.Services;

// Custom MinHeap implementation using arrays only
public class MinHeap
{
    private HuffmanNode[] _heap;
    private int _size;
    private int _capacity;

    public MinHeap(int capacity)
    {
        _capacity = capacity;
        _heap = new HuffmanNode[capacity];
        _size = 0;
    }

    public int Size => _size;

    public void Insert(HuffmanNode node)
    {
        if (_size >= _capacity)
        {
            // Resize array
            _capacity *= 2;
            var newHeap = new HuffmanNode[_capacity];
            for (int i = 0; i < _size; i++)
            {
                newHeap[i] = _heap[i];
            }
            _heap = newHeap;
        }

        _heap[_size] = node;
        HeapifyUp(_size);
        _size++;
    }

    public HuffmanNode GetMin()
    {
        if (_size == 0)
            throw new InvalidOperationException("Heap is empty");

        var min = _heap[0];
        _size--;
        _heap[0] = _heap[_size];
        _heap[_size] = null;
        
        if (_size > 0)
            HeapifyDown(0);

        return min;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            
            if (_heap[index].Frequency < _heap[parentIndex].Frequency)
            {
                Swap(index, parentIndex);
                index = parentIndex;
            }
            else
            {
                break;
            }
        }
    }

    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int smallest = index;

            if (leftChild < _size && _heap[leftChild].Frequency < _heap[smallest].Frequency)
            {
                smallest = leftChild;
            }

            if (rightChild < _size && _heap[rightChild].Frequency < _heap[smallest].Frequency)
            {
                smallest = rightChild;
            }

            if (smallest != index)
            {
                Swap(index, smallest);
                index = smallest;
            }
            else
            {
                break;
            }
        }
    }

    private void Swap(int i, int j)
    {
        var temp = _heap[i];
        _heap[i] = _heap[j];
        _heap[j] = temp;
    }
}
