using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// AchievementManager — Singleton quản lý 10 thành tích
/// Gắn vào GameObject "AchievementManager" trong Managers
///
/// Kết nối:
///   Enemy.TakeDamage()            → AchievementManager.OnEnemyKilled()
///   BossEnemy.TakeDamage()        → AchievementManager.OnBossKilled()
///   WaveManager.EndWave()         → AchievementManager.OnWaveCompleted(wave)
///   GameManager.ChangePlayerHealth() → AchievementManager.OnHealthChanged(health)
///   CurrencyManager.IncreaseCurrency() → AchievementManager.OnCurrencyEarned(amount)
///   Tower.Start()                 → AchievementManager.OnTowerBuilt()
/// </summary>
public class AchievementManager : MonoBehaviour
{
    public static AchievementManager Instance { get; private set; }

    [Header("Popup UI — kéo vào Inspector")]
    [SerializeField] private GameObject popupPanel;      // panel nền popup
    [SerializeField] private Image popupIcon;   // emoji icon
    [SerializeField] private TextMeshProUGUI popupTitle;  // tên thành tích
    [SerializeField] private TextMeshProUGUI popupDesc;   // mô tả

    [Header("Popup Icon")]
    [SerializeField] private Sprite[] towerIcons;

    [Header("Popup Settings")]
    [SerializeField] private float popupDuration = 7f;
    [SerializeField] private float popupSlideDistance = 100f;

    // ── 10 Thành tích ─────────────────────────────────────
    private List<AchievementData> _achievements;

    // Biến theo dõi nội bộ
    private int _totalKills = 0;
    private int _bossKills = 0;
    private int _towersBuilt = 0;
    private int _totalGoldEarned = 0;
    private int _wavesCompleted = 0;
    private int _consecutiveNoHit = 0; // wave liên tiếp không mất máu
    private int _lastHealth = -1;
    private bool _popupRunning = false;

    private Queue<AchievementData> _popupQueue = new Queue<AchievementData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        InitAchievements();
        LoadAll();

