using System;
using System.Collections.Generic;
using UnityEngine;

public interface IUIComponent
{
    void Show();
}

public class UIPanel : IUIComponent
{
    private readonly List<IUIComponent> children = new List<IUIComponent>();
    private readonly Rect area;
    private readonly string title;

    public bool IsVisible { get; set; } = true;

    public UIPanel(Rect area, string title)
    {
        this.area = area;
        this.title = title;
    }

    public void Add(IUIComponent component)
    {
        children.Add(component);
    }

    public void Show()
    {
        if (!IsVisible)
        {
            return;
        }

        GUI.Box(area, title);

        foreach (IUIComponent child in children)
        {
            child.Show();
        }
    }
}

public class UIText : IUIComponent
{
    private readonly Rect area;
    private readonly string text;

    public UIText(Rect area, string text)
    {
        this.area = area;
        this.text = text;
    }

    public void Show()
    {
        GUI.Label(area, text);
    }
}

public class UIButton : IUIComponent
{
    private readonly Rect area;
    private readonly string label;
    private readonly Action onClick;

    public UIButton(Rect area, string label, Action onClick)
    {
        this.area = area;
        this.label = label;
        this.onClick = onClick;
    }

    public void Show()
    {
        if (GUI.Button(area, label))
        {
            onClick();
        }
    }
}

public class CompositeUIDemo : MonoBehaviour
{
    private UIPanel menu;
    private UIPanel inventory;

    void Awake()
    {
        menu = new UIPanel(new Rect(20, 20, 320, 190), "Головне меню");
        inventory = new UIPanel(new Rect(35, 100, 290, 90), "Інвентар");

        inventory.Add(new UIText(new Rect(50, 125, 240, 25), "Монети: 5"));
        inventory.Add(new UIText(new Rect(50, 150, 240, 25), "Зілля: 2"));

        menu.Add(new UIButton(
            new Rect(35, 50, 290, 30),
            "Показати / приховати інвентар",
            ToggleInventory));

        menu.Add(inventory);
    }

    void OnGUI()
    {
        menu.Show();
    }

    void ToggleInventory()
    {
        inventory.IsVisible = !inventory.IsVisible;
        Debug.Log(inventory.IsVisible ? "Інвентар показано" : "Інвентар приховано");
    }
}