using UnityEngine;
using TMPro;

/// Gắn script này vào object chứa TextMeshPro highScoreList
/// Tự động căn vị trí đúng khi panel hiện ra
[RequireComponent(typeof(TextMeshProUGUI))]
public class HighScoreUI : MonoBehaviour
{
    private RectTransform _rect;
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _text = GetComponent<TextMeshProUGUI>();
        FixLayout();
    }

    private void OnEnable()
    {
        // Mỗi lần panel hiện ra → căn lại vị trí
        FixLayout();
    }

    private void FixLayout()
    {
        if (_rect == null) return;

        // Stretch full trong panel cha
        _rect.anchorMin = new Vector2(0f, 0f);
        _rect.anchorMax = new Vector2(1f, 1f);
        _rect.pivot = new Vector2(0.5f, 1f); // pivot trên cùng
        _rect.offsetMin = new Vector2(20f, 10f);  // padding trái/dưới
        _rect.offsetMax = new Vector2(-20f, -10f); // padding phải/trên

        // Text căn trên
        if (_text != null)
        {
            _text.alignment = TextAlignmentOptions.Top;
            _text.overflowMode = TextOverflowModes.Overflow;
            _text.enableWordWrapping = true;
        }
    }
}