using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// WaveManager — đã thêm logic spawn Boss mỗi wave chia hết cho 5
/// 
/// THAY ĐỔI SO VỚI BẢN GỐC:
///   1. Thêm [SerializeField] bossPrefab — kéo BossEnemy prefab vào Inspector
///   2. Thêm [SerializeField] warningUI  — Text cảnh báo Boss (để trống mặc định)
///   3. SpawnEnemy() — gọi SpawnBoss() nếu là wave Boss
///   4. EndWave()    — hiện thông báo "⚠ Đợt Boss sắp đến!" trước wave chia hết cho 5
///   5. Giữ nguyên 100% code cũ — chỉ thêm, không xóa
/// </summary>
public class WaveManager : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private GameObject[] enemyPrefabs;

    // --- THÊM MỚI: Boss prefab và UI cảnh báo ---
    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;         // kéo BossEnemy prefab vào đây
    [SerializeField] private TextMeshProUGUI warningUI;     // Text hiển thị cảnh báo Boss
    [SerializeField] private int bossWaveInterval = 7;      // Boss xuất hiện mỗi bao nhiêu wave

    [SerializeField] private TextMeshProUGUI waveUI;
    [SerializeField] private TextMeshProUGUI enemiesLeftToSpawnUI;
    [SerializeField] private TextMeshProUGUI countdownUI;

    [Header("Wave Settings")]
    [SerializeField] private int baseEnemies;
    [SerializeField] private float enemiesPerSecond;
    [SerializeField] private float maxEnemiesPerSecond = 4f;
    [SerializeField] private float enemiesPerSecondGrowth = 0.1f;
    [SerializeField] public float timeBetweenWaves;
    [SerializeField] private float difficultyScalingFactor;

    // ── THÊM MỚI ──────────────────────────────────────────────────
    [Header("Special Wave Settings")]
    [SerializeField] private int specialWaveInterval = 10;   // cứ mỗi bao nhiêu wave thì đặc biệt
    [SerializeField] private float specialSpeedMult = 1.5f; // enemy đặc biệt nhanh hơn bao nhiêu lần
    [SerializeField] private int specialEnemyCountAdd = 5;    // thêm bao nhiêu enemy so với bình thường

    private bool isSpecialWave = false;

    // Thêm biến:
    public bool tookDamageThisWave = false;

    public static WaveManager Instance { get; private set; }
    public readonly static UnityEvent onEnemyDestroy = new UnityEvent();

    private int currentWave = 1;
    public int CurrentWave
    {
        get { return currentWave; }
        set { currentWave = value; }
    }

    private float timeSinceLastSpawn;
    private int enemiesAlive;
    private int enemiesLeftToSpawn;
    private bool isSpawning = false;
    private List<Vector2Int> currentPath;
    private Coroutine countdownCoroutine;
    private float countdownTime;

    // --- THÊM MỚI: theo dõi Boss đã spawn chưa trong wave hiện tại ---
    private bool bossSpawnedThisWave = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        onEnemyDestroy.AddListener(EnemyDestroyed);
    }

    private void Update()
    {
        if (GameManager.Instance.currentState == GameManager.GameState.GameOver) return;

        int totalEnemiesLeft = enemiesLeftToSpawn + enemiesAlive;
        enemiesLeftToSpawnUI.text = totalEnemiesLeft.ToString();
        HUDManager.Instance?.SetEnemiesLeft(totalEnemiesLeft);

        if (!isSpawning) return;

        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= (1f / enemiesPerSecond) && enemiesLeftToSpawn > 0)
        {
            SpawnEnemy();
            enemiesLeftToSpawn--;
            enemiesAlive++;
            timeSinceLastSpawn = 0f;
        }

        if (enemiesAlive == 0 && enemiesLeftToSpawn == 0)
            EndWave();
    }

    public void StartSpawningEnemies()
    {
        StartCoroutine(StartWave());
    }

    private void OnGUI()
    {
        waveUI.text = currentWave.ToString();
        HUDManager.Instance?.SetWave(currentWave);
    }

    private void EnemyDestroyed()
    {
        enemiesAlive--;
    }

    private IEnumerator StartWave(float delay = 0f)
    {
        // Nếu special wave → spawn nhanh hơn x1.5
        if (isSpecialWave)
            enemiesPerSecond = Mathf.Min(maxEnemiesPerSecond, enemiesPerSecond * specialSpeedMult);
        Debug.Log("Đợt tấn công bắt đầu!");
        yield return new WaitForSeconds(delay);
        // Trong StartWave():
        tookDamageThisWave = false;
        isSpawning = true;
        bossSpawnedThisWave = false; // reset cờ Boss mỗi wave mới
        Plot.CloseCurrentUpgradeUI(); // đóng menu upgrade khi wave bắt đầu
        GameManager.Instance.ChangeState(GameManager.GameState.Wave);
        currentPath = GameManager.Instance.GetPath();
        enemiesPerSecond = Mathf.Min(maxEnemiesPerSecond,
            enemiesPerSecond * (1 + (currentWave - 1) * enemiesPerSecondGrowth));
        enemiesLeftToSpawn = EnemiesPerWave();
    }

    private void EndWave()
    {
        Debug.Log("Đợt tấn công kết thúc.");
        GameManager.Instance.ChangeState(GameManager.GameState.Building);
        isSpawning = false;
        timeSinceLastSpawn = 0f;
        currentWave++;
        CheckAndTriggerSpecialWave();

        // --- THÊM MỚI: cảnh báo trước wave Boss ---
        if (currentWave % bossWaveInterval == 0)
            StartCoroutine(ShowBossWarning());

        StartCountdown(timeBetweenWaves);
        // Trong EndWave() — thêm 2 dòng:
        AchievementManager.Instance?.OnWaveCompleted(currentWave);
        AchievementManager.Instance?.OnWaveEndedNoHitCheck(!tookDamageThisWave);
    }

    // ─────────────────────────────────────────────────────────────
    // THÊM MỚI — CheckAndTriggerSpecialWave
    // Gọi ngay sau currentWave++ trong EndWave()
    // Nếu wave sắp tới là special → bật cờ + hiện cảnh báo trong countdown
    // ─────────────────────────────────────────────────────────────
    private void CheckAndTriggerSpecialWave()
    {
        if (currentWave % specialWaveInterval == 0)
        {
            isSpecialWave = true;
            Debug.Log($"[SpecialWave] Wave {currentWave} là đợt tấn công đặc biệt!");
            StartCoroutine(SpecialWaveWarningCoroutine());
        }
        else
        {
            isSpecialWave = false;
        }
    }

    // ─────────────────────────────────────────────────────────────
    // THÊM MỚI — SpecialWaveWarningCoroutine
    // Hiện cảnh báo đỏ trong 3 giây đầu của countdown
    // warningUI ẩn/hiện tự động — không cần làm gì thêm trong Editor
    // ─────────────────────────────────────────────────────────────
    private IEnumerator SpecialWaveWarningCoroutine()
    {
        if (warningUI == null) yield break;

        // Bật cảnh báo
        warningUI.text = $"⚠ ĐỢT {currentWave}: TẤN CÔNG ĐẶC BIỆT!\n"
                       + $"Địch nhanh hơn x{specialSpeedMult} | Nhiều hơn +{specialEnemyCountAdd} con";
        warningUI.gameObject.SetActive(true);

        // Nhấp nháy 3 lần để thu hút sự chú ý
        for (int i = 0; i < 3; i++)
        {
            warningUI.color = new Color(1f, 0.2f, 0.2f, 1f);   // đỏ đậm
            yield return new WaitForSeconds(0.3f);
            warningUI.color = new Color(1f, 0.6f, 0.0f, 1f);   // cam
            yield return new WaitForSeconds(0.3f);
        }

        // Giữ màu đỏ trong phần còn lại của 3 giây
        warningUI.color = new Color(1f, 0.2f, 0.2f, 1f);
        yield return new WaitForSeconds(1.4f); // 0.6 * 3 + 1.4 = 3 giây tổng

        // Tắt cảnh báo
        warningUI.gameObject.SetActive(false);
        warningUI.text = "";
    }


    // -------------------------------------------------------
    // SpawnEnemy — thêm logic spawn Boss ở đầu wave Boss
    // -------------------------------------------------------
    private void SpawnEnemy()
    {
        // --- THÊM MỚI: spawn Boss 1 lần duy nhất mỗi wave Boss ---
        if (IsBossWave() && !bossSpawnedThisWave && bossPrefab != null)
        {
            SpawnBoss();
            bossSpawnedThisWave = true;
            return; // lần đầu spawn Boss, các lần sau spawn enemy thường
        }

        // Logic gốc — không thay đổi
        int enemyIndex = GetEnemyIndexForWave();
        GameObject prefabToSpawn = enemyPrefabs[enemyIndex];
        GameObject newEnemyObject = Instantiate(prefabToSpawn);
        Vector3 startPosition = GridManager.Instance.GetWorldPosition(currentPath[0].x, currentPath[0].y);
        newEnemyObject.transform.position = startPosition;
        Enemy newEnemy = newEnemyObject.GetComponent<Enemy>();
        newEnemy.Move(currentPath);
    }

    // -------------------------------------------------------
    // SpawnBoss — tạo Boss tại điểm xuất phát
    // -------------------------------------------------------
    private void SpawnBoss()
    {
        Debug.Log($"[Boss] Xuất hiện tại Wave {currentWave}!");
        GameObject bossObject = Instantiate(bossPrefab);
        Vector3 startPosition = GridManager.Instance.GetWorldPosition(currentPath[0].x, currentPath[0].y);
        bossObject.transform.position = startPosition;

        Enemy bossEnemy = bossObject.GetComponent<Enemy>();
        if (bossEnemy != null)
            bossEnemy.Move(currentPath);
    }

    // -------------------------------------------------------
    // IsBossWave — kiểm tra wave hiện tại có phải wave Boss
    // -------------------------------------------------------
    private bool IsBossWave()
    {
        return currentWave % bossWaveInterval == 0;
    }

    // -------------------------------------------------------
    // ShowBossWarning — hiện cảnh báo trước wave Boss
    // -------------------------------------------------------
    private IEnumerator ShowBossWarning()
    {
        if (warningUI == null) yield break;

        warningUI.text = $"⚠ ĐỢT {currentWave}: BOSS SẮP TẤN CÔNG!";
        warningUI.gameObject.SetActive(true);

        yield return new WaitForSeconds(3f);

        warningUI.gameObject.SetActive(false);
        warningUI.text = "";
    }

    // -------------------------------------------------------
    // Các hàm gốc — giữ nguyên 100%
    // -------------------------------------------------------
    private int GetEnemyIndexForWave()
    {
        int enemyPrefabsCount = enemyPrefabs.Length;
        int[] enemyWeights = new int[enemyPrefabsCount];

        enemyWeights[0] = Mathf.Max(20, 90 - (currentWave - 1) * 10);
        int remainingWeight = 100 - enemyWeights[0];
        int remainingTypes = enemyPrefabsCount - 1;

        for (int i = 1; i < enemyPrefabsCount; i++)
            enemyWeights[i] = remainingWeight / remainingTypes;

        int totalWeight = enemyWeights.Sum();
        int randomNumber = UnityEngine.Random.Range(0, totalWeight);
        int rangeMin = 0;

        for (int i = 0; i < enemyPrefabsCount; i++)
        {
            int rangeMax = rangeMin + enemyWeights[i];
            if (randomNumber >= rangeMin && randomNumber < rangeMax) return i;
            rangeMin = rangeMax;
        }
        return 0;
    }

    private int EnemiesPerWave()
    {
        int baseCount = Mathf.RoundToInt(baseEnemies * Mathf.Pow(currentWave, difficultyScalingFactor));

        // ── THÊM MỚI: special wave có thêm enemy ─────────────────
        return isSpecialWave ? baseCount + specialEnemyCountAdd : baseCount;
        // ──────────────────────────────────────────────────────────
    }

    public void StartCountdown(float countdownTime)
    {
        if (countdownCoroutine != null) StopCoroutine(countdownCoroutine);
        this.countdownTime = countdownTime;
        countdownCoroutine = StartCoroutine(CountdownCoroutine());
        Debug.Log("Đếm ngược bắt đầu: " + countdownTime);
    }

    private IEnumerator CountdownCoroutine()
    {
        while (countdownTime > 0)
        {
            countdownUI.text = countdownTime.ToString("0");
            HUDManager.Instance?.SetCountdown(countdownTime);
            yield return new WaitForSeconds(1f);
            countdownTime--;
        }
        countdownUI.text = "0";
        StartSpawningEnemies();
    }
}