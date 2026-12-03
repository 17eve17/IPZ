using UnityEngine;

public class Lab5_Methods : MonoBehaviour
{
    void Start()
    {
        Hello();
        GreetUser("Олена");
        GreetUser("Максим");

        int product = Multiply(6, 7);
        Debug.Log("Добуток 6 і 7: " + product);

        Square(8, out int square);
        Debug.Log("Квадрат числа 8: " + square);

        int value = 10;
        Increase(ref value);
        Debug.Log("Значення після зміни через ref: " + value);

        int[] numbers = { 3, 4, 7, 8, 12 };
        Debug.Log("Сума парних чисел: " + SumEven(numbers));

        int a = 4;
        int b = 9;
        int c = 12;
        Debug.Log("Мінімум: " + Minimum(a, b, c));
        Debug.Log("Максимум: " + Maximum(a, b, c));
        Debug.Log($"Середнє арифметичне: {Average(a, b, c):F2}");
    }

    // Виводить привітання без параметрів.
    void Hello()
    {
        Debug.Log("Hello, World!");
    }

    // Приймає ім'я та виводить привітання.
    void GreetUser(string name)
    {
        Debug.Log("Hello, " + name + "!");
    }

    // Повертає добуток двох чисел.
    int Multiply(int a, int b)
    {
        return a * b;
    }

    // Записує квадрат числа у вихідний параметр.
    void Square(int value, out int result)
    {
        result = value * value;
    }

    // Змінює значення переданої змінної.
    void Increase(ref int value)
    {
        value += 5;
    }

    // Додає лише парні елементи масиву.
    int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }
        return sum;
    }

    // Повертає найменше з трьох чисел.
    int Minimum(int a, int b, int c)
    {
        return Mathf.Min(Mathf.Min(a, b), c);
    }

    // Повертає найбільше з трьох чисел.
    int Maximum(int a, int b, int c)
    {
        return Mathf.Max(Mathf.Max(a, b), c);
    }

    // Обчислює середнє з дробовою частиною.
    double Average(int a, int b, int c)
    {
        return ((double)a + b + c) / 3;
    }
}