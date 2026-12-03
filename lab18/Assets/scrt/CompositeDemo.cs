using System.Collections.Generic;
using UnityEngine;

public interface IGameComponent
{
    Transform Node { get; }
    void Render();
}

public abstract class SceneLeaf : IGameComponent
{
    private readonly Renderer objectRenderer;

    public Transform Node { get; }

    protected SceneLeaf(string name, PrimitiveType shape, Vector3 position)
    {
        GameObject item = GameObject.CreatePrimitive(shape);
        item.name = name;
        Node = item.transform;
        Node.position = position;

        objectRenderer = item.GetComponent<Renderer>();
        objectRenderer.enabled = false;
    }

    public void Render()
    {
        objectRenderer.enabled = true;
        Debug.Log("Показано об'єкт: " + Node.name);
    }
}

public class Enemy : SceneLeaf
{
    public Enemy() : base("Enemy", PrimitiveType.Capsule, new Vector3(-2.5f, 1f, 0f))
    {
    }
}

public class Tree : SceneLeaf
{
    public Tree() : base("Tree", PrimitiveType.Cylinder, new Vector3(0f, 1f, 0f))
    {
    }
}

public class Building : SceneLeaf
{
    public Building() : base("Building", PrimitiveType.Cube, new Vector3(2.5f, 1f, 0f))
    {
        Node.localScale = new Vector3(1.5f, 2f, 1.5f);
    }
}

public class Group : IGameComponent
{
    private readonly List<IGameComponent> children = new List<IGameComponent>();

    public Transform Node { get; }

    public Group(string name)
    {
        Node = new GameObject(name).transform;
    }

    public void Add(IGameComponent component)
    {
        children.Add(component);
        component.Node.SetParent(Node);
    }

    public void Render()
    {
        Debug.Log("Показано групу: " + Node.name);

        foreach (IGameComponent child in children)
        {
            child.Render();
        }
    }
}

public class CompositeDemo : MonoBehaviour
{
    void Start()
    {
        Group level = new Group("Level");
        Group environment = new Group("Environment");

        environment.Add(new Tree());
        environment.Add(new Building());

        level.Add(new Enemy());
        level.Add(environment);

        level.Render();
    }
}