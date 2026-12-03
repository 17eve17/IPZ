using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    private float musicVolume;
    private bool highQuality;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Save()
    {
        PlayerPrefs.SetFloat("Lab10_MusicVolume", musicVolume);
        PlayerPrefs.SetInt("Lab10_HighQuality", highQuality ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"Збережено. Гучність: {musicVolume:P0}, висока якість: {highQuality}");
    }

    public void Load()
    {
        musicVolume = PlayerPrefs.GetFloat("Lab10_MusicVolume", 0.4f);
        highQuality = PlayerPrefs.GetInt("Lab10_HighQuality", 1) == 1;
        Debug.Log($"Завантажено. Гучність: {musicVolume:P0}, висока якість: {highQuality}");
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 140, 240, 25), $"Гучність: {musicVolume:P0}");
        musicVolume = GUI.HorizontalSlider(new Rect(20, 170, 240, 20), musicVolume, 0f, 1f);
        highQuality = GUI.Toggle(new Rect(20, 195, 240, 25), highQuality, "Висока якість графіки");

        if (GUI.Button(new Rect(20, 230, 115, 30), "Зберегти"))
        {
            Save();
        }

        if (GUI.Button(new Rect(145, 230, 115, 30), "Завантажити"))
        {
            Load();
        }
    }
}