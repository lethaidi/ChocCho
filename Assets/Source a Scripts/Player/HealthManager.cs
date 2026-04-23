using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth;
    public float currentHealth;
    public SkillScriptableObject skillData;

    [Header("UI Settings")]
    public Image healthImage;
    public GameObject noticeImage;

    void Start()
    {
        maxHealth = skillData.skillCount;
        currentHealth = maxHealth;
        UpdateHealthUI(0);
    }
    
    void Update()
    {
        if (healthImage == null)
        {
            healthImage = GameObject.FindWithTag("HealthImage").GetComponent<Image>();
        }

        if (noticeImage == null)
        {
            noticeImage = GameObject.FindWithTag("DieNotice");
            noticeImage.SetActive(false);
        }
        Die();
    }

    public void UpdateHealthUI( int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (healthImage != null)
        {
            healthImage.fillAmount = (float)currentHealth / maxHealth;
        }
    }
    public void Die()
    {
        if (currentHealth <= 0)
        {
            // Dừng đồng hồ đếm ngược
            RoundTimer roundTimer = FindObjectOfType<RoundTimer>();
            if (roundTimer != null)
            {
                roundTimer.isRunning = false;
                roundTimer.timerCount = (int)roundTimer.roundTime - (int)roundTimer.currentTime;
            }

            // Xử lý khi nhân vật chết
            StartCoroutine(waitDie());
        }
    }
    IEnumerator waitDie()
    {
        //Vid Die
        yield return new WaitForSeconds(2f);
        noticeImage.SetActive(true);
    }
}
