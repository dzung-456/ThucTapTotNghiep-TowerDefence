using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ArmoredEnemy — kế thừa Enemy
/// Giảm 50% damage từ Normal/Ice/Poison tower
/// Chỉ FireTower (isFireDamage=true) gây full damage
/// Màu xám đậm để nhận biết
/// </summary>
public class ArmoredEnemy : Enemy
{
    [Header("Armor Settings")]
    [SerializeField] private float armorReduction = 0.5f; // giảm 50% damage
    [SerializeField] private Color armorColor = new Color(0.45f, 0.45f, 0.50f, 1f); // xám thép

    protected override void Start()
    {
        base.Start();

        // Đổi màu thành xám thép
        if (spriteRenderer != null)
            spriteRenderer.color = armorColor;

        Debug.Log($"[ArmoredEnemy] Spawn — HP: {health} | Giảm damage: {armorReduction * 100}%");
    }

    /// <summary>
    /// Override TakeDamage — áp giáp trước khi nhận
    /// Gọi base.TakeDamage với damage đã giảm
    /// </summary>
    public new void TakeDamage(int damage)
    {
        // Áp giáp: giảm 50% damage
        int reducedDamage = Mathf.Max(1, Mathf.RoundToInt(damage * armorReduction));
        Debug.Log($"[ArmoredEnemy] Nhận {damage} → sau giáp: {reducedDamage}");
        base.TakeDamage(reducedDamage);
    }

    /// <summary>
    /// TakeFireDamage — FireTower gọi hàm này thay vì TakeDamage
    /// Gây full damage, bỏ qua giáp
    /// </summary>
    public void TakeFireDamage(int damage)
    {
        Debug.Log($"[ArmoredEnemy] Hỏa công! Full damage: {damage}");

        // Flash cam khi bị lửa gây full damage
        StartCoroutine(FireHitEffect());

        // Gọi thẳng base — không qua giáp
        base.TakeDamage(damage);
    }

    private IEnumerator FireHitEffect()
    {
        if (spriteRenderer == null) yield break;
        spriteRenderer.color = new Color(1f, 0.4f, 0.05f, 1f); // cam lửa
        yield return new WaitForSeconds(0.12f);
        // Về màu xám nếu chưa chết
        if (spriteRenderer != null)
            spriteRenderer.color = armorColor;
    }

    /// <summary>
    /// Ice slow vẫn hoạt động bình thường — giáp không chặn slow
    /// </summary>
    public new void ApplySlow(float slowAmount)
    {
        base.ApplySlow(slowAmount);
        // Sau khi slow kết thúc, màu về xám thay vì trắng
        // (SlowRoutine trong base đặt về white — override bằng coroutine nhỏ)
        StartCoroutine(RestoreArmorColorAfterSlow());
    }

    private IEnumerator RestoreArmorColorAfterSlow()
    {
        yield return new WaitForSeconds(1.1f); // chờ slow hết (1 giây) + buffer
        if (spriteRenderer != null && gameObject != null)
            spriteRenderer.color = armorColor;
    }
}
