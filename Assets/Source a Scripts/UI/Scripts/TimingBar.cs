using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimingBar : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform bar;          // Thanh chính
    public RectTransform cursor;       // Con trỏ chạy qua lại
    public RectTransform dangerZone;   // Vùng nguy hiểm
    public TextMeshProUGUI scoreText = null;    // Hiển thị điểm số

    [Header("Settings")]
    public float speed = 200f;         // Tốc độ con trỏ
    public int score = 0;              // Điểm người chơi đạt được
    private bool movingRight = true;   // Đang di chuyển hướng nào
    public bool isStopped = false;
    public GameObject startButton, notice;

    [Header("Animate")]
    public Animator animator;

    void Update()
    {
        if (animator == null)
        {
            animator = GameObject.FindWithTag("PlayerAnimate").GetComponent<Animator>();
        }
        if (isStopped &&Input.GetKeyDown(KeyCode.R))
        {
            ResetBar();
        }
        if (isStopped) return;

        // Di chuyển con trỏ qua lại
        float move = speed * Time.deltaTime * (movingRight ? 1 : -1);
        cursor.anchoredPosition += new Vector2(move, 0);

        // Kiểm tra va chạm biên thanh
        if (cursor.anchoredPosition.x > bar.rect.width / 2f)
        {
            cursor.anchoredPosition = new Vector2(bar.rect.width / 2f, cursor.anchoredPosition.y);
            movingRight = false;
        }
        else if (cursor.anchoredPosition.x < -bar.rect.width / 2f)
        {
            cursor.anchoredPosition = new Vector2(-bar.rect.width / 2f, cursor.anchoredPosition.y);
            movingRight = true;
        }

        //người chơi tap màn hình để dừng
        if (Input.GetMouseButtonDown(0))
        {
            notice.SetActive(false);
            StopCursor();
        }

    }

    void StopCursor()
    {
        isStopped = true;

        // Lấy rect của Danger và Cursor theo local của Bar
        RectTransform barRect = bar;
        RectTransform cursorRect = cursor;
        RectTransform dangerRect = dangerZone;

        // Tính toán rect tuyệt đối trong không gian của bar
        Rect dangerWorld = GetWorldRect(dangerRect);
        Rect cursorWorld = GetWorldRect(cursorRect);

        if (cursorWorld.Overlaps(dangerWorld))
        {
            Debug.Log("💀 Thua rồi! Cursor trúng Danger Zone");
        }
        else
        {
            float cursorCenter = cursorWorld.center.x;

            // Lấy biên trái/phải thật của Bar
            Vector3[] barCorners = new Vector3[4];
            bar.GetWorldCorners(barCorners);
            float barLeft = barCorners[0].x;   // biên trái
            float barRight = barCorners[2].x;  // biên phải

            score = 0;

            // Cursor bên trái Danger
            if (cursorCenter < dangerWorld.xMin)
            {
                float dist = dangerWorld.xMin - cursorCenter;
                float maxDist = dangerWorld.xMin - barLeft;
                float ratio = 1f - Mathf.Clamp01(dist / maxDist);
                score = Mathf.RoundToInt(ratio * 100);
            }
            // Cursor bên phải Danger
            else if (cursorCenter > dangerWorld.xMax)
            {
                float dist = cursorCenter - dangerWorld.xMax;
                float maxDist = barRight - dangerWorld.xMax;
                float ratio = 1f - Mathf.Clamp01(dist / maxDist);
                score = Mathf.RoundToInt(ratio * 100);
            }

            scoreText.text = score.ToString();
            startButton.SetActive(true);

            PlayerShoot shoot = FindObjectOfType<PlayerShoot>();
            shoot.ShootAtTarget();

            //aimation shoot
            animator.SetTrigger("Shoot"); 
        }
    }

    Rect GetWorldRect(RectTransform rt)
    {
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        // Chuyển về Rect (xMin, yMin, width, height)
        return new Rect(corners[0].x, corners[0].y,
                        corners[2].x - corners[0].x,
                        corners[2].y - corners[0].y);
    }
    public void ResetBar()
    {
        // Cho phép cursor di chuyển lại
        isStopped = false;

        // Reset vị trí con trỏ về đầu (giữa thanh chẳng hạn)
        cursor.anchoredPosition = new Vector2(-bar.rect.width / 2f, 0);
        movingRight = true;

        // Có thể reset thêm những thứ khác, ví dụ:
        // - Score hiển thị trên UI
        scoreText.text = null;
        // - Màu sắc con trỏ
        // - Trạng thái "thua"
        Debug.Log("🔄 Reset xong, chơi lại!");
    }
}
