using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyPrototype
{
    public string Name { get; }
    public int Health { get; set; }

    protected EnemyPrototype(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public EnemyPrototype Clone()
    {
        return (EnemyPrototype)MemberwiseClone();
    }
}

public class Goblin : EnemyPrototype
{
    public Goblin() : base("Goblin", 100) { }
}

public class Troll : EnemyPrototype
{
    public Troll() : base("Troll", 150) { }
}

public class Orc : EnemyPrototype
{
    public Orc() : base("Orc", 120) { }
}

public class PrototypeDemo : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;

    void Start()
    {
        List<EnemyPrototype> prototypes = new List<EnemyPrototype>
        {
            new Goblin(),
            new Troll(),
            new Orc()
        };

        List<EnemyPrototype> army = new List<EnemyPrototype>();

        foreach (EnemyPrototype original in prototypes)
        {
            army.Add(original.Clone());
        }

        army[0].Health = 75;
        Debug.Log($"Goblin: оригінал - {prototypes[0].Health} HP, копія - {army[0].Health} HP.");

        for (int i = 0; i < army.Count; i++)
        {
            EnemyPrototype soldier = army[i];
            float scale = 0.8f + i * 0.35f;
            Vector3 position = new Vector3(-2.5f + i * 2.5f, scale, 0f);

            GameObject clone = Instantiate(enemyPrefab, position, Quaternion.identity);
            clone.name = soldier.Name + " Clone";
            clone.transform.localScale = enemyPrefab.transform.localScale * scale;

            Debug.Log($"Створено {clone.name}. HP: {soldier.Health}. Масштаб: {scale:F2}.");
        }
    }
}