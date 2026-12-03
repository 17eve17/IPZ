using UnityEngine;

public class ScorePickup : MonoBehaviour
{
    void Awake()
    {
        GameManager.Instance.AddScore(10);
        Debug.Log("ScorePickup: додано 10 балів");
    }
}