using System;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    public event Action<string> OnItemCollected;

    void OnGUI()
    {
        if (GUI.Button(new Rect(20, 90, 200, 30), "Підібрати монету"))
        {
            OnItemCollected?.Invoke("Монета");
        }
    }
}