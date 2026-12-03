using UnityEngine;

public class DataTypes : MonoBehaviour
{
    public int health = 100;
    public float speed = 4.5f;
    public string playerName = "Hero";
    public bool hasShield = true;
    public int firstNumber = 12;
    public int secondNumber = 5;

    void Start()
    {
        Debug.Log("Ім’я гравця: " + playerName);
        Debug.Log("Здоров’я: " + health);
        Debug.Log("Швидкість: " + speed);
        Debug.Log("Є щит: " + hasShield);

        Debug.Log("Сума: " + (firstNumber + secondNumber));
        Debug.Log("Різниця: " + (firstNumber - secondNumber));
        Debug.Log("Добуток: " + (firstNumber * secondNumber));

        bool isAlive = health > 0;
        Debug.Log("Здоров’я більше 0: " + isAlive);
        Debug.Log("Гравець живий і має щит: " + (isAlive && hasShield));
    }
}