using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingButton : MonoBehaviour
{
    public GameObject settingPanel;

    public void Onclick()
    {
        settingPanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Close()
    {
        settingPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}
