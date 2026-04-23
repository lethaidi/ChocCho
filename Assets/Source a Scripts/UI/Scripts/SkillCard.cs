using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillCard : MonoBehaviour
{
    public string nameTag;
    public SkillsManager skill;
    public bool isCount;

    void Start()
    {
        skill = GameObject.FindWithTag(nameTag).GetComponent<SkillsManager>();
    }
    void Update()
    {
        if (skill != null && !isCount)
        {
            skill.conditionProgress += 1;
            isCount = true;
        }
    }
}
