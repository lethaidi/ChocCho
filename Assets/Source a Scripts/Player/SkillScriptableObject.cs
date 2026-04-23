using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Game/PlayerSkill")]
public class SkillScriptableObject : ScriptableObject
{
    public float skillCount;

    public void SaveSkillCount()
    {
        PlayerPrefs.SetFloat("SkillCount_" + name, skillCount);
        PlayerPrefs.Save();
    }

    public void LoadSkillCount(float defaultValue = 0)
    {
        skillCount = PlayerPrefs.GetFloat("SkillCount_" + name, defaultValue);
    }
}
