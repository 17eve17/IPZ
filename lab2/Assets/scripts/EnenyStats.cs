using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attackPower = 30;
    public int health = 80;
    public float moveSpeed = 2.5f;
    public int playerArmor = 5;

    void Start()
    {
        int damage = Mathf.Max(0, attackPower - playerArmor);
        Debug.Log("Enemy " + enemyName + " deals " + damage + " damage");
    }
}