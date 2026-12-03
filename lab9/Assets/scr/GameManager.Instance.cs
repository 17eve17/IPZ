public sealed class GameManager
{
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new GameManager();
            }

            return instance;
        }
    }

    public int Score { get; private set; }

    private GameManager()
    {
    }

    public void AddScore(int value)
    {
        Score += value;
    }
}