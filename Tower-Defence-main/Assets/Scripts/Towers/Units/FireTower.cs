using UnityEngine;

public class FireTower : Tower
{
    [Header("Fire Settings")]
    [SerializeField] private float fireMultiplierVsVulnerable = 2f;

    protected override void Shoot()
    {
        if (target == null) return;

        // BƯỚC 1: Tính damage gốc
        int actualDamage = damage;

        // BƯỚC 2: Áp Combo CryoBlast
        Enemy enemy = target.GetComponent<Enemy>();
        if (ComboManager.Instance != null && enemy != null)
            actualDamage = ComboManager.Instance.GetFireDamage(actualDamage, enemy);

        // BƯỚC 3: Check loại enemy
        ArmoredEnemy armored = target.GetComponent<ArmoredEnemy>();
        FireVulnerableEnemy vulnerable = target.GetComponent<FireVulnerableEnemy>();

        if (armored != null)
        {
            // ArmoredEnemy: apply damage trực tiếp + spawn projectile visual (damage=0)
            armored.TakeFireDamage(actualDamage);
            SpawnFireball(0); // chỉ để thấy animation bay, không gây damage lần 2
        }
        else if (vulnerable != null)
        {
            // FireVulnerableEnemy: x2 damage, apply trực tiếp + visual
            int fireDamage = Mathf.RoundToInt(actualDamage * fireMultiplierVsVulnerable);
            vulnerable.TakeDamage(fireDamage);
            SpawnFireball(0); // visual only
        }
        else
        {
            // Enemy thường: để FireballProjectile tự gây damage khi bay tới
            SpawnFireball(actualDamage);
        }

        timeUntilFire = 0f;
    }

    private void SpawnFireball(int dmg)
    {
        if (projectilePrefab == null || firingPoint == null) return;

        GameObject proj = Instantiate(
            projectilePrefab,
            firingPoint.position,
            Quaternion.identity
        );

        // FireballProjectile
        FireballProjectile fb = proj.GetComponent<FireballProjectile>();
        if (fb != null)
        {
            fb.SetTarget(target);
            fb.SetDamage(dmg);
            return;
        }

        // Fallback: Projectile thường
        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
        {
            p.SetTarget(target);
            p.SetDamage(dmg);
        }
    }
}