using UnityEngine;
using System.Collections;
using TMPro;

public class RoundTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float roundTime ;
    public float currentTime;
    public int timerCount;
    public TaskValue taskValueScr;
    public bool isUpdateExp = false;

    [Header("UI")]
    public TextMeshProUGUI timerText, rewardNotice;

    public bool isRunning = true;
    public WinManager winManager;
    public SceneController sceneController;

    void Start()
    {
        timerCount = 0;
        roundTime = taskValueScr.taskCount;
        currentTime = roundTime;
        UpdateTimerUI();
    }

    void Update()
    {
        if(sceneController == null)
        {
            sceneController = FindObjectOfType<SceneController>();
        }
        if (timerCount > 0 && !isUpdateExp)
        {
            StartCoroutine(waitAppearReward());
            rewardNotice.text = "Reward: " + (timerCount * 1) + " exp";
            sceneController.expReward = timerCount * 1; //mỗi giây sống sót được 1 exp
            isUpdateExp = true;
        }
        if (isRunning)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0)
            {
                timerCount = (int) roundTime;
                currentTime = 0;
                isRunning = false;
                OnTimeUp();

                // Hiển thị bảng chiến thắng
                winManager = FindObjectOfType<WinManager>();
                if (winManager != null)
                {
                    winManager.ShowWinPanel();
                }
            }

            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void OnTimeUp()
    {
        TimeTask timeTask = FindObjectOfType<TimeTask>();
        if (timeTask != null)
        {
            timeTask.UpdateProgress();
        }
    }
    IEnumerator waitAppearReward()
    {
        yield return new WaitForSeconds(2f);
        rewardNotice.gameObject.SetActive(true);
    }
}
