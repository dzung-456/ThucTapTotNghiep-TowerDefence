using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// ShopBar — phiên bản sửa lỗi towerFactories[0] null
/// Thay thế hoàn toàn file ShopBar.cs cũ
public class ShopBar : MonoBehaviour
{
    [Header("=== KÉO VÀO INSPECTOR ===")]
    [SerializeField] private GameObject towerSlotPrefab;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private Button startWaveButton;

    [Header("Tên + giá — theo đúng thứ tự towerFactories trong BuildManager")]
    [SerializeField] private string[] towerNames = { "Thường", "Băng", "Lửa" };
    [SerializeField] private int[] towerCosts = { 20, 40, 60 };

    [Header("Tower Icons")]
    [SerializeField] private Sprite[] towerIcons;

    // Màu icon từng tower
    private readonly Color[] _colors = {
        new Color(0.23f, 0.43f, 0.07f), // xanh lá — Normal
        new Color(0.05f, 0.27f, 0.49f), // xanh dương — Ice
        new Color(0.44f, 0.17f, 0.07f), // đỏ cam — Fire
        new Color(0.30f, 0.10f, 0.45f), // tím — Poison
    };

    public static ShopBar Instance { get; private set; }

    private ShopSlotUI[] _slots;
    private int _selected = -1; // -1 = không có slot nào được chọn

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Chọn lại slot đầu tiên — gọi khi đóng UpgradeUI
    public void SelectFirstSlot()
    {
        if (_slots != null && _slots.Length > 0)
            SelectSlot(0);
    }

    // Bỏ chọn tất cả slot — gọi khi mở UpgradeUI tháp
    public void Deselect()
    {
        _selected = -1;
        BuildManager.Instance.SetSelectedTower(-1); // không chọn tower nào
        if (_slots == null) return;
        foreach (var slot in _slots)
            if (slot != null) slot.SetSelected(false);
    }

    private void Start()
    {
        // Đợi 1 frame để BuildManager.Instance chắc chắn đã Awake()
        StartCoroutine(InitAfterFrame());

        if (startWaveButton != null)
            startWaveButton.onClick.AddListener(OnStartWaveClicked);
    }

    private System.Collections.IEnumerator InitAfterFrame()
    {
        yield return null; // chờ 1 frame

        // Kiểm tra null trước khi làm gì
        if (slotContainer == null)
        {
            Debug.LogError("[ShopBar] slotContainer chưa kéo vào Inspector!");
            yield break;
        }
        if (towerSlotPrefab == null)
        {
            Debug.LogError("[ShopBar] towerSlotPrefab chưa kéo vào Inspector!");
            yield break;
        }
        if (BuildManager.Instance == null)
        {
            Debug.LogError("[ShopBar] BuildManager.Instance = null!");
            yield break;
        }
        if (BuildManager.Instance.towerFactories == null || BuildManager.Instance.towerFactories.Length == 0)
        {
            Debug.LogError("[ShopBar] BuildManager.towerFactories trống! Kéo các Factory vào Inspector của BuildManager.");
            yield break;
        }

        BuildSlots();
        SelectSlot(0);
    }

    private void Update()
    {
        // Nút Start Wave: chỉ bật khi đang Building
        if (startWaveButton != null && GameManager.Instance != null)
        {
            startWaveButton.interactable =
                GameManager.Instance.currentState == GameManager.GameState.Building;
        }

        // Làm mờ slot không đủ tiền
        if (_slots == null || CurrencyManager.Instance == null) return;
        int currency = CurrencyManager.Instance.currency;
        for (int i = 0; i < _slots.Length; i++)
            if (_slots[i] != null && i < towerCosts.Length)
                _slots[i].SetAffordable(currency >= towerCosts[i]);
    }

    private void BuildSlots()
    {
        // Xóa slot cũ
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);

        // ── SỬA LỖI CHÍNH ──
        // Đếm số factory KHÔNG NULL trong BuildManager
        int factoryCount = 0;
        foreach (var f in BuildManager.Instance.towerFactories)
            if (f != null) factoryCount++;

        // Số slot = min(tên, factory không null)
        int count = Mathf.Min(towerNames.Length, factoryCount);

        Debug.Log($"[ShopBar] Tạo {count} slot | towerNames={towerNames.Length} | factories không null={factoryCount}");

        _slots = new ShopSlotUI[count];

        // Lấy index factory thật (bỏ qua null)
        var validFactoryIndexes = new System.Collections.Generic.List<int>();
        for (int i = 0; i < BuildManager.Instance.towerFactories.Length; i++)
            if (BuildManager.Instance.towerFactories[i] != null)
                validFactoryIndexes.Add(i);

        for (int i = 0; i < count; i++)
        {
            int slotIndex = i;
            // Index factory thật tương ứng với slot này
            int factoryIndex = slotIndex < validFactoryIndexes.Count
                ? validFactoryIndexes[slotIndex]
                : slotIndex;

            GameObject go = Instantiate(towerSlotPrefab, slotContainer);
            ShopSlotUI ui = go.GetComponent<ShopSlotUI>();
            if (ui == null)
            {
                Debug.LogError($"[ShopBar] TowerSlotPrefab thiếu component ShopSlotUI!");
                continue;
            }

            Sprite accrurent = slotIndex < towerIcons.Length ? towerIcons[slotIndex] : null;
            string name = slotIndex < towerNames.Length ? towerNames[slotIndex] : "Tower";
            int cost = slotIndex < towerCosts.Length ? towerCosts[slotIndex] : 0;

            ui.Setup(name, cost, accrurent);


            // Capture factoryIndex đúng để dùng trong lambda
            int fi = factoryIndex;
            ui.GetButton().onClick.AddListener(() => SelectSlotByFactoryIndex(slotIndex, fi));

            _slots[slotIndex] = ui;
        }
    }

    private void SelectSlot(int slotIndex)
    {
        if (_slots == null || slotIndex >= _slots.Length) return;
        _selected = slotIndex;

        // Tìm factory index thật
        var validIndexes = new System.Collections.Generic.List<int>();
        for (int i = 0; i < BuildManager.Instance.towerFactories.Length; i++)
            if (BuildManager.Instance.towerFactories[i] != null)
                validIndexes.Add(i);

        int fi = slotIndex < validIndexes.Count ? validIndexes[slotIndex] : slotIndex;
        BuildManager.Instance.SetSelectedTower(fi);

        for (int i = 0; i < _slots.Length; i++)
            if (_slots[i] != null)
                _slots[i].SetSelected(i == slotIndex);
    }

    private void SelectSlotByFactoryIndex(int slotIndex, int factoryIndex)
    {
        _selected = slotIndex;
        BuildManager.Instance.SetSelectedTower(factoryIndex);

        for (int i = 0; i < _slots.Length; i++)
            if (_slots[i] != null)
                _slots[i].SetSelected(i == slotIndex);
    }

    private void OnStartWaveClicked()
    {
        if (GameManager.Instance.currentState == GameManager.GameState.Building)
            WaveManager.Instance.StartSpawningEnemies();
    }
}