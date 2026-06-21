using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PoisonTower — kế thừa Tower theo đúng pattern IceTower
///
/// Cơ chế:
///   - Mỗi frame gọi ApplyPoison() cho enemy trong range (giống IceTower gọi ApplySlow)
///   - Poison gây poisonDamage mỗi tickInterval giây, kéo dài poisonDuration giây
///   - Upgrade: poisonDamage tăng thêm 1 mỗi cấp (giống IceTower tăng slowAmount)
///
/// Chỉ số gợi ý trong Inspector:
///   damage        = 1      (damage trực tiếp mỗi phát bắn, thấp)
///   attackSpeed   = 0.8    (bắn chậm hơn NormalTower)
///   range         = 2.5    (tầm trung)
///   towerCost     = 150
///   poisonDamage  = 3      (damage mỗi tick)
///   tickInterval  = 0.5    (tick 2 lần/giây)
///   poisonDuration= 3      (độc kéo dài 3 giây → 6 tick → 18 tổng damage)
/// </summary>
public class PoisonTower : Tower
{
    [Header("Poison Settings")]
    [SerializeField] private int poisonDamage = 3;    // damage mỗi tick
    [SerializeField] private float tickInterval = 0.5f; // giây giữa mỗi tick
    [SerializeField] private float poisonDuration = 3f;   // tổng thời gian độc

    // -------------------------------------------------------
    // Update — theo đúng pattern IceTower.Update()
    // Mỗi frame: tìm tất cả enemy trong range → ApplyPoison()
    // -------------------------------------------------------
    protected override void Update()
    {
        base.Update(); // bắn đạn thường (damage trực tiếp thấp)

        // Tìm tất cả enemy trong range — giống IceTower dùng CircleCastAll
        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            transform.position, range,
            (Vector2)transform.position, 0f,
            enemyMask
        );

        // Áp độc lên từng enemy trong range — giống IceTower gọi ApplySlow
        foreach (RaycastHit2D hit in hits)
        {
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
                enemy.ApplyPoison(poisonDamage, tickInterval, poisonDuration);
        }
    }

    // -------------------------------------------------------
    // Upgrade — theo đúng pattern IceTower.Upgrade()
    // Mỗi cấp: poisonDamage tăng thêm 1 (giống slowAmount tăng 0.15)
    // -------------------------------------------------------
    protected override void Upgrade()
    {
        base.Upgrade(); // tăng damage, attackSpeed, range như tower thường
        poisonDamage += 1;
        Debug.Log($"[PoisonTower] Nâng cấp! Poison damage mới: {poisonDamage}/tick");
    }
}
