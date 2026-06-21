using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ComboManager — Phát hiện 2 combo khi tower đặt gần nhau
///
/// COMBO 1: Ice + Fire = CRYO-BLAST
///   → Enemy bị slow (Ice) rồi bị Fire bắn → nhận +60% damage
///
/// COMBO 2: Ice + Poison = TOXIC FROST
///   → Poison DoT tick nhanh gấp đôi khi enemy đang bị slow
///
/// Gắn vào GameObject "ComboManager" trong Managers
/// Tự động scan towers mỗi khi có tower mới xây (gọi từ BuildManager)
/// </summary>
public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance { get; private set; }

    [Header("Khoảng cách tối đa để kích hoạt combo (Unity units)")]
    [SerializeField] private float comboRange = 3.5f;

    // Danh sách các cặp combo đang active
    private List<ComboLink> _activeLinks = new List<ComboLink>();

    // Track tất cả tower trong scene
    private List<Tower> _allTowers = new List<Tower>();

    public enum ComboType { None, CryoBlast, ToxicFrost }

    [System.Serializable]
    public class ComboLink
    {
        public Tower towerA;
        public Tower towerB;
        public ComboType type;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ── Gọi từ BuildManager sau khi đặt tower ─────────────
    public void RegisterTower(Tower tower)
    {
        if (!_allTowers.Contains(tower))
            _allTowers.Add(tower);

        RescanCombos();
    }

    public void UnregisterTower(Tower tower)
    {
        _allTowers.Remove(tower);
        RescanCombos();
    }

    // ── Quét lại toàn bộ combo ────────────────────────────
    private void RescanCombos()
    {
        _activeLinks.Clear();

        for (int i = 0; i < _allTowers.Count; i++)
        {
            for (int j = i + 1; j < _allTowers.Count; j++)
            {
                Tower a = _allTowers[i];
                Tower b = _allTowers[j];
                if (a == null || b == null) continue;

                float dist = Vector2.Distance(a.transform.position, b.transform.position);
                if (dist > comboRange) continue;

                ComboType combo = DetectCombo(a, b);
                if (combo != ComboType.None)
                {
                    _activeLinks.Add(new ComboLink { towerA = a, towerB = b, type = combo });
                    Debug.Log($"[Combo] {combo} active: {a.GetType().Name} + {b.GetType().Name}");
                }
            }
        }
    }

    private ComboType DetectCombo(Tower a, Tower b)
    {
        bool aIsIce = a is IceTower;
        bool bIsIce = b is IceTower;
        bool aIsFire = a is FireTower;
        bool bIsFire = b is FireTower;
        bool aIsPoison = a is PoisonTower;
        bool bIsPoison = b is PoisonTower;

        // Ice + Fire = CryoBlast
        if ((aIsIce && bIsFire) || (aIsFire && bIsIce))
            return ComboType.CryoBlast;

        // Ice + Poison = ToxicFrost
        if ((aIsIce && bIsPoison) || (aIsPoison && bIsIce))
            return ComboType.ToxicFrost;

        return ComboType.None;
    }

    // ── API cho các Tower gọi khi bắn ────────────────────

    /// FireTower gọi khi chuẩn bị gây damage
    /// Trả về damage thực tế sau bonus combo
    public int GetFireDamage(int baseDamage, Enemy target)
    {
        // Kiểm tra có CryoBlast không
        foreach (var link in _activeLinks)
        {
            if (link.type != ComboType.CryoBlast) continue;

            // Kiểm tra target đang bị slow (màu xanh nhạt = đang chịu Ice)
            if (target == null) continue;

            // Dùng public property isSlowed từ Enemy
            if (target.IsSlowed)
            {
                int bonus = Mathf.RoundToInt(baseDamage * 0.6f);
                Debug.Log($"[Combo] CryoBlast! +{bonus} damage (x1.6)");
                ShowComboEffect(target.transform.position, "❄🔥 CRYO!");
                return baseDamage + bonus;
            }
        }
        return baseDamage;
    }

    /// PoisonTower gọi khi apply poison
    /// Trả về tickInterval thực tế (giảm nếu ToxicFrost active)
    public float GetPoisonTickInterval(float baseInterval, Enemy target)
    {
        foreach (var link in _activeLinks)
        {
            if (link.type != ComboType.ToxicFrost) continue;

            if (target != null && target.IsSlowed)
            {
                float newInterval = baseInterval * 0.5f; // tick nhanh gấp đôi
                Debug.Log($"[Combo] ToxicFrost! Tick interval: {baseInterval} → {newInterval}");
                ShowComboEffect(target.transform.position, "❄☠️ TOXIC!");
                return newInterval;
            }
        }
        return baseInterval;
    }

    // ── Hiệu ứng chữ combo nổi lên ────────────────────────
    private void ShowComboEffect(Vector3 pos, string text)
    {
        // Dùng DamagePopupManager nếu có, text đặc biệt
        // (DamagePopup hiện chỉ show số — mở rộng sau nếu cần)
        Debug.Log($"[Combo Effect] {text} tại {pos}");
    }

    public List<ComboLink> GetActiveLinks() => _activeLinks;
    public float ComboDetectionRange => comboRange;
}
