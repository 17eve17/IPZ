using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    void Start()
    {
        Debug.Log("ScoreDisplay: поточний рахунок - " + GameManager.Instance.Score);
    }
}