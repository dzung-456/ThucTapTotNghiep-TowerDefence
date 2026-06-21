using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// GridDecorator — Thêm cây cối và trang trí vào các ô xanh trống
///
/// Gắn vào: GridManager GameObject (cùng chỗ với GridManager.cs)
///
/// Hoạt động:
///   - Sau khi grid tạo xong → scan toàn bộ ô
///   - Random đặt decoration sprite lên ~30% ô trống
///   - Khi tower được xây → decoration ẩn đi
///   - Khi tower bị bán → decoration hiện lại
///   - Các ô trên đường đi enemy (path) → không đặt decoration
///
/// Sprite dùng từ Assets có sẵn:
///   Assets/Sprites/atribute/fruit-tree.png
///   Assets/Sprites/atribute/beech.png
///   Assets/Sprites/assets/world_24x24/ (2000+ sprites)
/// </summary>
public class GridDecorator : MonoBehaviour
{
    [Header("=== KÉO SPRITE VÀO INSPECTOR ===")]
    [Tooltip("Kéo sprite cây, bụi, đá... vào đây. Dùng: fruit-tree.png, beech.png, world_24x24 sprites")]
    [SerializeField] private Sprite[] decorationSprites;

    [Header("Tỉ lệ ô có decoration (0.0 - 1.0)")]
    [SerializeField] [Range(0f, 1f)] private float decorationDensity = 0.30f;

    [Header("Scale của decoration so với ô grid")]
    [SerializeField] private float decorationScale = 0.6f;

    [Header("Màu overlay (để trắng = giữ màu gốc sprite)")]
    [SerializeField] private Color decorationColor = new Color(1f, 1f, 1f, 0.85f);

    [Header("Sorting Layer — đặt cao hơn ground, thấp hơn tower")]
    [SerializeField] private int sortingOrder = 1;

    // Map: Plot → decoration GameObject tương ứng
    private Dictionary<Plot, GameObject> _decorations = new Dictionary<Plot, GameObject>();

    // Ô nào nằm trên path → không đặt decoration
    private HashSet<Vector2Int> _pathCells = new HashSet<Vector2Int>();

    private void Start()
    {
        // Đợi GridManager và GameManager khởi tạo xong
        StartCoroutine(InitAfterDelay());
    }

    private IEnumerator InitAfterDelay()
    {
        // Chờ 2 frame để đảm bảo GridManager, GameManager, Pathfinding đã chạy
        yield return null;
        yield return null;

        if (decorationSprites == null || decorationSprites.Length == 0)
        {
            Debug.LogWarning("[GridDecorator] Chưa kéo sprite vào Inspector! Vào GridDecorator → Decoration Sprites.");
            yield break;
        }

        // Lấy path từ A* để biết ô nào là đường đi
        CollectPathCells();

        // Đặt decoration lên grid
        PlaceDecorations();

        Debug.Log($"[GridDecorator] Đã đặt {_decorations.Count} decoration trên grid.");
    }

    /// Lấy danh sách ô path từ GameManager/Pathfinding
    private void CollectPathCells()
    {
        _pathCells.Clear();

        if (GameManager.Instance == null) return;

        try
        {
            List<Vector2Int> path = GameManager.Instance.GetPath();
            if (path != null)
            {
                foreach (var cell in path)
                    _pathCells.Add(cell);
            }
        }
        catch
        {
            // Path chưa tạo xong — bỏ qua, decoration sẽ xuất hiện trên path
            // nhưng không ảnh hưởng gameplay vì chỉ là visual
        }
    }

    /// Scan toàn bộ grid và đặt decoration ngẫu nhiên
    private void PlaceDecorations()
    {
        GridManager gm = GridManager.Instance;
        if (gm == null) return;

        for (int row = 0; row < gm.rows; row++)
        {
            for (int col = 0; col < gm.columns; col++)
            {
                // Bỏ qua ô trên đường đi
                Vector2Int gridPos = new Vector2Int(row, col);
                if (_pathCells.Contains(gridPos)) continue;

                // Bỏ qua ô Start/End (viền ngoài)
                if (IsEdgeCell(row, col, gm)) continue;

                // Random theo density
                if (Random.value > decorationDensity) continue;

                Plot plot = gm.GetPlotAtGridPosition(gridPos);
                if (plot == null) continue;

                // Tạo decoration
                GameObject deco = CreateDecoration(plot.transform.position, gridPos);
                if (deco != null)
                    _decorations[plot] = deco;
            }
        }
    }

    private bool IsEdgeCell(int row, int col, GridManager gm)
    {
        // Bỏ qua hàng đầu và cuối (thường là nơi enemy spawn/exit)
        return row == 0 || row == gm.rows - 1;
    }

    private GameObject CreateDecoration(Vector3 worldPos, Vector2Int gridPos)
    {
        // Chọn sprite ngẫu nhiên
        Sprite sprite = decorationSprites[Random.Range(0, decorationSprites.Length)];
        if (sprite == null) return null;

        // Tạo GameObject
        GameObject obj = new GameObject($"Deco_{gridPos.x}_{gridPos.y}");
        obj.transform.SetParent(transform); // con của GridManager
        obj.transform.position = worldPos;

        // Thêm SpriteRenderer
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = decorationColor;
        sr.sortingOrder = sortingOrder;

        // Scale theo cellSize của grid
        float cellSize = GridManager.Instance.cellSize;
        float targetSize = cellSize * decorationScale;
        if (sprite.bounds.size.x > 0)
        {
            float scaleFactor = targetSize / sprite.bounds.size.x;
            obj.transform.localScale = Vector3.one * scaleFactor;
        }

        // Offset nhẹ để tự nhiên hơn (không thẳng hàng hoàn toàn)
        float offsetX = Random.Range(-0.1f, 0.1f) * cellSize;
        float offsetY = Random.Range(-0.05f, 0.1f) * cellSize;
        obj.transform.position += new Vector3(offsetX, offsetY, 0f);

        return obj;
    }

    // ── PUBLIC API cho Plot.cs gọi ────────────────────────

    /// Ẩn decoration khi tower được xây lên ô đó
    public static void HideDecorationAt(Plot plot)
    {
        if (Instance == null) return;
        if (Instance._decorations.TryGetValue(plot, out GameObject deco))
        {
            if (deco != null) deco.SetActive(false);
        }
    }

    /// Hiện lại decoration khi tower bị bán/phá
    public static void ShowDecorationAt(Plot plot)
    {
        if (Instance == null) return;
        if (Instance._decorations.TryGetValue(plot, out GameObject deco))
        {
            if (deco != null) deco.SetActive(true);
        }
    }

    // Singleton
    public static GridDecorator Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this);
    }
}
