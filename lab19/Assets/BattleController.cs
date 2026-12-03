using UnityEngine;

public class BattleAnimation
{
    private readonly Transform target;
    private Quaternion initialRotation;
    private bool playing;

    public BattleAnimation(Transform target)
    {
        this.target = target;
    }

    public void Play()
    {
        initialRotation = target.rotation;
        playing = true;
        Debug.Log("BattleAnimation: анімацію розпочато.");
    }

    public void Update()
    {
        if (playing)
        {
            target.Rotate(0f, 120f * Time.deltaTime, 0f);
        }
    }

    public void Stop()
    {
        playing = false;
        target.rotation = initialRotation;
        Debug.Log("BattleAnimation: анімацію зупинено.");
    }
}

public class DamageSystem
{
    public int CalculateDamage(int attack, int defense)
    {
        int damage = Mathf.Max(0, attack - defense);
        Debug.Log($"DamageSystem: {attack} - {defense} = {damage} шкоди.");
        return damage;
    }
}

public class BattleUI
{
    public string Status { get; private set; } = "Бій ще не розпочато";

    public void ShowBattle(int enemyHealth)
    {
        Status = "Бій триває. HP ворога: " + enemyHealth;
        Debug.Log("BattleUI: показано стан бою.");
    }

    public void ShowResult(int enemyHealth)
    {
        Status = "Бій завершено. HP ворога: " + enemyHealth;
        Debug.Log("BattleUI: показано результат бою.");
    }
}

public class BattleFacade
{
    private readonly BattleAnimation animation;
    private readonly AudioSystem audio;
    private readonly DamageSystem damage = new DamageSystem();
    private readonly BattleUI ui = new BattleUI();

    private bool battleActive;
    private int enemyHealth;

    public string Status => ui.Status;

    public BattleFacade(Transform target, AudioSource source)
    {
        animation = new BattleAnimation(target);
        audio = new AudioSystem(source);
    }

    public void StartBattle()
    {
        if (battleActive)
        {
            return;
        }

        Debug.Log("BattleFacade: початок бою.");
        battleActive = true;

        animation.Play();
        audio.PlayMusic();
        enemyHealth = 100 - damage.CalculateDamage(30, 8);
        ui.ShowBattle(enemyHealth);
    }

    public void EndBattle()
    {
        if (!battleActive)
        {
            return;
        }

        Debug.Log("BattleFacade: завершення бою.");
        animation.Stop();
        audio.StopMusic();
        ui.ShowResult(enemyHealth);

        battleActive = false;
    }

    public void Update()
    {
        animation.Update();
    }
}

[RequireComponent(typeof(AudioSource))]
public class BattleController : MonoBehaviour
{
    private BattleFacade battle;

    void Awake()
    {
        battle = new BattleFacade(transform, GetComponent<AudioSource>());
    }

    void Update()
    {
        battle.Update();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(260, 20, 340, 25), battle.Status);

        if (GUI.Button(new Rect(260, 75, 190, 30), "Почати бій"))
        {
            battle.StartBattle();
        }

        if (GUI.Button(new Rect(260, 115, 190, 30), "Завершити бій"))
        {
            battle.EndBattle();
        }
    }
}