using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FeedDog : MonoBehaviour
{
    public int conditionValue, progressValue;
    public TextMeshProUGUI textProgress;
    public GameObject feedIcon;
    public ButtonScript feedButton;

    void Start()
    {
        conditionValue = Random.Range(3, 5);
        progressValue = 0;
        feedIcon = GameObject.FindGameObjectWithTag("FeedIcon");
        feedButton = feedIcon.GetComponent<ButtonScript>();
        textProgress.text = progressValue + "/" + conditionValue;
    }

    public void Feed()
    {
        CountBoneItem countBoneItem = FindObjectOfType<CountBoneItem>();
        if (countBoneItem != null)
        {
            countBoneItem.count--;           

            //kiểm tra nếu cho hết xương rồi thì mất cái xương trên tay
            if (countBoneItem.count == 0)
            {
                countBoneItem.NotHandleItem();
            }
        }

        progressValue++;
        textProgress.text = progressValue + "/" + conditionValue;
        if (progressValue >= conditionValue)
        {
            // Cập nhật tiến độ nhiệm vụ
            FeedTask feedTask = FindObjectOfType<FeedTask>();
            if (feedTask != null)
            {
               feedTask.UpdateProgress();
            }
            //xóa obj
            Destroy(gameObject);
        }
        feedButton.button.SetActive(false);
    }

    public void AppearFeedIcon()
    {
        feedButton.button.SetActive(true);
        //gắn sự kiện vào button
        Button btn = feedIcon.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(Feed);
        }
    }
    public void DisAppearedFeedIcon()
    {
        feedButton.button.SetActive(false);
        // Xóa sự kiện để tránh bị gọi khi ra khỏi vùng
        Button btn = feedIcon.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
        }
    }
}
