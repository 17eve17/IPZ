using UnityEngine;

public class Lab7_Inheritance : MonoBehaviour
{
    void Start()
    {
        Warrior warrior = new Warrior("Борис", 120, 35);
        Mage mage = new Mage("Лада", 80, 60);
        Healer healer = new Healer("Марта", 90, 25);

        warrior.ShowInfo();
        mage.ShowInfo();
        healer.ShowInfo();

        // Для кожного персонажа буде викликана його версія Action().
        Character[] characters = { warrior, mage, healer };
        foreach (Character character in characters)
        {
            character.Action();
        }
    }
}

public class Character
{
    protected string name;
    protected int health;

    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    public virtual void ShowInfo()
    {
        Debug.Log($"Ім'я: {name}, здоров'я: {health}");
    }

    public virtual void Action()
    {
        Debug.Log($"{name} готується до дії");
    }
}

public class Warrior : Character
{
    private readonly int strength;

    public Warrior(string name, int health, int strength) : base(name, health)
    {
        this.strength = strength;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("Сила воїна: " + strength);
    }

    public override void Action()
    {
        Attack();
    }

    public void Attack()
    {
        Debug.Log($"{name} атакує мечем");
    }
}

public class Mage : Character
{
    private readonly int mana;

    public Mage(string name, int health, int mana) : base(name, health)
    {
        this.mana = mana;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Debug.Log("Мана мага: " + mana);
    }

    public override void Action()
    {
        CastSpell();
    }

    public void CastSpell()
    {
        Debug.Log($"{name} використовує заклинання");
    }
}

public class Healer : Character
{
    private readonly int healingPower;

    public Healer(string name, int health, int healingPower) : base(name, health)
    {
        this.healingPower = healingPower;
    }

    public override void Action()
    {
        Heal();
    }

    public void Heal()
    {
        Debug.Log($"{name} лікує союзника на {healingPower} одиниць");
    }
}