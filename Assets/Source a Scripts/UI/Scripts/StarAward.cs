using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StarAward : MonoBehaviour
{
    public CountStarLevel[] countStarLevels;
    public int totalStars = 0;
    public TextMeshProUGUI totalText;
    public string saveKey;

    void Start()
    {
        //lưu lại số sao tổng
        saveKey = "StarLevel_" + gameObject.name;
        totalStars = PlayerPrefs.GetInt(saveKey, 0);
        ShowTotalStars();
    }
    
    public void CalculateTotalStars()
    {
        totalStars = 0;
        foreach (var countStarLevel in countStarLevels)
        {
            totalStars += countStarLevel.rateWave;
        }
        ShowTotalStars();
        PlayerPrefs.SetInt(saveKey, totalStars);
        PlayerPrefs.Save();
    }
    void ShowTotalStars()
    {
        totalText.text = "x" + totalStars.ToString();
    }
}
