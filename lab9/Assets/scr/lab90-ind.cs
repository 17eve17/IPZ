using UnityEngine;

public class Lab9_Independent : MonoBehaviour
{
    void Start()
    {
        GameSettings.Instance.MusicEnabled = false;
        Debug.Log("Музика в налаштуваннях: " +
            (GameSettings.Instance.MusicEnabled ? "увімкнена" : "вимкнена"));

        EventManager itemEvents = new EventManager();
        itemEvents.Subscribe(new AchievementSystem());

        for (int i = 1; i <= 2; i++)
        {
            Debug.Log("Підібрано монету №" + i);
            itemEvents.Notify();
        }
    }
}

public sealed class GameSettings
{
    public static GameSettings Instance { get; } = new GameSettings();
    public bool MusicEnabled { get; set; } = true;

    private GameSettings()
    {
    }
}

public class AchievementSystem : ISubscriber
{
    private int collectedCoins;

    public void UpdateUI()
    {
        collectedCoins++;

        if (collectedCoins == 2)
        {
            Debug.Log("Відкрито досягнення: Збирач монет!");
        }
    }
}