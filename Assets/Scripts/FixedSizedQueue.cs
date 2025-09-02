using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class FixedSizeQueue<T>
{
    readonly ConcurrentQueue<T> queue = new ConcurrentQueue<T>();

    public int Size { get; private set; }

    public FixedSizeQueue(int size)
    {
        Size = size;
    }
    public void Enqueue(T obj)
    {
        queue.Enqueue(obj);

        while (queue.Count > Size)
        {
            T outObj;
            queue.TryDequeue(out outObj);
        }
    }
    public T[] getValue()
    {
        return queue.ToArray();
    }
}
public class FixedSizedQueue
{
    readonly ConcurrentQueue<float> queue = new ConcurrentQueue<float>();

    public int Size { get; private set; }

    public FixedSizedQueue(int size)
    {
        Size = size;
    }

    public void Enqueue(float obj)
    {
        queue.Enqueue(obj);

        while (queue.Count > Size)
        {
            float outObj;
            queue.TryDequeue(out outObj);
        }
    }
    public float Mean()
    {
        var a = queue.ToArray();
        float sum = 0.0f; ;
        foreach (float b in a)
        {
            sum = sum + b;
        }
        return sum / Size;
    }
    public float[] getValue()
    {
        return queue.ToArray();
    }
    public float[] getDiff()
    {
        float[] data = queue.ToArray();
        float[] output = new float[data.Length - 1];
        for (int i = 0; i < data.Length-1; i++)
        {
            output[i] = data[i + 1] - data[i];
        }
        return output;
    }
    public float weightedMean()
    {
        if (queue.ToArray().Length == 1)
        {
            return queue.ToArray()[0]; 
        }
        float output = 0f;
        float[] diff = getDiff();
        int div = 0;
        for(int i=1; i < diff.Length; i++)
        {
            output += diff[i] * i;
            div += i;
        }
        return output / div;
    }
}