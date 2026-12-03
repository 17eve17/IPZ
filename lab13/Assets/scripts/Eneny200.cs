using UnityEngine;

public class EnemyMovementDemo : MonoBehaviour
{
    private EnemyMover cube;
    private EnemyMover sphere;
    private EnemyMover capsule;

    void Start()
    {
        cube = CreateEnemy(PrimitiveType.Cube, 0f, new SlowMovement());
        sphere = CreateEnemy(PrimitiveType.Sphere, 1.2f, new FastMovement());
        capsule = CreateEnemy(PrimitiveType.Capsule, 2.4f, new DashMovement());
    }

    void Update()
    {
        cube.Move(Time.deltaTime);
        sphere.Move(Time.deltaTime);
        capsule.Move(Time.deltaTime);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(250, 20, 260, 25), "Рух куба: " + cube.StrategyName);

        if (GUI.Button(new Rect(250, 50, 180, 30), "Повільно"))
        {
            cube.SetStrategy(new SlowMovement());
        }

        if (GUI.Button(new Rect(250, 85, 180, 30), "Швидко"))
        {
            cube.SetStrategy(new FastMovement());
        }

        if (GUI.Button(new Rect(250, 120, 180, 30), "Ривками"))
        {
            cube.SetStrategy(new DashMovement());
        }
    }

    EnemyMover CreateEnemy(PrimitiveType shape, float height, IMovementStrategy strategy)
    {
        GameObject enemy = GameObject.CreatePrimitive(shape);
        enemy.transform.position = new Vector3(-3f, height, 0f);
        enemy.transform.localScale = Vector3.one * 0.65f;

        return new EnemyMover(enemy.transform, strategy);
    }
}

public class EnemyMover
{
    private readonly Transform target;
    private IMovementStrategy strategy;
    private float elapsed;

    public string StrategyName => strategy.Name;

    public EnemyMover(Transform target, IMovementStrategy strategy)
    {
        this.target = target;
        SetStrategy(strategy);
    }

    public void SetStrategy(IMovementStrategy movementStrategy)
    {
        strategy = movementStrategy;
        elapsed = 0f;
    }

    public void Move(float deltaTime)
    {
        elapsed += deltaTime;

        Vector3 position = target.position;
        float step = strategy.GetSpeed(elapsed) * deltaTime;
        position.x = Mathf.Repeat(position.x + step + 3f, 6f) - 3f;
        target.position = position;
    }
}

public interface IMovementStrategy
{
    string Name { get; }
    float GetSpeed(float elapsed);
}

public class SlowMovement : IMovementStrategy
{
    public string Name => "повільно";

    public float GetSpeed(float elapsed)
    {
        return 1f;
    }
}

public class FastMovement : IMovementStrategy
{
    public string Name => "швидко";

    public float GetSpeed(float elapsed)
    {
        return 3f;
    }
}

public class DashMovement : IMovementStrategy
{
    public string Name => "ривками";

    public float GetSpeed(float elapsed)
    {
        return Mathf.Repeat(elapsed, 1f) < 0.25f ? 7f : 0f;
    }
}