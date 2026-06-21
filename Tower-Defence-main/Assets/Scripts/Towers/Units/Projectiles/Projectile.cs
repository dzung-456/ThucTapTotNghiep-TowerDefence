using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform target;

    [Header("References")]
    public Rigidbody2D rb;

    [Header("Attributes")]
    private float projectileSpeed = 6f;

    // ── THÊM: timeout tự hủy nếu target chết giữa chừng ──
    private float _lifetime = 5f;
    private float _elapsed = 0f;

    protected int damage;

    private void FixedUpdate()
    {
        _elapsed += Time.fixedDeltaTime;

        // ── FIX 1: target bị null (enemy chết) → tự hủy ──
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        // ── FIX 2: timeout tránh projectile lơ lửng mãi ──
        if (_elapsed >= _lifetime)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 direction = (target.position - transform.position).normalized;
        rb.velocity = direction * projectileSpeed;
    }

    public void SetDamage(int damage) => this.damage = damage;
    public void SetTarget(Transform t) => this.target = t;

    protected virtual void OnHitEnemy(Enemy enemy)
    {
        enemy?.TakeDamage(damage);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Enemy enemy = other.gameObject.GetComponent<Enemy>();
        if (enemy != null)
            OnHitEnemy(enemy);
        Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
