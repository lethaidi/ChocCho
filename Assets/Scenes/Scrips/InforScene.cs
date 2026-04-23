using UnityEngine;
using UnityEngine.EventSystems;

public class InforScene : MonoBehaviour
{
    public string sceneName;
    public GameObject levelPanel, shadow;
    public TaskValue taskValue1, taskValue2, taskValue3;
    public InforSceneManager inforSceneManager;

    public void Level1()
    {
        taskValue1.taskCount = 10;
        taskValue1.SaveTaskCount();

        taskValue2.taskCount = 5;
        taskValue2.SaveTaskCount();

        taskValue3.taskCount = 300;
        taskValue3.SaveTaskCount();

        // ẩn level panel
        levelPanel.SetActive(false);

        // lấy chính Button vừa click
        GameObject clickedBtn = EventSystem.current.currentSelectedGameObject;
        inforSceneManager.levelSceneChoose = clickedBtn;
    }

    public void Level2()
    {
        taskValue1.taskCount = 15;
        taskValue1.SaveTaskCount();

        taskValue2.taskCount = 10;
        taskValue2.SaveTaskCount();

        taskValue3.taskCount = 420;
        taskValue3.SaveTaskCount();
        // ẩn level panel
        levelPanel.SetActive(false);

        //lấy chính Button vừa click
        GameObject clickedBtn = EventSystem.current.currentSelectedGameObject;
        inforSceneManager.levelSceneChoose = clickedBtn;
    }

    public void Level3()
    {
        taskValue1.taskCount = 20;
        taskValue1.SaveTaskCount();

        taskValue2.taskCount = 15;
        taskValue2.SaveTaskCount();

        taskValue3.taskCount = 600;
        taskValue3.SaveTaskCount();
        // ẩn level panel
        levelPanel.SetActive(false);

        //lấy chính Button vừa click
        GameObject clickedBtn = EventSystem.current.currentSelectedGameObject;
        inforSceneManager.levelSceneChoose = clickedBtn;
    }

    public void ChooseWave()
    {
        // gọi manager
        InforSceneManager.Instance.Choose(this);

        // có thể set sceneController nếu cần
        SceneController sceneController = FindObjectOfType<SceneController>();
        if (sceneController != null)
        {
            sceneController.inforScene = this;
            sceneController.lastScene = sceneName;
        }
        //hiển thi shadow
        shadow.SetActive(true);
    }

    public void NotChooseWave()
    {
        InforSceneManager.Instance.NotChoose();

        // set không có sceneController nào load

        SceneController sceneController = FindObjectOfType<SceneController>();
        if (sceneController != null)
        {
            sceneController.inforScene = null;
            sceneController.lastScene = null;
        }
        //ẩn shadow
        shadow.SetActive(false);
    }
}
