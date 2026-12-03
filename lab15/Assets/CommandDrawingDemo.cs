using UnityEngine;
using UnityEngine.UI;

public class CommandDrawingDemo : MonoBehaviour
{
    [SerializeField] private GameObject deleteTarget;

    private readonly CommandInvoker invoker = new CommandInvoker();
    private readonly Rect drawingArea = new Rect(20, 130, 340, 200);

    private RectTransform drawingPanel;
    private GameObject currentStroke;
    private Vector2 previousPoint;
    private Vector2 historyScroll;

    void Awake()
    {
        Image background = CreateImage("Поле для малювання", transform);
        background.color = new Color(0.12f, 0.14f, 0.18f);
        drawingPanel = background.rectTransform;
        drawingPanel.anchoredPosition = new Vector2(drawingArea.x, -drawingArea.y);
        drawingPanel.sizeDelta = drawingArea.size;
    }

    void OnGUI()
    {
        HandleDrawing();

        GUI.Label(new Rect(20, 105, 340, 25), "Затисни ліву кнопку миші й проведи лінію");

        GUILayout.BeginArea(new Rect(380, 125, 250, 215), GUI.skin.box);

        if (GUILayout.Button("Видалити сферу") &&
            deleteTarget != null && deleteTarget.activeSelf)
        {
            invoker.ExecuteCommand(new DeleteCommand(deleteTarget));
        }

        if (GUILayout.Button("Undo"))
        {
            invoker.UndoLast();
        }

        GUILayout.Label("Історія дій - останні зверху");
        historyScroll = GUILayout.BeginScrollView(historyScroll);

        foreach (ICommand command in invoker.History)
        {
            GUILayout.Label(command.Name);
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    void HandleDrawing()
    {
        Event input = Event.current;

        if (input.type == EventType.MouseDown && input.button == 0 &&
            drawingArea.Contains(input.mousePosition))
        {
            currentStroke = new GameObject("Штрих", typeof(RectTransform));
            RectTransform stroke = (RectTransform)currentStroke.transform;
            stroke.SetParent(drawingPanel, false);
            stroke.anchorMin = stroke.anchorMax = stroke.pivot = new Vector2(0, 1);
            stroke.anchoredPosition = Vector2.zero;
            previousPoint = input.mousePosition - drawingArea.position;
            input.Use();
        }
        else if (input.type == EventType.MouseDrag && currentStroke != null)
        {
            if (drawingArea.Contains(input.mousePosition))
            {
                Vector2 point = input.mousePosition - drawingArea.position;
                Vector2 offset = point - previousPoint;

                if (offset.sqrMagnitude >= 1f)
                {
                    Image segment = CreateImage("Лінія", currentStroke.transform);
                    segment.color = Color.cyan;

                    RectTransform line = segment.rectTransform;
                    line.pivot = new Vector2(0, 0.5f);
                    line.anchoredPosition = new Vector2(previousPoint.x, -previousPoint.y);
                    line.sizeDelta = new Vector2(offset.magnitude + 1f, 3f);
                    line.localRotation = Quaternion.Euler(
                        0f, 0f, Mathf.Atan2(-offset.y, offset.x) * Mathf.Rad2Deg);

                    previousPoint = point;
                }
            }

            input.Use();
        }
        else if (input.type == EventType.MouseUp && input.button == 0 &&
                 currentStroke != null)
        {
            if (currentStroke.transform.childCount > 0)
            {
                invoker.ExecuteCommand(new DrawStrokeCommand(currentStroke));
            }
            else
            {
                Destroy(currentStroke);
            }

            currentStroke = null;
            input.Use();
        }
    }

    Image CreateImage(string objectName, Transform parent)
    {
        GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        Image image = item.GetComponent<Image>();
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);

        return image;
    }
}

public class DrawStrokeCommand : ICommand
{
    private readonly GameObject stroke;

    public string Name => "Намальовано штрих";

    public DrawStrokeCommand(GameObject stroke)
    {
        this.stroke = stroke;
    }

    public void Execute()
    {
        stroke.SetActive(true);
    }

    public void Undo()
    {
        stroke.SetActive(false);
    }
}

public class DeleteCommand : ICommand
{
    private readonly GameObject target;

    public string Name => "Видалено: " + target.name;

    public DeleteCommand(GameObject target)
    {
        this.target = target;
    }

    public void Execute()
    {
        target.SetActive(false);
    }

    public void Undo()
    {
        target.SetActive(true);
    }
}