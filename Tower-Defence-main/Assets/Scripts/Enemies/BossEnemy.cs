using System.Collections;
using UnityEngine;

/// <summary>
/// BossEnemy — kế thừa Enemy, chỉ xuất hiện ở wave chia hết cho 5
/// 
/// Chỉ số so với enemy thường (lấy từ Inspector):
///   health  x5  — máu rất nhiều
///   reward  x10 — tiền thưởng lớn
///   penalty x2  — mất nhiều máu nếu qua được
///   scale   x2  — to gấp đôi nhìn thấy ngay
/// 
/// Hiệu ứng riêng:
///   - Màu tím đậm thay vì trắng
///   - Blink vàng khi bị thương (thay vì đỏ)
///   - Không bị slow (miễn nhiễm với IceTower)
///   - Flash cảnh báo trước khi xuất hiện
/// </summary>
public class BossEnemy : Enemy
{
    [Header("Boss Multipliers — áp dụng đè lên giá trị Inspector")]
    [SerializeField] private int healthMultiplier = 5;
    [SerializeField] private int rewardMultiplier = 10;
    [SerializeField] private int penaltyMultiplier = 2;
    [SerializeField] private float sizeMultiplier = 2f;

    [Header("Boss Visual")]
    [SerializeField] private Color bossColor = new Color(0.55f, 0.1f, 0.75f, 1f); // tím đậm
    [SerializeField] private Color bossBlinkColor = new Color(1f, 0.85f, 0f, 1f);      // vàng khi bị thương

    // -------------------------------------------------------
    // Start — nhân chỉ số và đổi hình dạng
    // -------------------------------------------------------
    protected override void Start()
    {
        // Chạy Start() của Enemy trước (random speed, gán spriteRenderer)
        base.Start();

        // Nhân chỉ số
        health *= healthMultiplier;
        reward *= rewardMultiplier;
        penalty *= penaltyMultiplier;

        // To x2
        transform.localScale *= sizeMultiplier;

        // Đổi màu thành tím để phân biệt với enemy thường
        if (spriteRenderer != null)
            spriteRenderer.color = bossColor;

        Debug.Log($"[Boss] Xuất hiện tại Wave {WaveManager.Instance.CurrentWave} | " +
                  $"HP: {health} | Thưởng: {reward} xu | Phạt: {penalty} máu");
    }

    // -------------------------------------------------------
    // TakeDamage — override để dùng màu blink vàng thay đỏ
    // -------------------------------------------------------
    public new void TakeDamage(int damage)
    {
        Debug.Log($"[Boss] Nhận {damage} sát thương. HP còn lại: {health - damage}");
        health -= damage;
        StartCoroutine(BossDamageBlink());

        if (health <= 0)
        {
            WaveManager.onEnemyDestroy.Invoke();
            CurrencyManager.Instance.IncreaseCurrency(reward);
            Debug.Log($"[Boss] Đã bị tiêu diệt! Thưởng {reward} xu.");
            Destroy(gameObject);
        }
    }

    // -------------------------------------------------------
    // ApplySlow — Boss miễn nhiễm với IceTower
    // -------------------------------------------------------
    public new void ApplySlow(float slowAmount)
    {
        // Boss không bị làm chậm — bỏ qua
        Debug.Log("[Boss] Miễn nhiễm với Ice Tower!");
        StartCoroutine(ImmuneBlink()); // flash màu xanh nhạt rồi trở về tím
    }

    // -------------------------------------------------------
    // Blink vàng khi bị thương (thay vì đỏ của Enemy thường)
    // -------------------------------------------------------
    private IEnumerator BossDamageBlink()
    {
        Color original = spriteRenderer != null ? spriteRenderer.color : bossColor;
        if (spriteRenderer != null) spriteRenderer.color = bossBlinkColor;
        yield return new WaitForSeconds(0.12f);
        if (spriteRenderer != null) spriteRenderer.color = bossColor; // về màu tím
    }

    // -------------------------------------------------------
    // Flash xanh nhạt khi Ice Tower bắn trúng (miễn nhiễm)
    // -------------------------------------------------------
    private IEnumerator ImmuneBlink()
    {
        if (spriteRenderer != null) spriteRenderer.color = new Color(0.7f, 0.9f, 1f, 1f);
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null) spriteRenderer.color = bossColor;
    }
}
