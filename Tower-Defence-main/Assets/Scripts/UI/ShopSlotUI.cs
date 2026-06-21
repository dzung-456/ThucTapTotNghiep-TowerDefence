using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gắn vào Prefab "TowerSlotPrefab"
// Cấu trúc prefab:
//   [Button] TowerSlotPrefab  (52x52, Outline component)
//     ├── SlotBg   (Image, bo góc 8px)
//     ├── IconBg   (Image, 28x28, bo góc 6px)  ← màu accent
//     ├── NameText (TMP, 9px, trắng, căn giữa)
//     └── CostText (TMP, 9px, vàng #F1C40F)
public class ShopSlotUI : MonoBehaviour
{
    [SerializeField] private Button slotButton;
    [SerializeField] private Image slotBg;
    [SerializeField] private Image iconBg;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private CanvasGroup canvasGroup; // để làm mờ khi không đủ tiền

    private static readonly Color BgNormal = new Color(1f, 1f, 1f, 0.06f);
    private static readonly Color BgSelected = new Color(0.95f, 0.61f, 0.07f, 0.18f);
    private static readonly Color OutNormal = new Color(1f, 1f, 1f, 0.14f);
    private static readonly Color OutSelected = new Color(0.95f, 0.61f, 0.07f, 1f);

    public void Setup(string tName, int cost, Sprite accent)
    {
        if (nameText != null) nameText.text = tName;
        if (costText != null) costText.text = cost.ToString();
        // Trong Setup() của ShopSlotUI:
        if (iconBg != null) iconBg.sprite = accent;
        SetSelected(false);
        SetAffordable(true);
    }

    public Button GetButton() => slotButton;

    public void SetSelected(bool selected)
    {
        if (slotBg != null) slotBg.color = selected ? BgSelected : BgNormal;
        Outline outline = GetComponent<Outline>();
        if (outline != null)
        {
            outline.effectColor = selected ? OutSelected : OutNormal;
            outline.effectDistance = new Vector2(selected ? 1.5f : 1f, selected ? -1.5f : -1f);
        }
    }

    // Làm mờ slot nếu không đủ vàng mua
    public void SetAffordable(bool affordable)
    {
        if (canvasGroup != null)
            canvasGroup.alpha = affordable ? 1f : 0.45f;
    }
}