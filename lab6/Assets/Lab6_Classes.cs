using UnityEngine;

public class Lab6_Classes : MonoBehaviour
{
    void Start()
    {
        Student[] students =
        {
            new Student("Олена", 19, 87),
            new Student("Максим", 20, 81),
            new Student("Ірина", 19, 95)
        };

        Debug.Log("Оцінка Максима до зміни: " + students[1].Grade);
        students[1].Grade = 90;

        foreach (Student student in students)
        {
            student.ShowInfo();
        }

        Rectangle firstRectangle = new Rectangle(4, 6);
        Rectangle secondRectangle = new Rectangle(3, 5);

        Debug.Log("Площа прямокутника 4 × 6: " + firstRectangle.CalculateArea());
        Debug.Log("Площа прямокутника 3 × 5: " + secondRectangle.CalculateArea());
    }
}

public class Student
{
    private string name;
    private int age;
    private double grade;

    public string Name
    {
        get => name;
        set => name = value;
    }

    public int Age
    {
        get => age;
        set => age = value;
    }

    public double Grade
    {
        get => grade;
        set => grade = value;
    }

    public Student(string name, int age, double grade)
    {
        this.name = name;
        this.age = age;
        this.grade = grade;
    }

    public void ShowInfo()
    {
        Debug.Log($"Ім'я: {Name}, вік: {Age}, оцінка: {Grade}");
    }
}

public class Rectangle
{
    private readonly double width;
    private readonly double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public double CalculateArea()
    {
        return width * height;
    }
}