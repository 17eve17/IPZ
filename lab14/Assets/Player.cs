using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public interface IState
{
    string Name { get; }
    void Enter();
    void Update();
    void Exit();
}

public class Player : MonoBehaviour
{
    private IState currentState;

    public int Direction { get; private set; }
    public bool JumpPressed { get; private set; }
    public float GroundHeight { get; private set; }

    void Start()
    {
        GroundHeight = transform.position.y;
        SetState(new IdleState(this));
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        bool left = keyboard != null && keyboard.leftArrowKey.isPressed;
        bool right = keyboard != null && keyboard.rightArrowKey.isPressed;
        JumpPressed = keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
        bool left = Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.RightArrow);
        JumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif
        Direction = (right ? 1 : 0) - (left ? 1 : 0);
        currentState.Update();
    }

    public void SetState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void Move()
    {
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + Direction * 3f * Time.deltaTime, -4f, 4f);
        transform.position = position;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 250, 25), "Стан: " + currentState?.Name);
        GUI.Label(new Rect(20, 45, 300, 25), "Стрілки - біг, пробіл - стрибок");
    }
}

public abstract class PlayerState : IState
{
    protected readonly Player player;

    protected PlayerState(Player player)
    {
        this.player = player;
    }

    public abstract string Name { get; }
    public abstract void Update();

    public virtual void Enter()
    {
        Debug.Log("Enter " + Name);
    }

    public virtual void Exit()
    {
        Debug.Log("Exit " + Name);
    }
}

public class IdleState : PlayerState
{
    public IdleState(Player player) : base(player) { }

    public override string Name => "Idle";

    public override void Update()
    {
        if (player.JumpPressed)
        {
            player.SetState(new JumpState(player));
        }
        else if (player.Direction != 0)
        {
            player.SetState(new RunState(player));
        }
    }
}

public class RunState : PlayerState
{
    public RunState(Player player) : base(player) { }

    public override string Name => "Run";

    public override void Update()
    {
        if (player.JumpPressed)
        {
            player.SetState(new JumpState(player));
        }
        else if (player.Direction == 0)
        {
            player.SetState(new IdleState(player));
        }
        else
        {
            player.Move();
        }
    }
}

public class JumpState : PlayerState
{
    private float elapsed;
    private const float Duration = 0.6f;

    public JumpState(Player player) : base(player) { }

    public override string Name => "Jump";

    public override void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / Duration);

        Vector3 position = player.transform.position;
        position.y = player.GroundHeight + Mathf.Sin(progress * Mathf.PI) * 1.5f;
        player.transform.position = position;
        player.Move();

        if (progress >= 1f)
        {
            player.SetState(player.Direction == 0
                ? (IState)new IdleState(player)
                : new RunState(player));
        }
    }

    public override void Exit()
    {
        Vector3 position = player.transform.position;
        position.y = player.GroundHeight;
        player.transform.position = position;
        base.Exit();
    }
}