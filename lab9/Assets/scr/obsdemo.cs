using System.Collections.Generic;
using UnityEngine;

public class ObserverDemo : MonoBehaviour
{
    private readonly EventManager eventManager = new EventManager();
    private readonly InventoryUI inventoryUI = new InventoryUI();

    void Start()
    {
        eventManager.Subscribe(inventoryUI);
        eventManager.Subscribe(new ItemLog());

        Debug.Log("Гравець підібрав монету.");
        eventManager.Notify();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 280, 30), "Монет: " + inventoryUI.ItemCount);
    }
}

public interface ISubscriber
{
    void UpdateUI();
}

public class EventManager
{
    private readonly List<ISubscriber> subscribers = new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        subscribers.Add(subscriber);
    }

    public void Notify()
    {
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.UpdateUI();
        }
    }
}

public class InventoryUI : ISubscriber
{
    public int ItemCount { get; private set; }

    public void UpdateUI()
    {
        ItemCount++;
    }
}

public class ItemLog : ISubscriber
{
    public void UpdateUI()
    {
        Debug.Log("Журнал: монету додано до інвентаря.");
    }
}