using UnityEngine;
using UnityEngine.UI; // cần để dùng Button

public class BoneCollect : MonoBehaviour
{
    public GameObject collectIcon; // icon UI (Button)
    public ButtonScript collectIconScript;
    void Start()
    {
        // Nếu chưa gán trong Inspector thì tìm trong scene
        if (collectIcon == null)
        {
            collectIcon = GameObject.FindGameObjectWithTag("CollectIcon");
            collectIconScript = collectIcon.GetComponent<ButtonScript>(); 
        }
    }

    public void Collect()
    {
        collectIconScript.button.SetActive(false);

        // Cập nhật tiến độ nhiệm vụ
        CollectTasks collectTask = FindObjectOfType<CollectTasks>();
        CountBoneItem countBoneItem = FindObjectOfType<CountBoneItem>();

        if (countBoneItem != null)
        {
            countBoneItem.count++;
        }

        if (collectTask != null)
        {
            collectTask.UpdateProgress();
        }

        DestroyDebugger.SafeDestroy(this.gameObject); // vẫn chính object này
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && collectIcon != null)
        {
            collectIconScript.button.SetActive(true);

            // Gắn sự kiện vào button
            Button btn = collectIcon.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(Collect);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && collectIcon != null)
        {
            collectIconScript.button.SetActive(false);

            // Xóa sự kiện để tránh bị gọi khi ra khỏi vùng
            Button btn = collectIcon.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
            }
        }
    }
}
