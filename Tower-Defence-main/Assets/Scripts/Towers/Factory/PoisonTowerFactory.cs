using UnityEngine;

/// <summary>
/// PoisonTowerFactory — theo đúng pattern IceTowerFactory
/// Gắn vào một GameObject mới "PoisonTowerFactory" trong Hierarchy
/// Kéo poisonTowerPrefab vào Inspector
/// Thêm vào mảng towerFactories[] của BuildManager
/// </summary>
public class PoisonTowerFactory : TowerFactory
{
    public GameObject poisonTowerPrefab;

    public override GameObject CreateTower(Vector3 position)
    {
        return GameObject.Instantiate(poisonTowerPrefab, position, Quaternion.identity);
    }
}
