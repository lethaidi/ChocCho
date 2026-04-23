using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InforSceneManager : MonoBehaviour
{
    public static InforSceneManager Instance;
    public GameObject levelSceneChoose;
    private InforScene[] allScenes;

    void Awake()
    {
        Instance = this;
        allScenes = FindObjectsOfType<InforScene>();
    }

    public void Choose(InforScene chosenScene)
    {
        foreach (var scene in allScenes)
        {
            // Tắt hết panel
            scene.levelPanel.SetActive(false);
        }

        // Bật panel của scene được chọn
        chosenScene.levelPanel.SetActive(true);
    }

    public void NotChoose()
    {
        foreach (var scene in allScenes)
        {
            // Tắt hết panel
            scene.levelPanel.SetActive(false);
        }
    }
}