        if (popupPanel != null) popupPanel.SetActive(false);
    }

    // ── Khởi tạo 10 thành tích ────────────────────────────
    private void InitAchievements()
    {
        _achievements = new List<AchievementData>
        {
            new AchievementData {
                id = "kill_50",       icon = towerIcons[0],
                title = "Sát thủ mới vào nghề",
                description = "Tiêu diệt 50 enemy",
                targetValue = 50
            },
            new AchievementData {
                id = "kill_200",      icon = towerIcons[1],
                title = "Đao phủ không ngừng",
                description = "Tiêu diệt 200 enemy",
                targetValue = 200
            },
            new AchievementData {
                id = "kill_500",      icon = towerIcons[2],
                title = "Huyền thoại chiến trường",
                description = "Tiêu diệt 500 enemy",
                targetValue = 500
            },
            new AchievementData {
                id = "boss_first",    icon = towerIcons[3],
                title = "Giết Boss đầu tiên",
                description = "Tiêu diệt Boss lần đầu",
                targetValue = 1
            },
            new AchievementData {
                id = "boss_5",        icon = towerIcons[4],
                title = "Khắc tinh Boss",
                description = "Tiêu diệt 5 Boss",
                targetValue = 5
            },
            new AchievementData {
                id = "wave_10",       icon = towerIcons[5],
                title = "Vượt sóng đầu tiên",
                description = "Sống sót qua Wave 10",
                targetValue = 10
            },
            new AchievementData {
                id = "wave_20",       icon = towerIcons[6],
                title = "Pháo đài bất khả xâm phạm",
                description = "Sống sót qua Wave 20",
                targetValue = 20
            },
            new AchievementData {
                id = "no_hit_3",      icon = towerIcons[7],
                title = "Tường đồng vách sắt",
                description = "Không mất máu 3 wave liên tiếp",
                targetValue = 3
            },
            new AchievementData {
                id = "build_10",      icon = towerIcons[8],
                title = "Kiến trúc sư phòng thủ",
                description = "Xây 10 tháp trong 1 ván",
                targetValue = 10
            },
            new AchievementData {
                id = "gold_1000",     icon = towerIcons[9],
                title = "Phú ông chiến trận",
                description = "Kiếm tổng cộng 1000 vàng",
                targetValue = 1000
            },
        };
    }

    // ── API gọi từ các script khác ────────────────────────

    /// Gọi từ Enemy.cs khi enemy chết (reward > 0)
    public void OnEnemyKilled()
    {
        _totalKills++;
        UpdateProgress("kill_50", _totalKills);
        UpdateProgress("kill_200", _totalKills);
        UpdateProgress("kill_500", _totalKills);
    }

    /// Gọi từ BossEnemy.cs khi boss chết
    public void OnBossKilled()
    {
        _bossKills++;
        UpdateProgress("boss_first", _bossKills);
        UpdateProgress("boss_5", _bossKills);
        OnEnemyKilled(); // boss cũng tính kill thường
    }

    /// Gọi từ WaveManager.EndWave() với số wave vừa hoàn thành
    public void OnWaveCompleted(int wave)
    {
        _wavesCompleted = wave;
        UpdateProgress("wave_10", wave);
        UpdateProgress("wave_20", wave);
    }

    /// Gọi từ GameManager.ChangePlayerHealth()
    public void OnHealthChanged(int newHealth)
    {
        if (_lastHealth < 0) { _lastHealth = newHealth; return; }

        if (newHealth < _lastHealth)
        {
            // Mất máu → reset chuỗi không bị đánh
            _consecutiveNoHit = 0;
        }
        _lastHealth = newHealth;
    }

    /// Gọi từ WaveManager khi wave kết thúc — check no-hit streak
    public void OnWaveEndedNoHitCheck(bool tookDamageThisWave)
    {
        if (!tookDamageThisWave)
        {
            _consecutiveNoHit++;
            UpdateProgress("no_hit_3", _consecutiveNoHit);
        }
        else
        {
            _consecutiveNoHit = 0;
        }
    }

    /// Gọi từ Tower.Start() khi xây tháp
    public void OnTowerBuilt()
    {
        _towersBuilt++;
        UpdateProgress("build_10", _towersBuilt);
    }

    /// Gọi từ CurrencyManager.IncreaseCurrency()
    public void OnCurrencyEarned(int amount)
    {
        _totalGoldEarned += amount;
        UpdateProgress("gold_1000", _totalGoldEarned);
    }

    // ── Logic cốt lõi ─────────────────────────────────────
    private void UpdateProgress(string id, int newValue)
    {
        if (_achievements == null)
        {
            Debug.LogError("_achievements NULL");
            return;
        }
        AchievementData ach = _achievements.Find(a => a.id == id);
         if (_achievements == null)
    {
        Debug.LogError("_achievements NULL");
        return;
    }
        if (ach == null || ach.isUnlocked) return;

        ach.currentValue = newValue;

        if (ach.currentValue >= ach.targetValue)
        {
            ach.isUnlocked = true;
            SaveAchievement(ach);
            EnqueuePopup(ach);
            Debug.Log($"[Achievement] 🎉 Đạt thành tích: {ach.title}");
        }
        else
        {
            // Lưu tiến độ
            PlayerPrefs.SetInt($"ach_progress_{ach.id}", ach.currentValue);
        }
    }

    // ── Popup queue ────────────────────────────────────────
    private void EnqueuePopup(AchievementData ach)
    {
        _popupQueue.Enqueue(ach);
        if (!_popupRunning)
            StartCoroutine(ProcessPopupQueue());
    }

    private IEnumerator ProcessPopupQueue()
    {
        _popupRunning = true;
        while (_popupQueue.Count > 0)
        {
            AchievementData ach = _popupQueue.Dequeue();
            yield return StartCoroutine(ShowPopup(ach));
            yield return new WaitForSeconds(0.3f);
        }
        _popupRunning = false;
    }

    private IEnumerator ShowPopup(AchievementData ach)
    {
        if (popupPanel == null) yield break;

        // Điền nội dung
        if (popupIcon != null) popupIcon.sprite = ach.icon;
        if (popupTitle != null) popupTitle.text = ach.title;
        if (popupDesc != null) popupDesc.text = ach.description;

        // Slide in từ phải
        RectTransform rt = popupPanel.GetComponent<RectTransform>();
        Vector2 shownPos = rt.anchoredPosition;
        Vector2 hiddenPos = shownPos + new Vector2(popupSlideDistance + 300f, 0f);

        popupPanel.SetActive(true);
        rt.anchoredPosition = hiddenPos;

        // Slide in
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 4f;
            rt.anchoredPosition = Vector2.Lerp(hiddenPos, shownPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        yield return new WaitForSecondsRealtime(popupDuration);

        // Slide out
        t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 4f;
            rt.anchoredPosition = Vector2.Lerp(shownPos, hiddenPos, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        popupPanel.SetActive(false);
        rt.anchoredPosition = shownPos;
    }

    // ── Save / Load PlayerPrefs ────────────────────────────
    private void SaveAchievement(AchievementData ach)
    {
        PlayerPrefs.SetInt($"ach_unlocked_{ach.id}", 1);
        PlayerPrefs.SetInt($"ach_progress_{ach.id}", ach.targetValue);
        PlayerPrefs.Save();
    }

    private void LoadAll()
    {
        foreach (var ach in _achievements)
        {
            ach.isUnlocked = PlayerPrefs.GetInt($"ach_unlocked_{ach.id}", 0) == 1;
            ach.currentValue = PlayerPrefs.GetInt($"ach_progress_{ach.id}", 0);
        }
    }

    /// Lấy danh sách thành tích để hiện UI bảng thành tích
    public List<AchievementData> GetAll() => _achievements;

    /// Xóa toàn bộ thành tích (dùng khi debug)
    public void ResetAll()
    {
        foreach (var ach in _achievements)
        {
            PlayerPrefs.DeleteKey($"ach_unlocked_{ach.id}");
            PlayerPrefs.DeleteKey($"ach_progress_{ach.id}");
            ach.isUnlocked = false;
            ach.currentValue = 0;
        }
        PlayerPrefs.Save();
    }
}
