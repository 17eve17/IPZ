using System.Collections.Generic;
using UnityEngine;

public class Lab4_Arrays : MonoBehaviour
{
    public List<int> grades = new List<int> { 90, 96, 85, 92, 95 };

    void Start()
    {
        // Виводимо елементи масиву та обчислюємо його показники.
        int[] numbers = { 6, 14, 9, 22, 4 };
        int sum = 0;
        int max = numbers[0];
        string output = "Числа масиву:";

        for (int i = 0; i < numbers.Length; i++)
        {
            int number = numbers[i];
            output += " " + number;
            sum += number;

            if (number > max)
            {
                max = number;
            }
        }

        Debug.Log(output);
        Debug.Log("Сума: " + sum);
        Debug.Log("Середнє: " + (double)sum / numbers.Length);
        Debug.Log("Найбільше число: " + max);

        // Виводимо привітання для кожного імені.
        string[] names = { "Анна", "Богдан", "Ірина" };
        foreach (string name in names)
        {
            Debug.Log("Hello, " + name);
        }

        // Додаємо, видаляємо, шукаємо й фільтруємо ціни.
        List<int> prices = new List<int>();
        prices.Add(8);
        prices.Add(20);
        prices.Add(15);
        prices.Add(5);

        Debug.Log("Кількість цін: " + prices.Count);
        prices.Remove(5);
        Debug.Log("Ціни після видалення: " + string.Join(", ", prices));
        Debug.Log("Чи є число 20 у списку: " + prices.Contains(20));

        List<int> results = new List<int>();
        foreach (int price in prices)
        {
            if (price > 10)
            {
                results.Add(price);
            }
        }
        Debug.Log("Ціни більші за 10: " + string.Join(", ", results));

        // Зчитуємо п'ять оцінок, заданих в Inspector.
        if (grades.Count != 5)
        {
            Debug.Log("Вкажи рівно п'ять оцінок в Inspector");
            return;
        }

        int gradeSum = 0;
        foreach (int grade in grades)
        {
            gradeSum += grade;
        }

        double average = (double)gradeSum / grades.Count;
        string result = "Відмінно";
        if (average < 60)
        {
            result = "Незадовільно";
        }
        else if (average < 90)
        {
            result = "Задовільно";
        }

        Debug.Log($"Середня оцінка: {average:F1}. Успішність: {result}");
    }
}