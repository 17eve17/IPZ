using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public interface IAudioPlayer
{
    bool Play();
}

public class UnityAudioAdapter : IAudioPlayer
{
    private readonly AudioSource source;
    private readonly AudioClip clip;

    public UnityAudioAdapter(AudioSource source, AudioClip clip)
    {
        this.source = source;
        this.clip = clip;
    }

    public bool Play()
    {
        if (clip == null)
        {
            return false;
        }

        source.PlayOneShot(clip);
        return true;
    }
}

public class WindowsAudioAdapter : IAudioPlayer
{
    private readonly string filePath;

    public WindowsAudioAdapter(string filePath)
    {
        this.filePath = filePath;
    }

#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    [DllImport("winmm.dll", EntryPoint = "PlaySoundW", CharSet = CharSet.Unicode,
        ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PlaySound(string file, IntPtr module, uint flags);
#endif

    public bool Play()
    {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        const uint fileName = 0x00020000;
        const uint playAsync = 0x00000001;
        const uint noDefaultSound = 0x00000002;

        return File.Exists(filePath) &&
               PlaySound(filePath, IntPtr.Zero, fileName | playAsync | noDefaultSound);
#else
        return false;
#endif
    }
}

[RequireComponent(typeof(AudioSource))]
public class AudioAdapterDemo : MonoBehaviour
{
    [SerializeField] private AudioClip clip;

    private IAudioPlayer unityAudio;
    private IAudioPlayer windowsAudio;

    void Awake()
    {
        unityAudio = new UnityAudioAdapter(GetComponent<AudioSource>(), clip);

        string path = Path.Combine(Application.streamingAssetsPath, "Lab10_Background.wav");
        windowsAudio = new WindowsAudioAdapter(path);
    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(250, 75, 180, 30), "Звук через Unity"))
        {
            Play(unityAudio, "Unity AudioSource");
        }

        if (GUI.Button(new Rect(250, 115, 180, 30), "Звук через Windows"))
        {
            Play(windowsAudio, "Windows PlaySound");
        }
    }

    void Play(IAudioPlayer player, string api)
    {
        if (player.Play())
        {
            Debug.Log(api + ": WAV запущено.");
        }
        else
        {
            Debug.LogWarning(api + ": перевір аудіофайл і налаштування.");
        }
    }
}