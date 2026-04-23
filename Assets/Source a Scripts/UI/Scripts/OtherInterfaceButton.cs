using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OtherInterfaceButton : MonoBehaviour
{
    public List<Animator> buttonAnimators;

    void OnEnable()
    {
        // Reset hoàn toàn animator về default state
        foreach (var anim in buttonAnimators)
        {
            if (anim != null)
            {
                anim.Rebind();     // reset lại tất cả parameter + state
                anim.Update(0f);   // ép áp dụng ngay lập tức
                anim.SetBool("isSelect", false);
            }
        }

        // Ép nút Home mặc định là true
        if (buttonAnimators.Count > 0 && buttonAnimators[0] != null)
            buttonAnimators[0].SetBool("isSelect", true);
    }

    // Gọi hàm này khi 1 nút được bấm
    public void OnButtonClicked(int index)
    {
        for (int i = 0; i < buttonAnimators.Count; i++)
        {
            if (buttonAnimators[i] != null)
                buttonAnimators[i].SetBool("isSelect", false);
        }

        ChangeInterface changeInterface = buttonAnimators[index].GetComponent<ChangeInterface>();
        if (changeInterface != null)
        {
            changeInterface.Change();
        }

        // Bật cái được chọn
        if (buttonAnimators[index] != null)
            buttonAnimators[index].SetBool("isSelect", true);
    }
}
    