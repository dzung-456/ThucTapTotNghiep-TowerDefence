using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Plot : MonoBehaviour, IPointerClickHandler
{
    public SpriteRenderer sr;
    public Sprite hoverSprite;
    private Sprite defaultSprite;

    private GameObject tower;
    private Vector2Int gridPosition;

    private static Tower _openUpgradeTower = null;

    private static readonly Color ColorDefault = new Color(0.145f, 0.247f, 0.063f, 1f);
    private static readonly Color ColorHover = new Color(0.180f, 0.314f, 0.094f, 1f);
    private static readonly Color ColorOccupied = new Color(0.110f, 0.196f, 0.047f, 1f);

    private void Start()
    {
        defaultSprite = sr.sprite;
        gridPosition = GridManager.Instance.GetGridPosition(transform.position);
        sr.color = ColorDefault;

        if (Camera.main != null && Camera.main.GetComponent<Physics2DRaycaster>() == null)
            Camera.main.gameObject.AddComponent<Physics2DRaycaster>();
    }

    private void OnMouseEnter()
    {
        if (hoverSprite != null) sr.sprite = hoverSprite;
        sr.color = ColorHover;
    }

    private void OnMouseExit()
    {
        sr.sprite = defaultSprite;
        sr.color = tower != null ? ColorOccupied : ColorDefault;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Bỏ qua hoàn toàn isHoveringUI — Plot tự kiểm tra
        // bằng cách check EventSystem có đang hover UI không
        if (eventData.pointerCurrentRaycast.gameObject != gameObject) return;
        HandleClick();
    }

    private void HandleClick()
    {
        if (GameManager.Instance.currentState == GameManager.GameState.Wave)
        {
            CloseCurrentUpgradeUI();
            return;
        }

        if (GameManager.Instance.currentState != GameManager.GameState.Building) return;

        if (tower == null)
        {
            CloseCurrentUpgradeUI();
            tower = BuildManager.Instance.BuildTower(gridPosition, transform.position);
            if (tower != null)
            {
                sr.color = ColorOccupied;
                GridDecorator.HideDecorationAt(this);
            }
        }
        else
        {
            Tower towerScript = tower.GetComponent<Tower>();
            if (towerScript == null) return;

            if (_openUpgradeTower == towerScript)
                CloseCurrentUpgradeUI();
            else
            {
                CloseCurrentUpgradeUI();
                towerScript.OpenUpgradeUI();
                _openUpgradeTower = towerScript;
            }
        }
    }

    public void RemoveTower()
    {
        tower = null;
        sr.color = ColorDefault;
        GridDecorator.ShowDecorationAt(this);
    }

    public void SetTower(GameObject newTower)
    {
        tower = newTower;
        sr.color = ColorOccupied;
    }

    public bool HasTower() => tower != null;

    public static void CloseCurrentUpgradeUI()
    {
        if (_openUpgradeTower != null)
        {
            _openUpgradeTower.CloseUpgradeUI();
            _openUpgradeTower = null;
        }
    }
}
