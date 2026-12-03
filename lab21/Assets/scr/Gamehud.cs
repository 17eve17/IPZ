using UnityEngine;

[RequireComponent(typeof(GameManager))]
public class GameHud : MonoBehaviour
{
    private GameManager game;
    private int health;
    private int coins;
    private string status = "Очікування запуску";

    void OnEnable()
    {
        game = GetComponent<GameManager>();
        health = game.Health;
        coins = game.Coins;

        game.OnGameStarted += ShowStart;
        game.OnStatsChanged += UpdateStats;
    }

    void OnDisable()
    {
        game.OnGameStarted -= ShowStart;
        game.OnStatsChanged -= UpdateStats;
    }

    void ShowStart()
    {
        status = "Збери три монети";
    }

    void UpdateStats(int newHealth, int newCoins)
    {
        health = newHealth;
        coins = newCoins;

        if (health == 0)
        {
            status = "Гру завершено";
        }
        else if (coins >= 3)
        {
            status = "Перемога! Усі монети зібрано";
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 310, 25), status);
        GUI.Label(new Rect(20, 45, 250, 25), $"HP: {health} | Монети: {coins}/3");
    }
}