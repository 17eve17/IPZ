using UnityEngine;

[RequireComponent(typeof(Player))]
public class AttackDemo : MonoBehaviour
{
    private readonly IAttackStrategy[] strategies =
    {
        new MeleeAttack(),
        new RangedAttack(),
        new MagicAttack(),
        new IceAttack()
    };

    private Player player;
    private string selectedAttack;

    void Awake()
    {
        player = GetComponent<Player>();
        SelectStrategy(strategies[0]);
    }

    void SelectStrategy(IAttackStrategy strategy)
    {
        selectedAttack = strategy.Name;
        player.SetStrategy(strategy);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 300, 25), "Обрана атака: " + selectedAttack);

        for (int i = 0; i < strategies.Length; i++)
        {
            IAttackStrategy strategy = strategies[i];

            if (GUI.Button(new Rect(20, 50 + i * 35, 210, 30), strategy.Name))
            {
                SelectStrategy(strategy);
            }
        }

        if (GUI.Button(new Rect(20, 60 + strategies.Length * 35, 210, 30), "Атакувати"))
        {
            player.Attack();
        }
    }
}

public class MeleeAttack : IAttackStrategy
{
    public string Name => "Ближня атака";

    public void Attack()
    {
        Debug.Log("Гравець атакує мечем.");
    }
}

public class RangedAttack : IAttackStrategy
{
    public string Name => "Дальня атака";

    public void Attack()
    {
        Debug.Log("Гравець випускає стрілу.");
    }
}

public class MagicAttack : IAttackStrategy
{
    public string Name => "Магічна атака";

    public void Attack()
    {
        Debug.Log("Гравець запускає вогняну кулю.");
    }
}

public class IceAttack : IAttackStrategy
{
    public string Name => "Крижана атака";

    public void Attack()
    {
        Debug.Log("Гравець запускає крижаний снаряд.");
    }
}