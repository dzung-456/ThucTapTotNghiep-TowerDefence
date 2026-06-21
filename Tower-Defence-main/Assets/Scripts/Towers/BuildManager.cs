using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    public TowerFactory[] towerFactories;
    private int selectedTower = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void SetSelectedTower(int index)
    {
        selectedTower = index;
        Debug.Log($"[BuildManager] selectedTower = {index}");
    }

    public GameObject BuildTower(Vector2Int gridPosition, Vector3 worldPosition)
    {
        if (selectedTower < 0)
        {
            Debug.LogWarning("[BuildManager] Không có tower nào được chọn!");
            return null;
        }

        if (GameManager.Instance.currentState == GameManager.GameState.GameOver)
            return null;

        if (selectedTower >= towerFactories.Length || towerFactories[selectedTower] == null)
        {
            Debug.LogError($"[BuildManager] selectedTower={selectedTower} không hợp lệ!");
            return null;
        }

        Plot plot = GridManager.Instance.GetPlotAtGridPosition(gridPosition);
        if (plot == null || plot.HasTower()) return null;

        TowerFactory factory = towerFactories[selectedTower];
        GameObject newTowerObject = factory.CreateTower(worldPosition);
        Tower newTower = newTowerObject.GetComponent<Tower>();

        int cost = newTower.towerCost;
        Debug.Log($"[BuildManager] Cost={cost} | Currency={CurrencyManager.Instance.currency}");

        if (CurrencyManager.Instance.currency < cost)
        {
            Debug.Log("[BuildManager] Không đủ tiền!");
            Destroy(newTowerObject);
            return null;
        }

        plot.SetTower(newTowerObject);

        List<Vector2Int> path = GameManager.Instance.GetPath();
        if (path == null)
        {
            plot.RemoveTower();
            Destroy(newTowerObject);
            Debug.Log("[BuildManager] Chặn đường đi!");
            return null;
        }

        CurrencyManager.Instance.SpendCurrency(cost);
        newTowerObject.transform.SetParent(plot.transform);
        Debug.Log("[BuildManager] Build thành công!");
        return newTowerObject;
    }
}
