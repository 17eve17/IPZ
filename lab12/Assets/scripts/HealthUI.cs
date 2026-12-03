using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Player player;

    private int displayedHealth;

    void OnEnable()
    {
        displayedHealth = player.Health;
        player.OnHealthChanged += UpdateHealth;
    }

    void OnDisable()
    {
        player.OnHealthChanged -= UpdateHealth;
    }

    void UpdateHealth(int value)
    {
        displayedHealth = value;
        Debug.Log("Здоров'я гравця: " + value);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 250, 30), "Здоров'я: " + displayedHealth);
        GUI.Label(new Rect(20, 50, 250, 30), "Пробіл - отримати 10 шкоди");
    }
}