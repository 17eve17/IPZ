using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreUI : MonoBehaviour
{
    void OnGUI()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null)
        {
            return;
        }

        GUI.Label(new Rect(20, 20, 240, 25), "Рахунок: " + manager.Score);

        if (GUI.Button(new Rect(20, 50, 240, 30), "Додати 10 балів"))
        {
            manager.AddScore(10);
        }

        if (GUI.Button(new Rect(20, 90, 240, 30), "Перезавантажити сцену"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}