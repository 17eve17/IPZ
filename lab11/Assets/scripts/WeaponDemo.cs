using System;
using UnityEngine;

public class WeaponDemo : MonoBehaviour
{
    void OnGUI()
    {
        GUI.Label(new Rect(220, 20, 230, 25), "Дистанція до цілі: 2 м");

        if (GUI.Button(new Rect(220, 50, 170, 30), "Меч"))
        {
            WeaponFactory.CreateWeapon("Sword").Attack(2f);
        }

        if (GUI.Button(new Rect(220, 88, 170, 30), "Лук"))
        {
            WeaponFactory.CreateWeapon("Bow").Attack(2f);
        }

        if (GUI.Button(new Rect(220, 126, 170, 30), "Магічна куля"))
        {
            WeaponFactory.CreateWeapon("MagicOrb").Attack(2f);
        }
    }
}

public static class WeaponFactory
{
    public static Weapon CreateWeapon(string type)
    {
        switch (type)
        {
            case "Sword": return new Sword();
            case "Bow": return new Bow();
            case "MagicOrb": return new MagicOrb();
            default: throw new ArgumentException("Невідомий тип зброї: " + type);
        }
    }
}

public abstract class Weapon
{
    protected abstract float Range { get; }
    protected abstract string HitEffect { get; }

    public void Attack(float distance)
    {
        if (distance > Range)
        {
            Debug.Log($"Ціль поза дальністю атаки. Максимум: {Range} м.");
            return;
        }

        Debug.Log($"{HitEffect} Дальність: {Range} м.");
    }
}

public class Sword : Weapon
{
    protected override float Range => 2f;
    protected override string HitEffect => "Меч: удар зблизька.";
}

public class Bow : Weapon
{
    protected override float Range => 15f;
    protected override string HitEffect => "Лук: стріла влучила в одну ціль.";
}

public class MagicOrb : Weapon
{
    protected override float Range => 8f;
    protected override string HitEffect => "Магічна куля: спрацював ефект ураження по площі.";
}