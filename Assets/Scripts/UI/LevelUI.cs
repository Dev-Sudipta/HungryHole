using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private LevelManager manager;

    [Header("HUD")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image progressFill;
    [SerializeField] private RectTransform timerPill;
    [SerializeField] private TMP_Text goalText;       

    [Header("Banner (optional)")]
    [SerializeField] private TMP_Text bannerText;     
    [SerializeField] private float autoNextDelay = 2.5f;

    [Header("Tuning")]
    [SerializeField] private float fillSpeed = 1.5f;
    [SerializeField] private int warnSeconds = 10;
    [SerializeField] private Color normalTimeColor = Color.white;
    [SerializeField] private Color warnTimeColor = new Color(1f, 0.35f, 0.35f);

    float shownFill, targetFill;
    int lastSecond = -1;

    void OnEnable()
    {
        manager.OnLevelLoaded += HandleLoaded;
        manager.OnProgress += RefreshProgress;
        manager.OnWin += HandleWin;
        manager.OnLose += HandleLose;
    }

    void OnDisable()
    {
        manager.OnLevelLoaded -= HandleLoaded;
        manager.OnProgress -= RefreshProgress;
        manager.OnWin -= HandleWin;
        manager.OnLose -= HandleLose;
    }

    void HandleLoaded()
    {
        StopAllCoroutines();
        if (bannerText) bannerText.gameObject.SetActive(false);
        shownFill = 0f;
        progressFill.fillAmount = 0f;
        lastSecond = -1;
        timerPill.localScale = Vector3.one;
        RefreshProgress();
    }

    void RefreshProgress()
    {
        int cur = 0, tgt = 0;
        for (int i = 0; i < manager.Targets.Length; i++)
        {
            cur += manager.Progress[i];
            tgt += manager.Targets[i];
        }
        targetFill = tgt > 0 ? (float)cur / tgt : 0f;
        if (goalText) goalText.text = $"{cur} / {tgt}";
    }

    void Update()
    {
        shownFill = Mathf.MoveTowards(shownFill, targetFill, fillSpeed * Time.deltaTime);
        progressFill.fillAmount = shownFill;

        if (manager.Current !=State.PLAYING) return;

        int sec = Mathf.CeilToInt(manager.TimeLeft);
        bool warn = sec <= warnSeconds;

        if (sec != lastSecond)
        {
            lastSecond = sec;
            timerText.text = $"{sec / 60}:{sec % 60:00}";
            timerText.color = warn ? warnTimeColor : normalTimeColor;
        }

        float pulse = warn ? 1f + 0.06f * Mathf.Abs(Mathf.Sin(Time.time * 6f)) : 1f;
        timerPill.localScale = Vector3.one * pulse;
    }

    void HandleWin() => StartCoroutine(EndRoutine("Level Complete!", true));
    void HandleLose() => StartCoroutine(EndRoutine("Time's Up!", false));

    IEnumerator EndRoutine(string message, bool won)
    {
        timerPill.localScale = Vector3.one;

        if (bannerText)
        {
            bannerText.text = message;
            bannerText.gameObject.SetActive(true);

            var rt = bannerText.rectTransform;
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                float k = t / 0.3f;
                rt.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, k) * (1f + 0.15f * Mathf.Sin(k * Mathf.PI));
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        yield return new WaitForSeconds(autoNextDelay);

        if (won && manager.HasNext) manager.NextLevel();
        else manager.Rerty();
    }
}