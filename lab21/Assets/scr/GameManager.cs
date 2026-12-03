using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action OnGameStarted;
    public event Action<int, int> OnStatsChanged;

    public int Health { get; private set; } = 100;
    public int Coins { get; private set; }
    public bool IsRunning { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void StartGame()
    {
        Health = 100;
        Coins = 0;
        IsRunning = true;

        Debug.Log("GameManager: гру розпочато.");
        OnGameStarted?.Invoke();
        OnStatsChanged?.Invoke(Health, Coins);
    }

    public void CollectCoin()
    {
        if (!IsRunning)
        {
            return;
        }

        Coins++;
        IsRunning = Coins < 3;
        OnStatsChanged?.Invoke(Health, Coins);
    }

    public void TakeDamage(int amount)
    {
        if (!IsRunning)
        {
            return;
        }

        Health = Mathf.Max(0, Health - amount);
        IsRunning = Health > 0;
        OnStatsChanged?.Invoke(Health, Coins);
    }
}