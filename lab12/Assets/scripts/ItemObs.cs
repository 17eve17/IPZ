using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ItemObservers : MonoBehaviour
{
    [SerializeField] private ItemCollector collector;

    private AudioSource source;
    private AudioClip pickupSound;
    private string lastItem = "немає";
    private int totalItems;

    void Awake()
    {
        source = GetComponent<AudioSource>();

        const int sampleRate = 24000;
        float[] samples = new float[2400];

        for (int i = 0; i < samples.Length; i++)
        {
            float time = (float)i / sampleRate;
            float fade = 1f - (float)i / samples.Length;
            samples[i] = 0.3f * Mathf.Sin(2f * Mathf.PI * 880f * time) * fade;
        }

        pickupSound = AudioClip.Create("PickupSound", samples.Length, 1, sampleRate, false);
        pickupSound.SetData(samples, 0);
    }

    void OnEnable()
    {
        collector.OnItemCollected += UpdateItemUI;
        collector.OnItemCollected += PlayPickupSound;
        collector.OnItemCollected += UpdateStatistics;
        collector.OnItemCollected += LogPickup;
    }

    void OnDisable()
    {
        collector.OnItemCollected -= UpdateItemUI;
        collector.OnItemCollected -= PlayPickupSound;
        collector.OnItemCollected -= UpdateStatistics;
        collector.OnItemCollected -= LogPickup;
    }

    void OnDestroy()
    {
        Destroy(pickupSound);
    }

    void UpdateItemUI(string item)
    {
        lastItem = item;
    }

    void PlayPickupSound(string item)
    {
        source.PlayOneShot(pickupSound);
    }

    void UpdateStatistics(string item)
    {
        totalItems++;
    }

    void LogPickup(string item)
    {
        Debug.Log($"OnItemCollected: підібрано {item}. Усього предметів: {totalItems}");
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 130, 270, 25), "Останній предмет: " + lastItem);
        GUI.Label(new Rect(20, 155, 270, 25), "Усього предметів: " + totalItems);
    }
}