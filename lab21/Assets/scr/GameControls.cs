using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory
{
    private readonly GameObject prefab;

    public EnemyFactory(GameObject prefab)
    {
        this.prefab = prefab;
    }

    public GameObject CreateEnemy(Vector3 position, GameManager game, Transform player)
    {
        GameObject clone = Object.Instantiate(prefab, position, Quaternion.identity);
        clone.AddComponent<Enemy>().Initialize(game, player);
        return clone;
    }
}

public interface ICommand
{
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private readonly Transform player;
    private readonly Vector3 previousPosition;
    private readonly Vector3 nextPosition;

    public MoveCommand(Transform player, Vector3 destination)
    {
        this.player = player;
        previousPosition = player.position;
        nextPosition = destination;
    }

    public void Execute()
    {
        player.position = nextPosition;
    }

    public void Undo()
    {
        player.position = previousPosition;
    }
}

public class CommandInvoker
{
    private readonly Stack<ICommand> history = new Stack<ICommand>();

    public void Execute(ICommand command)
    {
        command.Execute();
        history.Push(command);
        Debug.Log("CommandInvoker: рух збережено в історії.");
    }

    public void Undo()
    {
        if (history.Count > 0)
        {
            history.Pop().Undo();
            Debug.Log("CommandInvoker: останній рух скасовано.");
        }
    }

    public void Clear()
    {
        history.Clear();
    }
}

public class GameFacade
{
    private readonly GameManager game;
    private readonly Transform player;
    private readonly Vector3 startPosition;
    private readonly EnemyFactory factory;
    private readonly CommandInvoker commands = new CommandInvoker();
    private readonly List<GameObject> enemies = new List<GameObject>();
    private readonly List<GameObject> coins = new List<GameObject>();

    public GameFacade(GameManager game, Transform player, GameObject enemyPrefab)
    {
        this.game = game;
        this.player = player;
        startPosition = player.position;
        factory = new EnemyFactory(enemyPrefab);
    }

    public void StartGame()
    {
        ClearObjects(enemies);
        ClearObjects(coins);
        commands.Clear();
        player.position = startPosition;

        for (int i = 0; i < 3; i++)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            coin.name = "Coin " + (i + 1);
            coin.transform.position = new Vector3(-1f + i * 2f, 1f, 0f);
            coin.transform.localScale = Vector3.one * 0.3f;
            coins.Add(coin);
        }

        game.StartGame();
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if (!game.IsRunning)
        {
            return;
        }

        Vector3 position = new Vector3(2.5f - enemies.Count % 3 * 2f, 1f, 2.5f);
        enemies.Add(factory.CreateEnemy(position, game, player));
        Debug.Log("EnemyFactory: створено ворога.");
    }

    public void MovePlayer(Vector3 direction)
    {
        if (!game.IsRunning)
        {
            return;
        }

        Vector3 destination = player.position + direction;
        destination.x = Mathf.Clamp(destination.x, -4f, 4f);
        destination.z = Mathf.Clamp(destination.z, -1f, 4f);

        if (destination == player.position)
        {
            return;
        }

        commands.Execute(new MoveCommand(player, destination));

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            GameObject coin = coins[i];

            if (Vector3.Distance(player.position, coin.transform.position) <= 0.5f)
            {
                coins.RemoveAt(i);
                Object.Destroy(coin);
                game.CollectCoin();
                Debug.Log("Підібрано монету: " + game.Coins + "/3.");
            }
        }
    }

    public void UndoLastAction()
    {
        if (game.IsRunning)
        {
            commands.Undo();
        }
    }

    private void ClearObjects(List<GameObject> objects)
    {
        foreach (GameObject item in objects)
        {
            item.SetActive(false);
            Object.Destroy(item);
        }

        objects.Clear();
    }
}

public class GameControls : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject enemyPrefab;

    private GameFacade game;

    void Start()
    {
        if (GameManager.Instance == null || player == null || enemyPrefab == null)
        {
            Debug.LogError("Перевір GameManager, Player і Enemy Prefab.");
            enabled = false;
            return;
        }

        game = new GameFacade(GameManager.Instance, player, enemyPrefab);
    }

    void OnGUI()
    {
        if (game == null)
        {
            return;
        }

        GUILayout.BeginArea(new Rect(20, 80, 230, 250), GUI.skin.box);

        if (GUILayout.Button("Почати гру")) game.StartGame();
        if (GUILayout.Button("Створити ворога")) game.SpawnEnemy();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("←")) game.MovePlayer(Vector3.left);
        if (GUILayout.Button("→")) game.MovePlayer(Vector3.right);
        if (GUILayout.Button("↑")) game.MovePlayer(Vector3.forward);
        if (GUILayout.Button("↓")) game.MovePlayer(Vector3.back);
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Скасувати рух")) game.UndoLastAction();

        GUILayout.EndArea();
    }
}