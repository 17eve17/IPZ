using UnityEngine;

public class ArtifactDemo : MonoBehaviour
{
    [SerializeField] private ArtifactPrototype template;

    private ArtifactPrototype[] artifacts;

    void Start()
    {
        if (template == null)
        {
            Debug.LogError("Признач ArtifactTemplate у полі Template.");
            return;
        }

        artifacts = new[]
        {
            CreateArtifact("Меч", 25),
            CreateArtifact("Щит", 15),
            CreateArtifact("Зілля", 40)
        };

        foreach (ArtifactPrototype artifact in artifacts)
        {
            Debug.Log($"Клон: {artifact.Title}. Сила ефекту: {artifact.Power}.");
        }

        Debug.Log($"Шаблон: {template.Title}. Початкова сила: {template.Power}.");
    }

    ArtifactPrototype CreateArtifact(string title, int power)
    {
        ArtifactPrototype clone = Instantiate(template);
        clone.name = title;
        clone.Title = title;
        clone.Power = power;
        return clone;
    }

    void OnDestroy()
    {
        if (artifacts == null)
        {
            return;
        }

        foreach (ArtifactPrototype artifact in artifacts)
        {
            Destroy(artifact);
        }
    }
}