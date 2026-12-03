using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioClip music;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Дублікат AudioManager видалено");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.volume = 0.4f;
        source.Play();

        Debug.Log("AudioManager: фонову музику запущено");
    }
}