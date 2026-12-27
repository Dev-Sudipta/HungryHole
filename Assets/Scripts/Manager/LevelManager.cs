using System;
using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelConfig levelConfig;
    [SerializeField] private PropsSpawner spawner;
    [SerializeField] private Hole hole;
    [SerializeField] private Transform ground;
    [SerializeField] private Transform voidPlane;
    [SerializeField] private int startLevelOverride = -1;
    public State Current { get; private set; }
    public LevelData Level { get; private set; }
    public int LevelIndex { get; private set; }
    public float TimeLeft { get; private set; }
    public int[] Targets { get; private set; }
    public int[] Progress { get; private set; }
    public bool HasNext => LevelIndex < levelConfig.levels.Count- 1;
    public event Action OnLevelLoaded, OnProgress, OnWin, OnLose;

    const string SaveKey = "hole_level";
    readonly int[] spawned = new int[Enum.GetValues(typeof(PropCataGory)).Length];

    void OnEnable() => Swallowable.OnAnySwallowed += HandleSwallowed;
    void OnDisable() => Swallowable.OnAnySwallowed -= HandleSwallowed;

    private void Start()
    {
        //LoadLevel(startLevelOverride >= 0 ? startLevelOverride : PlayerPrefs.GetInt(SaveKey, 0));
        LoadLevel(3);
    }
    void LoadLevel(int index)
    {
        StopAllCoroutines();
        StartCoroutine(LoadRoutine(Mathf.Clamp(index, 0, levelConfig.levels.Count - 1)));
    }
    public void NextLevel()
    {
        LoadLevel(LevelIndex + 1);
    }
    public void Rerty()
    {
        LoadLevel(LevelIndex);
    }
    IEnumerator LoadRoutine(int index)
    {
        Current=State.LOADING;

        LevelIndex = index;
        Level=levelConfig.levels[LevelIndex];
        Vector2 h = Level.mapHalfSize;
        ground.localScale = new Vector3(h.x * 2f / 10f, 1f, h.y * 2f / 10f);
        if (voidPlane)
            voidPlane.localScale = new Vector3(ground.localScale.x * 3f, 1f, ground.localScale.z * 3f);
        hole.Setup(Level);                       
        spawner.Clear();
        Array.Clear(spawned, 0, spawned.Length);
        yield return spawner.Spawn(Level, spawned);

        
        int total = 0;
        foreach (int c in spawned) total += c;

        int n = Level.goals.Length;
        Targets = new int[n];
        Progress = new int[n];
        for (int i = 0; i < n; i++)
        {
            var g = Level.goals[i];
            int available = g.anyCategory ? total : spawned[(int)g.category];
            Targets[i] = Mathf.Min(g.amount, available);
            //if (Targets[i] < g.amount)
            //    Debug.LogWarning($"{Level.levelName}: goal {i} e {g.amount} chaichhe, matro {available} ta spawn hoyeche");
        }

        TimeLeft = Level.timeLimit;
        hole.SetActive(true);
        Current = State.PLAYING;
        OnLevelLoaded?.Invoke();
    }
    void Update()
    {
        if (Current != State.PLAYING) return;

        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            Finish(false);
        }
    }
    void HandleSwallowed(Swallowable s, Hole by)
    {
        Debug.Log($"Swallowed: {s.name} by {by.name}");
        if (Current != State.PLAYING || !by.IsPlayer) return;

        bool allDone = true;
        for (int i = 0; i < Level.goals.Length; i++)
        {
            var g = Level.goals[i];
            if ((g.anyCategory || g.category == s.Category) && Progress[i] < Targets[i])
                Progress[i]++;
            if (Progress[i] < Targets[i]) allDone = false;
        }

        OnProgress?.Invoke();
        if (allDone) Finish(true);
    }

    void Finish(bool won)
    {
        Current = won ? State.WON : State.LOST;
        hole.SetActive(false);

        if (won)
        {
            Debug.Log("Level Won!");
            int next = Mathf.Min(LevelIndex + 1, levelConfig.levels.Count - 1);
            if (next > PlayerPrefs.GetInt(SaveKey, 0)) PlayerPrefs.SetInt(SaveKey, next);
            OnWin?.Invoke();
            NextLevel();
        }
        else OnLose?.Invoke();
    }
}
