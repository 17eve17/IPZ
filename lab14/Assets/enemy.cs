using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform player;

    private IState currentState;
    private Vector3 originalScale;

    public Vector3 PatrolCenter { get; private set; }

    public float DistanceToPlayer =>
        Vector3.Distance(transform.position, PlayerPositionOnGround);

    private Vector3 PlayerPositionOnGround =>
        new Vector3(player.position.x, transform.position.y, player.position.z);

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Признач об'єкт Player у полі Player компонента Enemy.");
            enabled = false;
            return;
        }

        PatrolCenter = transform.position;
        originalScale = transform.localScale;
        SetState(new PatrolState(this));
    }

    void Update()
    {
        currentState.Update();
    }

    public void SetState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void ChasePlayer()
    {
        transform.position = Vector3.MoveTowards(
            transform.position, PlayerPositionOnGround, 1.8f * Time.deltaTime);
    }

    public void SetVisualScale(float multiplier)
    {
        transform.localScale = originalScale * multiplier;
    }

    void OnGUI()
    {
        if (currentState != null)
        {
            GUI.Label(new Rect(20, 80, 300, 25),
                $"Ворог: {currentState.Name} | Дистанція: {DistanceToPlayer:F1} м");
        }
    }
}

public abstract class EnemyState : IState
{
    protected readonly Enemy enemy;

    protected EnemyState(Enemy enemy)
    {
        this.enemy = enemy;
    }

    public abstract string Name { get; }
    public abstract void Update();

    public virtual void Enter()
    {
        Debug.Log("Enemy Enter " + Name);
    }

    public virtual void Exit()
    {
        Debug.Log("Enemy Exit " + Name);
    }
}

public class PatrolState : EnemyState
{
    public PatrolState(Enemy enemy) : base(enemy) { }

    public override string Name => "Patrol";

    public override void Update()
    {
        if (enemy.DistanceToPlayer <= 2.6f)
        {
            enemy.SetState(new ChaseState(enemy));
            return;
        }

        Vector3 target = enemy.PatrolCenter;
        target.x += Mathf.Sin(Time.time * 2f) * 0.35f;
        enemy.transform.position = Vector3.MoveTowards(
            enemy.transform.position, target, Time.deltaTime);
    }
}

public class ChaseState : EnemyState
{
    public ChaseState(Enemy enemy) : base(enemy) { }

    public override string Name => "Chase";

    public override void Update()
    {
        if (enemy.DistanceToPlayer <= 1.2f)
        {
            enemy.SetState(new AttackState(enemy));
        }
        else if (enemy.DistanceToPlayer > 3f)
        {
            enemy.SetState(new PatrolState(enemy));
        }
        else
        {
            enemy.ChasePlayer();
        }
    }
}

public class AttackState : EnemyState
{
    public AttackState(Enemy enemy) : base(enemy) { }

    public override string Name => "Attack";

    public override void Update()
    {
        if (enemy.DistanceToPlayer > 1.5f)
        {
            enemy.SetState(new ChaseState(enemy));
            return;
        }

        enemy.SetVisualScale(1f + 0.15f * Mathf.Sin(Time.time * 12f));
    }

    public override void Exit()
    {
        enemy.SetVisualScale(1f);
        base.Exit();
    }
}