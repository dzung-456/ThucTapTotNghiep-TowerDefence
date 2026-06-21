using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// PauseManager — Quản lý Pause Menu
/// Gắn vào GameObject "PauseManager" trong Managers
///
/// Khi bấm nút ≡ trên HUDBar:
///   → PausePanel hiện ra, game dừng (Time.timeScale = 0)
///   → Có 4 nút: Tiếp tục / Chơi lại / Thoát / Âm thanh
/// </summary>
public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [Header("=== KÉO VÀO INSPECTOR ===")]
    [SerializeField] private GameObject pausePanel;       // panel tối full màn hình
    [SerializeField] private GameObject pauseCard;        // card trắng giữa màn hình

    [Header("Các nút trong Pause Menu")]
    [SerializeField] private Button resumeButton;         // Tiếp tục
    [SerializeField] private Button restartButton;        // Chơi lại
    [SerializeField] private Button exitButton;           // Thoát game
    [SerializeField] private Button soundToggleButton;    // Bật/tắt âm thanh
    [SerializeField] private TextMeshProUGUI soundButtonText; // text của nút âm thanh

    [Header("Hiển thị thông tin trong Pause")]
    [SerializeField] private TextMeshProUGUI waveInfoText;     // "Đang ở Đợt 7"
    [SerializeField] private TextMeshProUGUI healthInfoText;   // "Máu còn: 15"
    [SerializeField] private TextMeshProUGUI goldInfoText;     // "Vàng: 120"

    private bool _isPaused = false;
    private bool _soundOn = true;
    private float _savedTimeScale = 1f; // lưu tốc độ trước khi pause

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Ẩn panel khi start
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Start()
    {
        // Gắn sự kiện các nút
        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (restartButton != null) restartButton.onClick.AddListener(Restart);
        if (exitButton != null) exitButton.onClick.AddListener(Exit);
        if (soundToggleButton != null) soundToggleButton.onClick.AddListener(ToggleSound);
    }

    private void Update()
    {
        // Phím ESC cũng toggle pause
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    // ── API gọi từ nút ≡ trên HUDBar ──────────────────────
    public void TogglePause()
    {
        if (_isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (GameManager.Instance.currentState == GameManager.GameState.GameOver)
            return; // không pause khi game over

        _isPaused = true;

        // Lưu tốc độ hiện tại rồi dừng game
        _savedTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Cập nhật thông tin hiển thị trong pause panel
        UpdatePauseInfo();

        // Hiện panel với animation
        if (pausePanel != null) pausePanel.SetActive(true);

        Debug.Log("[Pause] Game đã dừng");
    }

    public void Resume()
    {
        _isPaused = false;

        // Restore tốc độ cũ (có thể là x1, x2, x3)
        Time.timeScale = _savedTimeScale;

        if (pausePanel != null) pausePanel.SetActive(false);

        Debug.Log("[Pause] Game tiếp tục");
    }

    private void Restart()
    {
        Time.timeScale = 1f; // reset về x1 trước khi load lại
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void Exit()
    {
        Time.timeScale = 1f;
        Application.Quit();
        // Trong Editor: dừng play mode
#if UNITY_EDITOR
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
#endif
    }

    private void ToggleSound()
    {
        _soundOn = !_soundOn;
        AudioListener.pause = !_soundOn;

        if (soundButtonText != null)
            soundButtonText.text = _soundOn ? "🔊 Âm thanh: BẬT" : "🔇 Âm thanh: TẮT";
    }

    // Cập nhật thông tin wave/máu/vàng khi mở pause
    private void UpdatePauseInfo()
    {
        if (waveInfoText != null && WaveManager.Instance != null)
            waveInfoText.text = "Đang ở Đợt " + WaveManager.Instance.CurrentWave;

        if (healthInfoText != null && GameManager.Instance != null)
            healthInfoText.text = "Máu còn: " + GameManager.Instance.playerHealth;

        if (goldInfoText != null && CurrencyManager.Instance != null)
            goldInfoText.text = "Vàng: " + CurrencyManager.Instance.currency;
    }

    public bool IsPaused => _isPaused;
}