using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOverHandled = false;
    public int playerHealth;
    [SerializeField] TextMeshProUGUI healthUI;
    [SerializeField] TextMeshProUGUI highScoreUI;
    [SerializeField] TextMeshProUGUI gameStateUI;

    public TextMeshProUGUI highScoreList;

    [SerializeField] private GameObject enterNamePanel;
    [SerializeField] private TMP_InputField playerNameInputField;

    public AStarPathfinding pathfinding;
    public Vector2Int startCell;
    public Vector2Int endCell;

    public GameObject startCellPrefab;
    public GameObject endCellPrefab;

    public WaveManager waveManager;

    [SerializeField] private GameObject gameOverPanel;
    public int highScore;

    public static GameManager Instance { get; private set; }

    public enum GameState { Building, Wave, GameOver }

    public GameState currentState;

    // ─── BẢNG ĐIỂM ĐẸP ───────────────────────────────────
    public void UpdateHighScoreText()
    {
        if (highScoreList == null) return;

        var scores = HighScoreManager.Instance.highScores;

        // Tiêu đề
        string header =
            "<size=120%><b><color=#FFD700>BẢNG XẾP HẠNG</color></b></size>\n" +
            "<color=#555555>────────────────────</color>\n";

        string body = "";

        if (scores == null || scores.Count == 0)
        {
            body = "<color=#888888><i>Chưa có kết quả nào</i></color>";
        }
        else
        {
            for (int i = 0; i < scores.Count; i++)
            {
                var entry = scores[i];

                // Màu + huy hiệu theo hạng
                string rankColor, rankLabel, nameColor, scoreColor;

                if (i == 0)
                {
                    rankColor = "#FFD700"; // vàng
                    rankLabel = "1ST";
                    nameColor = "#FFFFFF";
                    scoreColor = "#FFD700";
                }
                else if (i == 1)
                {
                    rankColor = "#C0C0C0"; // bạc
                    rankLabel = "2ND";
                    nameColor = "#DDDDDD";
                    scoreColor = "#C0C0C0";
                }
                else if (i == 2)
                {
                    rankColor = "#CD7F32"; // đồng
                    rankLabel = "3RD";
                    nameColor = "#CCBBAA";
                    scoreColor = "#CD7F32";
                }
                else
                {
                    rankColor = "#888888";
                    rankLabel = $"{i + 1}TH";
                    nameColor = "#AAAAAA";
                    scoreColor = "#AAAAAA";
                }

                body +=
                    $"<color={rankColor}><b>{rankLabel}</b></color>  " +
                    $"<color={nameColor}>{entry.playerName}</color>" +
                    $"<color=#555555>  •  </color>" +
                    $"<color={scoreColor}><b>{entry.score}</b></color>\n";
            }
        }

        string footer = "<color=#555555>────────────────────</color>";

        highScoreList.text = header + body + footer;

        // Đảm bảo text luôn nằm trên cùng trong panel
        highScoreList.alignment = TextAlignmentOptions.Top;
        highScoreList.overflowMode = TextOverflowModes.Overflow;
    }

    private void Update()
    {
        if (currentState == GameState.GameOver && !gameOverHandled)
        {
            gameOverHandled = true;
            GameOver();
        }
    }

    private void ShowGameOverPanel()
    {
        UpdateHighScoreText();
        gameOverPanel.SetActive(true);
    }

    private void HideGameOverPanel()
    {
        gameOverPanel.SetActive(false);
    }

    public List<Vector2Int> GetPath()
    {
        return pathfinding.FindPath(startCell, endCell);
    }

    private void GameOver()
    {
        highScore = CurrencyManager.Instance.totalCurrencyEarned;
        if (highScoreUI != null) highScoreUI.text = highScore.ToString();

        if (HighScoreManager.Instance.IsHighScore(highScore))
            ShowEnterNamePanel();
        else
            ShowGameOverPanel();
    }

    public void OnNameEnteredButtonClick()
    {
        string playerName = playerNameInputField.text;
        if (!string.IsNullOrEmpty(playerName))
        {
            HighScoreManager.Instance.AddHighScore(playerName, highScore);
            HideEnterNamePanel();
            ShowGameOverPanel();
        }
        else
        {
            Debug.LogWarning("[GameManager] Tên không được để trống!");
        }
    }

    public void OnSkipNameButtonClick()
    {
        HideEnterNamePanel();
        ShowGameOverPanel();
    }

    private void ShowEnterNamePanel()
    {
        enterNamePanel.SetActive(true);
    }

    private void HideEnterNamePanel()
    {
        enterNamePanel.SetActive(false);
    }

    public void OnRestartButtonClick()
    {
        Time.timeScale = 1f;
        HideGameOverPanel();
        HideEnterNamePanel();
        gameOverHandled = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnExitButtonClick()
    {
        Time.timeScale = 1f;
        HideEnterNamePanel();
        HideGameOverPanel();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnGUI()
    {
        if (healthUI != null) healthUI.text = playerHealth.ToString();
        HUDManager.Instance?.SetHealth(playerHealth);
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ChangePlayerHealth(int penalty)
    {
        playerHealth = playerHealth - penalty;
        HUDManager.Instance?.SetHealth(playerHealth);

        if (WaveManager.Instance != null)
            WaveManager.Instance.tookDamageThisWave = true;

        if (playerHealth <= 0)
            GameManager.Instance.currentState = GameState.GameOver;
    }

    private void Start()
    {
        PlaceStartAndEndCellPrefabs();
        WaveManager.Instance.StartCountdown(WaveManager.Instance.timeBetweenWaves);
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;
        if (gameStateUI != null) gameStateUI.text = newState.ToString();
        HUDManager.Instance?.SetGameState(newState.ToString());
    }

    private void PlaceStartAndEndCellPrefabs()
    {
        GridManager gridManager = GridManager.Instance;
        startCell = new Vector2Int(0, Random.Range(0, gridManager.columns));
        Vector3 startCellPosition = gridManager.GetWorldPosition(startCell.x, startCell.y);
        endCell = new Vector2Int(gridManager.rows - 1, Random.Range(0, gridManager.columns));
        Vector3 endCellPosition = gridManager.GetWorldPosition(endCell.x, endCell.y);
        Instantiate(startCellPrefab, startCellPosition, Quaternion.identity);
        Instantiate(endCellPrefab, endCellPosition, Quaternion.identity);
    }
}
