using UnityEngine;
using UnityEngine.UI;

public class CountStarLevel : MonoBehaviour
{
    public int rateWave = 0;
    public int lastCount;
    public Image[] star;
    public Sprite spriteRenderer;
    private string saveKey;
    public StarAward starAward;
    void Start()
    {
        // Load dữ liệu đã lưu theo tên của obj
         saveKey = "StarLevel_" + gameObject.name;
        rateWave = PlayerPrefs.GetInt(saveKey, 0); // Mặc định là 0 nếu chưa có dữ liệu
        // Lúc đầu animate toàn bộ số sao đã lưu
        lastCount = rateWave;
        UpdateStars();
        // Gọi hàm tính tổng sao
        if (starAward == null)
            starAward = FindObjectOfType<StarAward>();
        if (starAward != null)
        {
            starAward.CalculateTotalStars();
        }
    }

    void Update()
    {
        if (lastCount != rateWave)
        {
            UpdateStars();
            // Gọi hàm tính tổng sao
            if (starAward == null)
                starAward = FindObjectOfType<StarAward>();
            if (starAward != null)
            {
                starAward.CalculateTotalStars();
            }
        }
    }

    void UpdateStars()
    {
        //điều kiện return
        if(rateWave < 0 || rateWave > star.Length) return;
        // Cập nhật trạng thái sao
        for (int i = 0; i < star.Length; i++)
        {
            if (i < rateWave)
            {
                star[i].color = Color.white;
                star[i].sprite = spriteRenderer;
            }
        }

        // Cập nhật lại biến lưu
        lastCount = rateWave;

        // Save vào PlayerPrefs
        PlayerPrefs.SetInt(saveKey, rateWave);
        PlayerPrefs.Save();
    }
}
