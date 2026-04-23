using System.Collections;
using UnityEngine;

public class ChangeInterface : MonoBehaviour
{
    public RectTransform mainInterface;  // Đổi sang RectTransform
    public float Yoffset;
    public Vector2 currentPos;
    public float moveDuration = 0.5f;

    void Start()
    {
        if (mainInterface != null)
        {
            currentPos = mainInterface.anchoredPosition; // lấy anchoredPosition
        }
    }

    public void Change()
    {
        if (mainInterface != null)
        {
            Vector2 targetPos = new Vector2(currentPos.x, currentPos.y + Yoffset);
            StartCoroutine(MoveToPosition(targetPos));
        }
    }

    private IEnumerator MoveToPosition(Vector2 targetPos)
    {
        Vector2 startPos = mainInterface.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / moveDuration);

            mainInterface.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        mainInterface.anchoredPosition = targetPos;
    }
}
