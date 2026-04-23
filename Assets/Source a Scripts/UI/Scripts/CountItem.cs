using UnityEngine;
using TMPro;

public class CountBoneItem : MonoBehaviour
{
    public TextMeshProUGUI countText;
    public int count = 0;
    private int lastCount;
    public GameObject item;
    public bool isHoldItem = false;

    void Start()
    {
        lastCount = count;
        UpdateCountText();
    }

    void Update()
    {
        if (item == null)
        {
            item = GameObject.FindWithTag("BoneItem");
            if (item != null)
                item.SetActive(false);
        }
        if (lastCount != count)
        {
            lastCount = count;
            UpdateCountText();
        }
    }

    void UpdateCountText()
    {
        if (countText != null)
            countText.text = count.ToString();
    }
    public void NotHandleItem()
    {
        if (item == null) return;
        item.SetActive(false);
        isHoldItem = false;
    }
    public void PlayerHoldItem()
    {
        if (item == null) return;

        // Nếu đang cầm ấn cái nữa thì bỏ xuống
        if (isHoldItem)
        {
            NotHandleItem();
            return;
        }

        // Nếu không có xương nào đang cầm
        if (count <= 0)
        {
            NotHandleItem();
            return;
        }

        // Cầm item trên tay
        item.SetActive(true);
        isHoldItem = true;
    }
}
