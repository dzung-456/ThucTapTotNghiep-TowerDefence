using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public int health;
    public float speed;
    public int reward;
    public int penalty;

    private bool isDestroyed = false;
    private float originalSpeed;
    private Coroutine slowRoutine;
    private Coroutine poisonRoutine;

    public SpriteRenderer spriteRenderer;

    // ── THÊM: property cho ComboManager check ─────────────
    public bool IsSlowed { get; private set; } = false;
    // ───────────────────────────────────────────────────────

    protected virtual void Start()
    {
        speed = UnityEngine.Random.Range(speed, speed * 1.5f);
        originalSpeed = speed;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Move(List<Vector2Int> path)
    {
        StartCoroutine(MoveAlongPath(path));
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        StartCoroutine(DamageBlink());

        // Floating damage text
        DamagePopupManager.Instance?.Show(damage, transform.position);

        if (health <= 0 && !isDestroyed)
        {
            isDestroyed = true;
            WaveManager.onEnemyDestroy.Invoke();
            CurrencyManager.Instance.IncreaseCurrency(reward);

            // ── ACHIEVEMENT: đếm kill ─────────────────────
            AchievementManager.Instance?.OnEnemyKilled();
            // ─────────────────────────────────────────────

            Destroy(gameObject);
        }
    }

    public void ApplySlow(float slowAmount)
    {
        if (slowRoutine != null) StopCoroutine(slowRoutine);
        slowRoutine = StartCoroutine(SlowRoutine(slowAmount));
    }

    public void ApplyPoison(int poisonDamage, float tickInterval, float duration)
    {
        // ── COMBO: ToxicFrost nếu đang bị slow → tick nhanh hơn ──
        float actualInterval = ComboManager.Instance != null
            ? ComboManager.Instance.GetPoisonTickInterval(tickInterval, this)
            : tickInterval;
        // ─────────────────────────────────────────────────────────

        if (poisonRoutine != null) StopCoroutine(poisonRoutine);
        poisonRoutine = StartCoroutine(PoisonRoutine(poisonDamage, actualInterval, duration));
    }

    private IEnumerator SlowRoutine(float slowAmount)
    {
        IsSlowed = true; // ← set flag cho Combo check
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.6f, 0.8f, 1f, 1f);
        speed = originalSpeed * (1f - slowAmount);
        yield return new WaitForSeconds(1f);
        speed = originalSpeed;
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;
        IsSlowed = false; // ← reset flag
        slowRoutine = null;
    }

    private IEnumerator PoisonRoutine(int poisonDamage, float tickInterval, float duration)
    {
        Color originalColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        if (spriteRenderer != null)
            spriteRenderer.color = new Color(0.3f, 0.85f, 0.3f, 1f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;
            if (this == null || gameObject == null) yield break;
            TakeDamage(poisonDamage);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(0.6f, 1f, 0.6f, 1f);
                yield return new WaitForSeconds(0.08f);
                if (spriteRenderer != null)
                    spriteRenderer.color = new Color(0.3f, 0.85f, 0.3f, 1f);
            }
        }
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
        poisonRoutine = null;
    }

    private IEnumerator DamageBlink()
    {
        if (spriteRenderer == null) yield break;
        Color original = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null) spriteRenderer.color = original;
    }

    private IEnumerator MoveAlongPath(List<Vector2Int> path)
    {
        Vector3[] worldPath = new Vector3[path.Count];
        for (int i = 0; i < path.Count; i++)
            worldPath[i] = GridManager.Instance.GetWorldPosition(path[i].x, path[i].y);

        for (int i = 0; i < worldPath.Length; i++)
        {
            Vector3 tgt = worldPath[i];
            while (Vector3.Distance(transform.position, tgt) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, tgt, speed * Time.deltaTime);
                yield return null;
            }
        }

        WaveManager.onEnemyDestroy.Invoke();
        GameManager.Instance.ChangePlayerHealth(penalty);
        Destroy(gameObject);
    }
}
