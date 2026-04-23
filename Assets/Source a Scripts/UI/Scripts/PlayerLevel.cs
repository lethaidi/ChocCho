using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerLevel : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelCount = 1;        // Level hiện tại
    public float currentExp = 0f;     // Exp hiện tại
    public float maxExp = 100f;       // Exp cần để lên cấp

    [Header("UI")]
    public Image frontBar;            // Thanh exp (Image.fillAmount)
    public TextMeshProUGUI textLevel, progress; // Hiển thị level hiện tại

    void Start()
    {
        // Load data
        levelCount = PlayerPrefs.GetInt("PlayerLevel", 1);
        currentExp = PlayerPrefs.GetFloat("PlayerExp", 0f);
        maxExp = PlayerPrefs.GetFloat("PlayerMaxExp", 100f);

        UpdateBarAndText();
    }

    void Update()
    {
        // Test: nhấn E để cộng exp
        if (Input.GetKeyDown(KeyCode.E))
        {
            AddExp(20); // Thêm 20 exp
        }
    }

    // Hàm cộng exp
    public void AddExp(float amount)
    {
        currentExp += amount;

        // Nếu exp vượt quá mức yêu cầu
        while (currentExp >= maxExp) // dùng while nếu exp dư nhiều cấp
        {
            currentExp -= maxExp;
            LevelUp();
        }

        SaveData();
        UpdateBarAndText();
    }

    // Khi lên level
    private void LevelUp()
    {
        levelCount++;

        // Quy tắc tăng exp requirement cho level sau
        maxExp *= 1.2f; // ví dụ tăng 20% mỗi lần (có thể đổi thành +200 nếu muốn cố định)

        Debug.Log("Level Up! Hiện tại: " + levelCount);
    }

    // Lưu dữ liệu
    private void SaveData()
    {
        PlayerPrefs.SetInt("PlayerLevel", levelCount);
        PlayerPrefs.SetFloat("PlayerExp", currentExp);
        PlayerPrefs.SetFloat("PlayerMaxExp", maxExp);
        PlayerPrefs.Save();
    }

    // Cập nhật thanh exp + text
    private void UpdateBarAndText()
    {
        frontBar.fillAmount = Mathf.Clamp01(currentExp / maxExp);
        textLevel.text = "Lv. " + levelCount;
        progress.text = Mathf.FloorToInt(currentExp) + " / " + Mathf.FloorToInt(maxExp) + " EXP";
    }
}
