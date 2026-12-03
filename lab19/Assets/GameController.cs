using UnityEngine;

public class AudioSystem
{
    private readonly AudioSource source;

    public AudioSystem(AudioSource source)
    {
        this.source = source;
    }

    public void PlayMusic()
    {
        if (source.clip == null)
        {
            Debug.LogWarning("AudioSystem: признач аудіокліп в Inspector.");
            return;
        }

        source.loop = true;
        source.Play();
        Debug.Log("AudioSystem: музику запущено.");
    }

    public void StopMusic()
    {
        source.Stop();
        Debug.Log("AudioSystem: музику зупинено.");
    }
}

public class SaveSystem
{
    private const string SaveKey = "Lab19_CompletedSessions";

    public int LoadGame()
    {
        int sessions = PlayerPrefs.GetInt(SaveKey, 0);
        Debug.Log("SaveSystem: завантажено кількість сеансів - " + sessions);
        return sessions;
    }

    public void SaveGame(int sessions)
    {
        PlayerPrefs.SetInt(SaveKey, sessions);
        PlayerPrefs.Save();
        Debug.Log("SaveSystem: збережено кількість сеансів - " + sessions);
    }
}

public class UISystem
{
    public string Status { get; private set; } = "Гра ще не запущена";

    public void ShowMainMenu()
    {
        Status = "Головне меню";
        Debug.Log("UISystem: показано головне меню.");
    }

    public void ShowExitScreen()
    {
        Status = "Сеанс завершено";
        Debug.Log("UISystem: показано екран завершення.");
    }
}

public class AnalyticsSystem
{
    public void TrackEvent(string eventName)
    {
        Debug.Log("AnalyticsSystem: " + eventName);
    }
}

public class GameFacade
{
    private readonly AudioSystem audio;
    private readonly SaveSystem save = new SaveSystem();
    private readonly UISystem ui = new UISystem();
    private readonly AnalyticsSystem analytics = new AnalyticsSystem();

    public string Status => ui.Status;
    public int CompletedSessions { get; private set; }
    public bool IsRunning { get; private set; }

    public GameFacade(AudioSource source)
    {
        audio = new AudioSystem(source);
    }

    public void StartGame()
    {
        if (IsRunning)
        {
            return;
        }

        audio.PlayMusic();
        ui.ShowMainMenu();
        CompletedSessions = save.LoadGame();
        IsRunning = true;
        analytics.TrackEvent("Гру запущено");
        Debug.Log("GameFacade: гру запущено.");
    }

    public void ExitGame()
    {
        if (!IsRunning)
        {
            return;
        }

        CompletedSessions++;
        save.SaveGame(CompletedSessions);
        audio.StopMusic();
        ui.ShowExitScreen();
        IsRunning = false;
        analytics.TrackEvent("Сеанс завершено");
        Debug.Log("GameFacade: сеанс завершено.");
    }
}

[RequireComponent(typeof(AudioSource))]
public class GameController : MonoBehaviour
{
    private GameFacade game;

    void Awake()
    {
        game = new GameFacade(GetComponent<AudioSource>());
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 280, 25), game.Status);
        GUI.Label(new Rect(20, 45, 280, 25), "Завершені сеанси: " + game.CompletedSessions);

        if (GUI.Button(new Rect(20, 75, 200, 30), "Запустити гру"))
        {
            game.StartGame();
        }

        if (GUI.Button(new Rect(20, 115, 200, 30), "Завершити сеанс"))
        {
            game.ExitGame();
        }
    }
}