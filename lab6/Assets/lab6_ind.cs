using UnityEngine;

public class Lab6_Independent : MonoBehaviour
{
    void Start()
    {
        Car car = new Car("Toyota", 2018, 85000);
        Debug.Log($"{car.Brand}, {car.Year} рік. Початковий пробіг: {car.Mileage} км");

        car.Drive(120);
        Debug.Log($"Пробіг після поїздки: {car.Mileage} км");

        Book[] books =
        {
            new Book("Кобзар", "Тарас Шевченко", 1840),
            new Book("Лісова пісня", "Леся Українка", 1911)
        };

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }
    }
}

public class Car
{
    public string Brand { get; }
    public int Year { get; }
    public int Mileage { get; private set; }

    public Car(string brand, int year, int mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    public void Drive(int distance)
    {
        if (distance > 0)
        {
            Mileage += distance;
        }
    }
}

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Debug.Log($"Книга: {Title}, автор: {Author}, рік: {Year}");
    }
}