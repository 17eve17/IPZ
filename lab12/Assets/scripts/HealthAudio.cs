using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HealthAudio : MonoBehaviour
{
    [SerializeField] private Player player;

    private AudioSource source;
    private AudioClip damageSound;

    void Awake()
    {
        source = GetComponent<AudioSource>();

        const int sampleRate = 24000;
        float[] samples = new float[2880];

        for (int i = 0; i < samples.Length; i++)
        {
            float time = (float)i / sampleRate;
            float fade = 1f - (float)i / samples.Length;
            samples[i] = 0.3f * Mathf.Sin(2f * Mathf.PI * 320f * time) * fade;
        }

        damageSound = AudioClip.Create("DamageSound", samples.Length, 1, sampleRate, false);
        damageSound.SetData(samples, 0);
    }

    void OnEnable()
    {
        player.OnHealthChanged += PlayDamageSound;
    }

    void OnDisable()
    {
        player.OnHealthChanged -= PlayDamageSound;
    }

    void OnDestroy()
    {
        Destroy(damageSound);
    }

    void PlayDamageSound(int health)
    {
        source.PlayOneShot(damageSound);
        Debug.Log("HealthAudio: відтворено звук отримання шкоди");
    }
}