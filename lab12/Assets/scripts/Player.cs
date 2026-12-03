using System;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Player : MonoBehaviour
{
    public event Action<int> OnHealthChanged;
    public int Health { get; private set; } = 100;

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        bool damagePressed = Keyboard.current != null &&
                             Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        bool damagePressed = Input.GetKeyDown(KeyCode.Space);
#endif

        if (damagePressed)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || Health == 0)
        {
            return;
        }

        Health = Mathf.Max(0, Health - amount);
        OnHealthChanged?.Invoke(Health);
    }
}