using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinManager : MonoBehaviour
{
    public GameObject winPanel;

    public void ShowWinPanel()
    {
        StartCoroutine(waitWin());
    }

    IEnumerator waitWin()
    {
        winPanel.SetActive(true);
        yield return new WaitForSeconds(3f);
        Time.timeScale = 0f; // Tạm dừng trò chơi
    }
}
