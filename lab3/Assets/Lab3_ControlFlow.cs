using UnityEngine;

public class Lab3_ControlFlow : MonoBehaviour
{
    void Start()
    {
        // Перевіряємо обидві гілки if...else та граничне значення.
        int score = 15;
        CheckScore(score);
        CheckScore(10);
        CheckScore(8);

        // Вибираємо повідомлення за номером рівня.
        int level = 2;
        switch (level)
        {
            case 1:
                Debug.Log("Easy");
                break;
            case 2:
                Debug.Log("Medium");
                break;
            case 3:
                Debug.Log("Hard");
                break;
            default:
                Debug.Log("Invalid level");
                break;
        }

        // Виводимо числа від 1 до 5 і у зворотному порядку.
        string forward = "Цикл for:";
        for (int i = 1; i <= 5; i++)
        {
            forward += " " + i;
        }
        Debug.Log(forward);

        string backward = "Цикл while:";
        int number = 5;
        while (number >= 1)
        {
            backward += " " + number;
            number--;
        }
        Debug.Log(backward);

        // Імітуємо введення чисел у Unity. Нуль завершує цикл.
        int[] inputs = { 7, 3, 0 };
        int index = 0;
        int enteredNumber;
        do
        {
            enteredNumber = inputs[index];
            Debug.Log("Введене число: " + enteredNumber);
            index++;
        }
        while (enteredNumber != 0);

        // Додаємо лише парні числа від 1 до 50.
        int sumEven = 0;
        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                sumEven += i;
            }
        }
        Debug.Log("Сума парних чисел від 1 до 50: " + sumEven);
    }

    void CheckScore(int score)
    {
        if (score > 10)
        {
            Debug.Log(score + " більше 10");
        }
        else
        {
            Debug.Log(score + " менше або дорівнює 10");
        }
    }
}