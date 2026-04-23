using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaskUIStars : MonoBehaviour
{
    [Header("Stars Setup")]
    public Animator[] starAnimators;  // 3 Animator ngôi sao
    private bool[] isRated;           // Trạng thái đã rate hay chưa
    private int currentIndex = 0;     // Vị trí sao hiện tại
    public int countRated = 0;     // Số sao đã rate
    public InforSceneManager inforSceneManager;
    public CountStarLevel countStarLevel;

    void Start()
    {       
        isRated = new bool[starAnimators.Length];
        for (int i = 0; i < isRated.Length; i++)
        {
            isRated[i] = false; // Chưa rate
        }
    }
    void Update()
    {
        if (inforSceneManager == null)
        {
            inforSceneManager = FindObjectOfType<InforSceneManager>();
        }
        if (countStarLevel == null && inforSceneManager != null)
        {
            countStarLevel = inforSceneManager.levelSceneChoose.GetComponent<CountStarLevel>();
        }
    }
    public void Rate()
    {
        Debug.Log("Rate() được gọi!");

        if (currentIndex >= starAnimators.Length)
        {
            Debug.LogWarning("Đã đủ sao, không thể rate thêm!");
            return;
        }

        while (currentIndex < starAnimators.Length && isRated[currentIndex])
        {
            currentIndex++;
        }

        if (currentIndex < starAnimators.Length)
        {
            Debug.Log($"Rate sao thứ {currentIndex}");
            starAnimators[currentIndex].SetTrigger("isRate");
            isRated[currentIndex] = true;
            currentIndex++;
            countRated++;

            if (countStarLevel.rateWave < countRated)
            {
               countStarLevel.rateWave = countRated;
            }
        }
    }


}
