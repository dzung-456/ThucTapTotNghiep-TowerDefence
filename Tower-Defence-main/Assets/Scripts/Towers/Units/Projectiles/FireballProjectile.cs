using UnityEngine;

public interface IFireDamageReceiver
{
    void ReceiveFireDamage(int fireDamage);
}

public class FireballProjectile : Projectile
{
    protected override void OnHitEnemy(Enemy enemy)
    {
        // ── FIX: nếu damage = 0 (visual only) thì không gây damage ──
        if (damage == 0)
        {
            return; // chỉ là visual, damage đã apply trực tiếp rồi
        }

        IFireDamageReceiver fireReceiver = enemy as IFireDamageReceiver;
        if (fireReceiver != null)
        {
            fireReceiver.ReceiveFireDamage(damage * 2);
        }
        else
        {
            base.OnHitEnemy(enemy);
        }
    }
}
