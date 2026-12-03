using UnityEngine;

public interface IAttackStrategy
{
    string Name { get; }
    void Attack();
}

public class Player : MonoBehaviour
{
    private IAttackStrategy attackStrategy;

    public void SetStrategy(IAttackStrategy strategy)
    {
        attackStrategy = strategy;
    }

    public void Attack()
    {
        attackStrategy?.Attack();
    }
}