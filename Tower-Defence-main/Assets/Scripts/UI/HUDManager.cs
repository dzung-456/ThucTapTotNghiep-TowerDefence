using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// HUDManager — thêm tính năng tăng tốc game x1/x2/x3
/// Thay thế HUDManager.cs cũ
/// </summary>
public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("=== KÉO VÀO INSPECTOR ===")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private TextMeshProUGUI enemiesLeftText;
    [SerializeField] private TextMeshProUGUI gameStateText;

    [Header("Health chip background")]
    [SerializeField] private Image healthChipBg;

    // ── TÍNH NĂNG MỚI: Nút tăng tốc ─────────────────────────
    [Header("Speed Button — kéo Button và Text vào")]
    [SerializeField] private Button speedButton;     // nút bấm
    [SerializeField] private TextMeshProUGUI speedText;  // text hiển thị "x1"
    [SerializeField] private Image speedButtonBg;   // background nút (để đổi màu)

    private int _speedIndex = 0;
    private float[] _speeds = { 1f, 2f, 3f };
    private string[] _labels = { "▶  x1", "▶▶ x2", "▶▶▶ x3" };
    private Color[] _colors = {
        new Color(0.15f, 0.15f, 0.15f, 0.7f),  // x1 — xám tối
        new Color(0.08f, 0.35f, 0.60f, 0.85f), // x2 — xanh
        new Color(0.55f, 0.15f, 0.05f, 0.90f), // x3 — đỏ cam
    };
    // ─────────────────────────────────────────────────────────

    private static readonly Color HealthNormal = new Color(0.9f, 0.1f, 0.1f, 0.25f);
    private static readonly Color HealthDanger = new Color(0.9f, 0.05f, 0.05f, 0.80f);

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Gắn sự kiện nút tăng tốc
        if (speedButton != null)
            speedButton.onClick.AddListener(CycleSpeed);

        // Đặt về x1 mặc định khi bắt đầu
        ApplySpeed(0);
    }

    // ── TÍNH NĂNG MỚI: Cycle speed ───────────────────────────
    public void CycleSpeed()
    {
        _speedIndex = (_speedIndex + 1) % _speeds.Length;
        ApplySpeed(_speedIndex);
    }

    private void ApplySpeed(int index)
    {
        Time.timeScale = _speeds[index];

        if (speedText != null)
            speedText.text = _labels[index];

        if (speedButtonBg != null)
            speedButtonBg.color = _colors[index];
    }

    /// <summary>
    /// Gọi từ PauseManager khi pause — lưu tốc độ, set về 0
    /// </summary>
    public void OnPause()
    {
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Gọi từ PauseManager khi resume — restore tốc độ cũ
    /// </summary>
    public void OnResume()
    {
        Time.timeScale = _speeds[_speedIndex];
    }

    /// <summary>
    /// Gọi từ GameManager khi Game Over — reset về x1
    /// </summary>
    public void ResetSpeed()
    {
        _speedIndex = 0;
        ApplySpeed(0);
    }
    // ─────────────────────────────────────────────────────────

    public void SetHealth(int value)
    {
        if (healthText != null)
            healthText.text = value.ToString();
        if (healthChipBg != null)
            healthChipBg.color = value <= 3 ? HealthDanger : HealthNormal;
    }

    public void SetCurrency(int value)
    {
        if (currencyText != null)
            currencyText.text = value.ToString();
    }

    public void SetWave(int value)
    {
        if (waveText != null)
            waveText.text = "Đợt " + value;
    }

    public void SetCountdown(float value)
    {
        if (countdownText != null)
            countdownText.text = Mathf.CeilToInt(value).ToString() + "s";
    }

    public void SetEnemiesLeft(int value)
    {
        if (enemiesLeftText != null)
            enemiesLeftText.text = "Địch: " + value;
    }

    public void SetGameState(string stateName)
    {
        if (gameStateText == null) return;
        switch (stateName)
        {
            case "Building": gameStateText.text = "Đang xây tháp"; break;
            case "Wave": gameStateText.text = "Đợt tấn công!"; break;
            case "GameOver":
                gameStateText.text = "Thất thủ!";
                ResetSpeed(); // reset tốc độ khi game over
                break;
            default: gameStateText.text = stateName; break;
        }
    }
}
