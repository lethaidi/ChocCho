using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class IncomeCount : MonoBehaviour
{
    public int income, lastIncome;
    public TextMeshProUGUI incomeText;
    private string incomeKey;

    void Start()
    {
        // Load data từ key và tên
        incomeKey = gameObject.name + "PlayerIncome";
        income = PlayerPrefs.GetInt(incomeKey, 0);

        lastIncome = income;
        UpdateIncomeText();
    }

    void Update()
    {
        if (lastIncome != income)
        {
            lastIncome = income;
            UpdateIncomeText();
            SaveData();
        }
    }

    void UpdateIncomeText()
    {
        if (incomeText != null)
            incomeText.text = income.ToString();
    }

    void SaveData()
    {
        PlayerPrefs.SetInt(incomeKey, income);
        PlayerPrefs.Save();
    }
}
