using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// DamagePopup — gắn vào Prefab "DamagePopupPrefab"
/// Prefab cấu trúc: GameObject (Canvas WorldSpace) → TextMeshPro
/// </summary>
public class DamagePopup : MonoBehaviour
{
    private TextMeshPro _tmp;
    private float _elapsed;

    // Cài đặt animation
    private const float Duration = 0.9f;
    private const float RiseSpeed = 1.8f;
    private const float FadeStart = 0.5f; // bắt đầu mờ sau 50% thời gian

    public void Setup(int damage)
    {
        _tmp = GetComponent<TextMeshPro>();
        _elapsed = 0f;

        // Màu theo mức damage — dựa trên Enemy.health thường ~10-30
        if (damage >= 20)
        {
            // Damage rất cao (critical / boss) — vàng, to hơn
            _tmp.text = damage.ToString() + "!";
            _tmp.color = new Color(1f, 0.85f, 0f, 1f);
            _tmp.fontSize = 5f;
            transform.localScale = Vector3.one * 1.4f;
        }
        else if (damage >= 10)
        {
            // Damage cao — cam
            _tmp.text = damage.ToString();
            _tmp.color = new Color(1f, 0.5f, 0.1f, 1f);
            _tmp.fontSize = 4f;
            transform.localScale = Vector3.one * 1.1f;
        }
        else
        {
            // Damage thường — trắng
            _tmp.text = damage.ToString();
            _tmp.color = new Color(1f, 1f, 1f, 1f);
            _tmp.fontSize = 3.5f;
            transform.localScale = Vector3.one;
        }

        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Vector3 startPos = transform.position;
        Color startColor = _tmp.color;

        while (_elapsed < Duration)
        {
            _elapsed += Time.deltaTime;
            float t = _elapsed / Duration;

            // Bay lên
            transform.position = startPos + Vector3.up * (RiseSpeed * t);

            // Mờ dần ở nửa sau
            if (t > FadeStart)
            {
                float fadeT = (t - FadeStart) / (1f - FadeStart);
                Color c = startColor;
                c.a = 1f - fadeT;
                _tmp.color = c;
            }

            yield return null;
        }

        // Trả về pool
        DamagePopupManager.Instance.ReturnToPool(gameObject);
    }
}
