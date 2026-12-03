using System;
using UnityEngine;

public class Lab8_Independent : MonoBehaviour
{
    void Start()
    {
        IInteractable[] objects = { new Door(), new Chest(), new NPC() };

        foreach (IInteractable item in objects)
        {
            item.Interact();
        }

        Shape[] shapes = { new Circle(3), new Rectangle(4, 5) };

        foreach (Shape shape in shapes)
        {
            Debug.Log($"{shape.Name}. Площа: {shape.GetArea():F2}");
        }
    }
}

public interface IInteractable
{
    void Interact();
}

public class Door : IInteractable
{
    public void Interact()
    {
        Debug.Log("Двері відчинено.");
    }
}

public class Chest : IInteractable
{
    public void Interact()
    {
        Debug.Log("Скриню відкрито. Усередині знайдено монети.");
    }
}

public class NPC : IInteractable
{
    public void Interact()
    {
        Talk();
    }

    public void Talk()
    {
        Debug.Log("NPC: Привіт! Можу показати тобі дорогу.");
    }
}

public abstract class Shape
{
    public string Name { get; }

    protected Shape(string name)
    {
        Name = name;
    }

    public abstract double GetArea();
}

public class Circle : Shape
{
    private readonly double radius;

    public Circle(double radius) : base("Коло")
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

public class Rectangle : Shape
{
    private readonly double width;
    private readonly double height;

    public Rectangle(double width, double height) : base("Прямокутник")
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}