using System.Collections.Generic;
using UnityEngine;

public class Lab8_Interfaces : MonoBehaviour
{
    void Start()
    {
        List<IDamageable> targets = new List<IDamageable>
        {
            new Player(),
            new Enemy(),
            new Boss()
        };

        foreach (IDamageable target in targets)
        {
            target.TakeDamage(20);
        }

        Weapon[] weapons = { new Sword(), new Bow() };

        foreach (Weapon weapon in weapons)
        {
            weapon.ShowInfo();
            weapon.Attack();
        }

        Character character = new Character();
        character.Move();
        character.Attack();
    }
}

public interface IDamageable
{
    void TakeDamage(int amount);
}

public class Player : IDamageable
{
    private int health = 100;

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"Гравець втратив {amount} HP. Залишилося {health} HP.");
    }
}

public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log($"Ворог отримав {amount} одиниць шкоди.");
    }
}

public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log($"Бос отримав {amount} одиниць шкоди й розлютився!");
    }
}

public abstract class Weapon
{
    protected readonly string name;

    protected Weapon(string name)
    {
        this.name = name;
    }

    public void ShowInfo()
    {
        Debug.Log("Зброя: " + name);
    }

    public abstract void Attack();
}

public class Sword : Weapon
{
    public Sword() : base("Меч")
    {
    }

    public override void Attack()
    {
        Debug.Log("Swing sword!");
    }
}

public class Bow : Weapon
{
    public Bow() : base("Лук")
    {
    }

    public override void Attack()
    {
        Debug.Log("Shoot arrow!");
    }
}

public interface IMovable
{
    void Move();
}

public interface IAttackable
{
    void Attack();
}

public class Character : IMovable, IAttackable
{
    public void Move()
    {
        Debug.Log("Персонаж рухається вперед.");
    }

    public void Attack()
    {
        Debug.Log("Персонаж атакує.");
    }
}