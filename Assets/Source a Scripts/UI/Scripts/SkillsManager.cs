using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SkillsManager : MonoBehaviour
{
    [Header("Skill Settings")]
    public float startPoint;
    public float lastPoint;
    public float skillPoint;
    public float conditionUpgrade;
    public float conditionProgress;
    private float lastCondiPro;
    public float increasePerCent;
    
    [Header("References")]
    public SkillScriptableObject skill;
    public TextMeshProUGUI text;
    public TextMeshProUGUI textCondition;

    [Header("CountCard")]
    public string nameTagCard;

    void Start()
    {
        LoadAllData();

        // Đồng bộ ban đầu
        skillPoint = skill.skillCount;
        lastPoint = startPoint;
        lastCondiPro = conditionProgress;

        UpdateText();
        textCondition.text = conditionProgress + " / " + conditionUpgrade;
    }

    void Update()
    {
        // update UI khi thay đổi điều kiện
        if (conditionProgress != lastCondiPro)
        {
            textCondition.text = conditionProgress + " / " + conditionUpgrade;
            lastCondiPro = conditionProgress;
            SaveAllData();
        }
    }

    void UpdateText()
    {
        text.text = "Increase skill point: " + skillPoint.ToString("F2") + " + " + (skillPoint * increasePerCent).ToString("F2");
    }

    public void UpGrade()
    {
        if (conditionProgress >= conditionUpgrade)
        {
            // tăng 5%
            skillPoint += skillPoint * increasePerCent;
            lastPoint = skillPoint;

            // trừ progress
            conditionProgress -= conditionUpgrade;

            // cập nhật UI
            textCondition.text = conditionProgress + " / " + conditionUpgrade;
            UpdateText();

            // lưu vào SO và PlayerPrefs
            skill.skillCount = skillPoint;
            SaveAllData();
        }
    }

    public void SaveAllData()
    {
        // Lưu trong SO
        skill.skillCount = skillPoint;
        skill.SaveSkillCount();

        // Lưu thêm các biến runtime khác
        PlayerPrefs.SetFloat("SkillPoint_" + skill.name, skillPoint);
        PlayerPrefs.SetFloat("ConditionProgress_" + skill.name, conditionProgress);
        PlayerPrefs.SetFloat("ConditionUpgrade_" + skill.name, conditionUpgrade);
        PlayerPrefs.SetFloat("LastPoint_" + skill.name, lastPoint);

        PlayerPrefs.Save();
    }

    public void LoadAllData()
    {
        // load từ SO trước
        skill.LoadSkillCount(startPoint);

        // rồi gán vào biến local
        skillPoint = PlayerPrefs.GetFloat("SkillPoint_" + skill.name, startPoint);
        conditionProgress = PlayerPrefs.GetFloat("ConditionProgress_" + skill.name, 0);
        conditionUpgrade = PlayerPrefs.GetFloat("ConditionUpgrade_" + skill.name, conditionUpgrade);
        lastPoint = PlayerPrefs.GetFloat("LastPoint_" + skill.name, startPoint);
    }
}
