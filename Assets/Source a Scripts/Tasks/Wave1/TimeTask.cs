using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimeTask : MonoBehaviour
{
    public GameObject starPrefab;
    public Transform starSpawnPoint;
    public int taskValue;
    public int countProgress;
    public string taskName;
    public TextMeshProUGUI progressText;

    void Start()
    {
        countProgress = 0;
        CheckProgress();
    }
    void Update()
    {
        if (starSpawnPoint == null)
        {
            starSpawnPoint = GameObject.FindWithTag("StarPoint").transform;
        }
    }
    public void UpdateProgress()
    {
        countProgress++;
        // điều kiện nếu hoàn thành còn biến progress thì vẫn cộng để hiển thị cái hiện có
        if (countProgress > taskValue) return;

        CheckProgress();
    }

    void CheckProgress()
    {
        if (countProgress < taskValue)
        {
            progressText.text = taskName + " " + countProgress.ToString() + "/" + taskValue.ToString();
        }
        else
        {
            // spawn ra star
            GameObject star = Instantiate(starPrefab, starSpawnPoint.position, starSpawnPoint.rotation, starSpawnPoint);
            star.transform.localScale = starPrefab.transform.localScale; // đảm bảo scale đúng như prefab

            progressText.color = Color.green;
            progressText.text = taskName + " " + countProgress.ToString() + "/" + taskValue.ToString();

            TaskUIStars taskUIStars = FindObjectOfType<TaskUIStars>();
            taskUIStars.Rate();
        }
    }
}
