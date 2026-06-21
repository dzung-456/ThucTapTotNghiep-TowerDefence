using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }
    
    public int currency;
    public int totalCurrencyEarned;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        totalCurrencyEarned += currency;
        HUDManager.Instance?.SetCurrency(currency); // THÊM
    }

    public void IncreaseCurrency(int amount)
    {
        currency += amount;
        totalCurrencyEarned += amount;
        HUDManager.Instance?.SetCurrency(currency); // THÊM
        AchievementManager.Instance?.OnCurrencyEarned(amount); // Thêm
    }
    
    public bool SpendCurrency(int amount)
    {
        if (amount <= currency)
        {
            // buy
            currency -= amount;
            HUDManager.Instance?.SetCurrency(currency); // THÊM
            return true;
        }
        else
        {
            Debug.Log("not enough");
            return false;
        }
    }
}
