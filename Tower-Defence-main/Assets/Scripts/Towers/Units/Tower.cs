using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
//using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public abstract class Tower : MonoBehaviour
{
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button sellButton;
    [SerializeField] TextMeshProUGUI towerLevelUI;

    public int damage;
    public float attackSpeed;
    public float range;

    private float baseAttackSpeed;
    private float baseRange;

    public int towerCost;
    private int upgradeCost;
    private int towerLevel;

    public GameObject projectilePrefab;
    public Transform firingPoint;

    public LayerMask enemyMask;

    private float rotationSpeed = 400f;
    public Transform rotationPoint;

    protected Transform target;
    protected float timeUntilFire;

    // ── TÍNH NĂNG MỚI: Targeting Mode ───────────────────────
    public enum TargetingMode { First, Last, Strongest, Closest }
    public TargetingMode targetingMode = TargetingMode.First;

    // UI nút chuyển mode — gắn từ Inspector
    [Header("Targeting Mode UI")]
    [SerializeField] private Button targetingButton;     // nút bấm đổi mode
    [SerializeField] private TextMeshProUGUI targetingText; // text hiển thị mode

    private static readonly string[] ModeLabels = { "FIRST", "LAST", "STRONG", "CLOSE" };
    private static readonly Color[] ModeColors = {
        new Color(0.20f, 0.60f, 1.00f), // First  — xanh
        new Color(0.20f, 0.80f, 0.30f), // Last   — xanh lá
        new Color(1.00f, 0.40f, 0.10f), // Strong — cam
        new Color(0.80f, 0.20f, 0.80f), // Close  — tím
    };
    // ─────────────────────────────────────────────────────────

    public int GetTowerCost() => towerCost;
    public void SetTowerCost(int cost) => towerCost = cost;

    private void OnGUI()
    {
        towerLevelUI.text = towerLevel.ToString();
    }

    private void Start()
    {
        baseAttackSpeed = attackSpeed;
        baseRange = range;
        upgradeCost = towerCost;
        towerLevel = 1;
        timeUntilFire = 1f / attackSpeed;

        // csharp
        ComboManager.Instance?.RegisterTower(this);
        AchievementManager.Instance?.OnTowerBuilt();

        upgradeButton.onClick.AddListener(Upgrade);
        sellButton.onClick.AddListener(Sell);

        // ── Gắn nút targeting ────────────────────────────────
        if (targetingButton != null)
            targetingButton.onClick.AddListener(CycleTargetingMode);
        UpdateTargetingUI();
        // ─────────────────────────────────────────────────────
    }

    protected virtual void Update()
    {
        if (target == null)
        {
            FindTarget();
            return;
        }

        RotateTowardsTarget();

        if (!CheckTargetIsInRange())
        {
            target = null;
        }
        else
        {
            timeUntilFire += Time.deltaTime;
            if (timeUntilFire >= 1f / attackSpeed)
                Shoot();
        }
    }

    protected virtual void Shoot()
    {
        GameObject projectileObject = Instantiate(projectilePrefab, firingPoint.position, Quaternion.identity);
        Projectile projectileScript = projectileObject.GetComponent<Projectile>();
        projectileScript.SetTarget(target);
        projectileScript.SetDamage(damage);
        timeUntilFire = 0f;
    }

    // ── TÍNH NĂNG MỚI: FindTarget theo mode ─────────────────
    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            transform.position, range,
            (Vector2)transform.position, 0f, enemyMask
        );

        if (hits.Length == 0) return;

        // Lấy danh sách Enemy từ hits
        List<Enemy> enemies = hits
            .Select(h => h.transform.GetComponent<Enemy>())
            .Where(e => e != null)
            .ToList();

        if (enemies.Count == 0) return;

        Enemy chosen = null;

        switch (targetingMode)
        {
            case TargetingMode.First:
                // Enemy đi xa nhất trên đường (gần exit nhất)
                // Dùng distance từ điểm Start của path
                // Vì không access path trực tiếp → dùng enemy đã đi lâu nhất
                // (enemy có spawn time sớm nhất = index thấp nhất trong hits[0])
                chosen = enemies[0]; // mặc định hits[0] = enemy đầu tiên vào range
                break;

            case TargetingMode.Last:
                // Enemy vừa spawn — gần Start nhất
                chosen = enemies[enemies.Count - 1];
                break;

            case TargetingMode.Strongest:
                // Enemy có HP cao nhất
                chosen = enemies.OrderByDescending(e => e.health).First();
                break;

            case TargetingMode.Closest:
                // Enemy gần tower nhất
                chosen = enemies.OrderBy(e =>
                    Vector2.Distance(transform.position, e.transform.position)).First();
                break;
        }

        if (chosen != null)
        {
            target = chosen.transform;
            timeUntilFire = 1f / attackSpeed;
        }
    }

    // Bấm nút → chuyển mode
    public void CycleTargetingMode()
    {
        int next = ((int)targetingMode + 1) % 4;
        targetingMode = (TargetingMode)next;
        target = null; // reset target để FindTarget chạy lại với mode mới
        UpdateTargetingUI();
        Debug.Log($"[Tower] Mode: {targetingMode}");
    }

    private void UpdateTargetingUI()
    {
        if (targetingText == null) return;
        int idx = (int)targetingMode;
        targetingText.text = ModeLabels[idx];
        targetingText.color = ModeColors[idx];
    }
    // ─────────────────────────────────────────────────────────

    private void RotateTowardsTarget()
    {
        float angle = Mathf.Atan2(
            target.position.y - transform.position.y,
            target.position.x - transform.position.x
        ) * Mathf.Rad2Deg + 180f;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        rotationPoint.rotation = Quaternion.RotateTowards(
            rotationPoint.rotation, targetRotation, rotationSpeed * Time.deltaTime
        );
    }

    private bool CheckTargetIsInRange()
    {
        return Vector2.Distance(target.position, transform.position) <= range;
    }

    protected virtual void Upgrade()
    {
        if (upgradeCost > CurrencyManager.Instance.currency) return;
        CurrencyManager.Instance.SpendCurrency(upgradeCost);
        towerLevel += 1;
        upgradeCost *= 2;
        damage += 1;
        attackSpeed = upgradeAttackSpeed();
        range = upgradeRange();
        CloseUpgradeUI();
        Debug.Log("Cấp mới: " + towerLevel);
    }

    private void Sell()
    {
        if (GameManager.Instance.currentState != GameManager.GameState.Building) return;
        int sellValue = towerCost / 2;
        CurrencyManager.Instance.IncreaseCurrency(sellValue);
        // Đổi thành:
        Plot plotScript = GetComponentInParent<Plot>();
        if (plotScript != null)
        {
            plotScript.RemoveTower();
            GridDecorator.ShowDecorationAt(plotScript); // ← THÊM
        }
        Destroy(gameObject);
        UIManager.Instance.SetHoveringState(false);
        ComboManager.Instance?.UnregisterTower(this);
    }

    private float upgradeAttackSpeed() => baseAttackSpeed * Mathf.Pow(towerLevel, 0.5f);
    private float upgradeRange() => baseRange * Mathf.Pow(towerLevel, 0.2f);

    public void OpenUpgradeUI() => upgradeUI.SetActive(true);
    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
        UIManager.Instance.SetHoveringState(false);
    }
}
