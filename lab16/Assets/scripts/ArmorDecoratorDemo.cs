using UnityEngine;

public class ArmorDecoratorDemo : MonoBehaviour
{
    private int health = 100;
    private bool shieldEnabled = true;
    private IArmor armor;

    void Start()
    {
        UpdateArmor();
    }

    void UpdateArmor()
    {
        IArmor baseArmor = new BasicArmor();

        if (shieldEnabled)
        {
            baseArmor = new MagicShieldDecorator(baseArmor);
        }

        armor = new RegenerationDecorator(baseArmor);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 240, 25), "Здоров'я: " + health);
        GUI.Label(new Rect(20, 45, 240, 25),
            "Магічний щит: " + (shieldEnabled ? "увімкнено" : "вимкнено"));

        string shieldButton = shieldEnabled ? "Вимкнути щит" : "Увімкнути щит";
        if (GUI.Button(new Rect(20, 75, 200, 30), shieldButton))
        {
            shieldEnabled = !shieldEnabled;
            UpdateArmor();
        }

        if (GUI.Button(new Rect(20, 115, 200, 30), "Отримати 20 шкоди") && health > 0)
        {
            int previousHealth = health;
            health = armor.TakeHit(health, 20);
            Debug.Log($"Щит: {shieldEnabled}. HP: {previousHealth} → {health}");
        }

        if (GUI.Button(new Rect(20, 155, 200, 30), "Відновити 100 HP"))
        {
            health = 100;
        }
    }
}

public interface IArmor
{
    int TakeHit(int health, int damage);
}

public class BasicArmor : IArmor
{
    public int TakeHit(int health, int damage)
    {
        int remainingDamage = Mathf.Max(0, damage - 4);
        return Mathf.Max(0, health - remainingDamage);
    }
}

public class MagicShieldDecorator : IArmor
{
    private readonly IArmor armor;

    public MagicShieldDecorator(IArmor armor)
    {
        this.armor = armor;
    }

    public int TakeHit(int health, int damage)
    {
        return armor.TakeHit(health, Mathf.Max(0, damage - 6));
    }
}

public class RegenerationDecorator : IArmor
{
    private readonly IArmor armor;

    public RegenerationDecorator(IArmor armor)
    {
        this.armor = armor;
    }

    public int TakeHit(int health, int damage)
    {
        int remainingHealth = armor.TakeHit(health, damage);
        return remainingHealth > 0 ? Mathf.Min(100, remainingHealth + 3) : 0;
    }
}