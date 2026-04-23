using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New TaskValue", menuName = "Game/Task Value")]

public class TaskValue : ScriptableObject
{
    public int taskCount;

    // Save task count
    public void SaveTaskCount()
    {
        PlayerPrefs.SetInt("TaskCount", taskCount);
    }
}
