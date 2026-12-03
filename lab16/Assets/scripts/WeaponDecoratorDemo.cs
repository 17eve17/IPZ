using UnityEngine;

public class WeaponDecoratorDemo : MonoBehaviour
{
    void Start()
    {
        IWeapon weapon = new BasicWeapon();

        Debug.Log("Базова зброя:");
        weapon.Attack();

        Debug.Log("Зброя з вогнем:");
        IWeapon fireWeapon = new FireDecorator(weapon);
        fireWeapon.Attack();

        Debug.Log("Зброя з вогнем і льодом:");
        IWeapon combinedWeapon = new IceDecorator(fireWeapon);
        combinedWeapon.Attack();
    }
}

public interface IWeapon
{
    void Attack();
}

public class BasicWeapon : IWeapon
{
    public void Attack()
    {
        Debug.Log("Базова атака мечем.");
    }
}

public abstract class WeaponDecorator : IWeapon
{
    private readonly IWeapon weapon;

    protected WeaponDecorator(IWeapon weapon)
    {
        this.weapon = weapon;
    }

    public virtual void Attack()
    {
        weapon.Attack();
    }
}

public class FireDecorator : WeaponDecorator
{
    public FireDecorator(IWeapon weapon) : base(weapon)
    {
    }

    public override void Attack()
    {
        base.Attack();
        Debug.Log("Додано вогняну шкоду.");
    }
}

public class IceDecorator : WeaponDecorator
{
    public IceDecorator(IWeapon weapon) : base(weapon)
    {
    }

    public override void Attack()
    {
        base.Attack();
        Debug.Log("Лід сповільнює ворога.");
    }
}