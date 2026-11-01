using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;
    
    [Header("Timer Settings")]
    public float totalTime = 600f; 
    
    [Header("UI")]
    public TextMeshProUGUI timerText;
    
    private float remainingTime;
    private bool isRunning = false;
    private bool hasEnded = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        remainingTime = totalTime;
        UpdateTimerDisplay();
    }
    
    public void StartTimer()
    {
        gameObject.SetActive(true);
        remainingTime = totalTime;
        isRunning = true;
        UpdateTimerDisplay();
    }
    
    public void StopTimer()
    {
        isRunning = false;

        if (dangerEdges != null)
        {
            foreach (var edge in dangerEdges)
                edge.color = Color.clear;
        }
    }
    
    void Update()
    {
        if (!isRunning || hasEnded) return;
        
        remainingTime -= Time.deltaTime;
        
        if (remainingTime <= 0)
        {
            remainingTime = 0;
            hasEnded = true;
            isRunning = false;
            OnTimeUp();
        }
        
        UpdateTimerDisplay();
        UpdateDangerEffects();
    }

    [Header("Danger Effects")]
    public float dangerStartTime = 120f;
    private UnityEngine.UI.Image[] dangerEdges;

    // Red screen edges and a pulsing clock in the last minutes, so the laser feels close.
    void UpdateDangerEffects()
    {
        float danger = Mathf.Clamp01(1f - remainingTime / dangerStartTime);
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.Lerp(2f, 8f, danger));

        if (timerText != null)
            timerText.transform.localScale = Vector3.one * (remainingTime <= 60f ? 1f + 0.12f * pulse : 1f);

        if (danger <= 0f && dangerEdges == null) return;
        if (dangerEdges == null) CreateDangerEdges();

        foreach (var edge in dangerEdges)
            edge.color = new Color(GameStyle.Danger.r, GameStyle.Danger.g, GameStyle.Danger.b, danger * (0.15f + 0.35f * pulse));
    }

    void CreateDangerEdges()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        Vector2[,] anchors =
        {
            { new Vector2(0, 1), new Vector2(1, 1) },
            { new Vector2(0, 0), new Vector2(1, 0) },
            { new Vector2(0, 0), new Vector2(0, 1) },
            { new Vector2(1, 0), new Vector2(1, 1) },
        };

        dangerEdges = new UnityEngine.UI.Image[4];
        for (int i = 0; i < 4; i++)
        {
            GameObject edge = new GameObject("DangerEdge");
            edge.transform.SetParent(canvas.transform, false);
            edge.transform.SetAsFirstSibling();

            RectTransform rt = edge.AddComponent<RectTransform>();
            rt.anchorMin = anchors[i, 0];
            rt.anchorMax = anchors[i, 1];
            rt.pivot = new Vector2(anchors[i, 0].x, anchors[i, 0].y);
            rt.sizeDelta = i < 2 ? new Vector2(0, 28) : new Vector2(28, 0);
            rt.anchoredPosition = Vector2.zero;

            dangerEdges[i] = edge.AddComponent<UnityEngine.UI.Image>();
            dangerEdges[i].raycastTarget = false;
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null) return;
        
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        
        if (remainingTime <= 180f) 
            timerText.color = new Color(1f, 0f, 0f, 1f);
        else if (remainingTime <= 300f) 
            timerText.color = new Color(1f, 0.5f, 0f); 
        else
            timerText.color = Color.white;
    }
    
    void OnTimeUp()
    {
        Debug.Log("SÜRE BİTTİ! Lazer dünyaya ulaşıyor...");
        
        LaserBeam laser = FindAnyObjectByType<LaserBeam>();
        if (laser != null)
        {
            laser.ImpactEarth();
        }
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTimerExpired();
        }
    }
    
    public float GetRemainingTime()
    {
        return remainingTime;
    }
}
