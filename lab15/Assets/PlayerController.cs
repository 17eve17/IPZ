using System.Collections.Generic;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private readonly Transform target;
    private readonly Vector3 direction;

    public string Name { get; }

    public MoveCommand(Transform target, Vector3 direction, string name)
    {
        this.target = target;
        this.direction = direction;
        Name = name;
    }

    public void Execute()
    {
        target.position += direction;
    }

    public void Undo()
    {
        target.position -= direction;
    }
}

public class CommandInvoker
{
    private readonly Stack<ICommand> history = new Stack<ICommand>();
    private readonly Stack<ICommand> redoHistory = new Stack<ICommand>();

    public int HistoryCount => history.Count;
    public IEnumerable<ICommand> History => history;

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
        redoHistory.Clear();
        Debug.Log("Виконано: " + command.Name);
    }

    public void UndoLast()
    {
        if (history.Count == 0)
        {
            return;
        }

        ICommand command = history.Pop();
        command.Undo();
        redoHistory.Push(command);
        Debug.Log("Скасовано: " + command.Name);
    }

    public void RedoLast()
    {
        if (redoHistory.Count == 0)
        {
            return;
        }

        ICommand command = redoHistory.Pop();
        command.Execute();
        history.Push(command);
        Debug.Log("Повторено: " + command.Name);
    }

    public void ClearHistory()
    {
        history.Clear();
        redoHistory.Clear();
        Debug.Log("Історію дій очищено.");
    }
}

public class PlayerController : MonoBehaviour
{
    private readonly CommandInvoker invoker = new CommandInvoker();

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        bool forward = keyboard.wKey.wasPressedThisFrame;
        bool backward = keyboard.sKey.wasPressedThisFrame;
        bool undo = keyboard.zKey.wasPressedThisFrame;
        bool redo = keyboard.yKey.wasPressedThisFrame;
#else
        bool forward = Input.GetKeyDown(KeyCode.W);
        bool backward = Input.GetKeyDown(KeyCode.S);
        bool undo = Input.GetKeyDown(KeyCode.Z);
        bool redo = Input.GetKeyDown(KeyCode.Y);
#endif

        if (forward)
        {
            invoker.ExecuteCommand(new MoveCommand(transform, Vector3.forward, "Рух уперед"));
        }

        if (backward)
        {
            invoker.ExecuteCommand(new MoveCommand(transform, Vector3.back, "Рух назад"));
        }

        if (undo)
        {
            invoker.UndoLast();
        }

        if (redo)
        {
            invoker.RedoLast();
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 350, 25), "W/S - рух, Z - Undo, Y - Redo");
        GUI.Label(new Rect(20, 45, 350, 25),
            $"Позиція Z: {transform.position.z:F0} | Дій в історії: {invoker.HistoryCount}");

        if (GUI.Button(new Rect(20, 75, 200, 30), "Очистити історію"))
        {
            invoker.ClearHistory();
        }
    }
}