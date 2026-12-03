using UnityEngine;
using UnityEngine.InputSystem;

public interface IInputController
{
    float ReadHorizontal();
}

public class OldInputSystem
{
    public bool LeftIsHeld()
    {
        return Input.GetKey(KeyCode.A);
    }

    public bool RightIsHeld()
    {
        return Input.GetKey(KeyCode.D);
    }
}

public class LegacyInputAdapter : IInputController
{
    private readonly OldInputSystem oldInput;

    public LegacyInputAdapter(OldInputSystem oldInput)
    {
        this.oldInput = oldInput;
    }

    public float ReadHorizontal()
    {
        return (oldInput.RightIsHeld() ? 1f : 0f)
             - (oldInput.LeftIsHeld() ? 1f : 0f);
    }
}

public class NewInputController : IInputController
{
    public float ReadHorizontal()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return 0f;
        }

        return (keyboard.rightArrowKey.isPressed ? 1f : 0f)
             - (keyboard.leftArrowKey.isPressed ? 1f : 0f);
    }
}

public class AdapterDemo : MonoBehaviour
{
    private readonly IInputController legacyInput =
        new LegacyInputAdapter(new OldInputSystem());

    private readonly IInputController newInput = new NewInputController();

    private IInputController currentInput;
    private string inputLabel;

    void Awake()
    {
        SelectInput(legacyInput, "Старий ввід: A / D");
    }

    void Update()
    {
        float direction = currentInput.ReadHorizontal();
        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x + direction * 3f * Time.deltaTime, -4f, 4f);
        transform.position = position;
    }

    void SelectInput(IInputController input, string label)
    {
        currentInput = input;
        inputLabel = label;
        Debug.Log("Активне джерело: " + label);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 300, 25), inputLabel);
        GUI.Label(new Rect(20, 45, 250, 25), $"Позиція X: {transform.position.x:F1}");

        if (GUI.Button(new Rect(20, 75, 200, 30), "Стара система"))
        {
            SelectInput(legacyInput, "Старий ввід: A / D");
        }

        if (GUI.Button(new Rect(20, 115, 200, 30), "Нова система"))
        {
            SelectInput(newInput, "Новий ввід: ← / →");
        }
    }
}