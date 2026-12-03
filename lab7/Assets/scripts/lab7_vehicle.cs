using UnityEngine;

public class Lab7_Vehicles : MonoBehaviour
{
    void Start()
    {
        Vehicle[] vehicles =
        {
            new Car("Toyota", 130),
            new Bicycle("Giant", 21)
        };

        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.Move();
        }
    }
}

public class Vehicle
{
    public string Brand { get; }

    public Vehicle(string brand)
    {
        Brand = brand;
    }

    public virtual void Move()
    {
        Debug.Log(Brand + " починає рух");
    }
}

public class Car : Vehicle
{
    public int EnginePower { get; }

    public Car(string brand, int enginePower) : base(brand)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log($"Автомобіль їде на двигуні потужністю {EnginePower} к. с.");
    }
}

public class Bicycle : Vehicle
{
    public int NumberOfGears { get; }

    public Bicycle(string brand, int numberOfGears) : base(brand)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log($"Велосипед рухається від педалей. Кількість передач: {NumberOfGears}");
    }
}