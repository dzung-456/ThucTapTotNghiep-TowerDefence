using UnityEngine;

/// <summary>
/// Dữ liệu 1 thành tích — không cần thay đổi
/// </summary>
[System.Serializable]
public class AchievementData
{
    public string id;           // key lưu PlayerPrefs, ví dụ: "kill_50"
    public string title;        // "Sát thủ mới vào nghề"
    public string description;  // "Tiêu diệt 50 enemy"
    public Sprite icon;         // emoji icon
    public int targetValue;  // mốc cần đạt
    public bool isUnlocked;   // đã đạt chưa
    public int currentValue; // tiến độ hiện tại

    public float Progress => targetValue > 0
        ? Mathf.Clamp01((float)currentValue / targetValue)
        : 0f;
}
