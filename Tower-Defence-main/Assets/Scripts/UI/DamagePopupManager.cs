using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// DamagePopupManager — Singleton quản lý object pool cho popup damage
/// Gắn vào GameObject "DamagePopupManager" trong scene (con của Managers)
/// Kéo DamagePopupPrefab vào Inspector
/// </summary>
public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager Instance { get; private set; }

    [Header("Kéo DamagePopupPrefab vào đây")]
    [SerializeField] private GameObject popupPrefab;

    [Header("Số popup tối đa trong pool (mặc định 20 là đủ)")]
    [SerializeField] private int poolSize = 20;

    private Queue<GameObject> _pool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Khởi tạo pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(popupPrefab, transform);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }

    /// <summary>
    /// Gọi từ Enemy.TakeDamage() — hiện popup tại vị trí enemy
    /// </summary>
    public void Show(int damage, Vector3 worldPos)
    {
        if (popupPrefab == null) return;

        // Lấy từ pool hoặc tạo mới nếu pool trống
        GameObject obj;
        if (_pool.Count > 0)
        {
            obj = _pool.Dequeue();
        }
        else
        {
            obj = Instantiate(popupPrefab, transform);
        }

        // Đặt vị trí — random nhẹ trên trục X để nhiều popup không chồng nhau
        float offsetX = Random.Range(-0.3f, 0.3f);
        obj.transform.position = worldPos + new Vector3(offsetX, 0.3f, 0f);
        obj.SetActive(true);

        DamagePopup popup = obj.GetComponent<DamagePopup>();
        popup.Setup(damage);
    }

    /// <summary>
    /// DamagePopup tự gọi khi animation xong
    /// </summary>
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }
}
