using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameManager game;
    private Transform player;
    private Vector3 patrolCenter;
    private IEnemyState state;

    public float Distance => Vector3.Distance(transform.position, player.position);

    public void Initialize(GameManager manager, Transform target)
    {
        game = manager;
        player = target;
        patrolCenter = transform.position;
        SetState(new PatrolState());
    }

    void Update()
    {
        if (game != null && game.IsRunning)
        {
            state.Tick(this);
        }
    }

    public void SetState(IEnemyState nextState)
    {
        state = nextState;
        Debug.Log($"{name}: стан {state.Name}");
    }

    public void Patrol()
    {
        transform.position = patrolCenter + Vector3.right * (Mathf.Sin(Time.time * 2f) * 0.5f);
    }

    public void ApproachPlayer()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, player.position, 2f * Time.deltaTime);
    }

    public void HitPlayer()
    {
        game.TakeDamage(10);
        Debug.Log($"{name}: гравець отримав 10 шкоди.");
    }
}

public interface IEnemyState
{
    string Name { get; }
    void Tick(Enemy enemy);
}

public class PatrolState : IEnemyState
{
    public string Name => "Patrol";

    public void Tick(Enemy enemy)
    {
        if (enemy.Distance <= 1.6f)
        {
            enemy.SetState(new AttackState());
        }
        else
        {
            enemy.Patrol();
        }
    }
}

public class AttackState : IEnemyState
{
    private float cooldown;

    public string Name => "Attack";

    public void Tick(Enemy enemy)
    {
        cooldown -= Time.deltaTime;

        if (enemy.Distance > 2.2f)
        {
            enemy.SetState(new PatrolState());
        }
        else if (enemy.Distance > 1f)
        {
            enemy.ApproachPlayer();
        }
        else if (cooldown <= 0f)
        {
            enemy.HitPlayer();
            cooldown = 1f;
        }
    }
}