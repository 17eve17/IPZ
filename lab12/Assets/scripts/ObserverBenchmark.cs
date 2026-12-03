using System;
using System.Diagnostics;
using UnityEngine;

public class ObserverBenchmark : MonoBehaviour
{
    private event Action<int> Changed;
    private int firstTotal;
    private int secondTotal;

    void Start()
    {
        const int iterations = 100000;

        Changed += FirstHandler;
        Changed += SecondHandler;

        // Пробний виклик обох варіантів перед вимірюванням.
        FirstHandler(1);
        SecondHandler(1);
        Changed?.Invoke(1);

        Stopwatch timer = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            FirstHandler(1);
            SecondHandler(1);
        }
        timer.Stop();
        double directTime = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        for (int i = 0; i < iterations; i++)
        {
            Changed?.Invoke(1);
        }
        timer.Stop();
        double eventTime = timer.Elapsed.TotalMilliseconds;

        Changed -= FirstHandler;
        Changed -= SecondHandler;

        UnityEngine.Debug.Log($"Прямі виклики: {directTime:F3} мс");
        UnityEngine.Debug.Log($"Виклики через подію: {eventTime:F3} мс");
        UnityEngine.Debug.Log($"Контрольні суми: {firstTotal} і {secondTotal}");
    }

    void FirstHandler(int value)
    {
        firstTotal += value;
    }

    void SecondHandler(int value)
    {
        secondTotal += value;
    }
}