using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public InforScene inforScene;
    public string lastScene;
    public GameObject startScene, quitWaveButton, noticeNullWave, outWaveBut;
    public GameObject[] wavePrefab;    
    public InforSceneManager inforSceneManager;
    public IncomeCount boneIncome;
    public OtherInterfaceButton otherInterfaceButton;
    public int expReward;
    public PlayerLevel playerLevel;

    void Start()
    {
        expReward = 0;
    }

    void Update()
    {  
        if (expReward != 0)
        {
            playerLevel.AddExp(expReward);
            expReward = 0;
        }

        //kiểm tra màn chơi có thay đổi không
        if (lastScene != inforScene.sceneName)
        {
            lastScene = inforScene.sceneName;
        }
        if(quitWaveButton == null)
        {
            quitWaveButton = GameObject.FindWithTag("OutWave");
            //add sự kiện cho nút thoát wave
            if (quitWaveButton != null)
            {
                quitWaveButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OutWave);
            }
        }
        if (outWaveBut == null)
        {
            GameObject[] outWaveButtons = GameObject.FindGameObjectsWithTag("OutWaveBut");
            foreach (GameObject buttonObj in outWaveButtons)
            {
                UnityEngine.UI.Button btn = buttonObj.GetComponent<UnityEngine.UI.Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners(); // tránh bị add nhiều lần
                    btn.onClick.AddListener(OutWave);
                }
            }
        }

    }
    public void Play()
    {
        //kiểm tra có wave không
        if (inforScene == null)
        {
            noticeNullWave.SetActive(true);
            return;
        }
        //spawn wave
        foreach (GameObject wave in wavePrefab)
        {
            if (wave.name == inforScene.sceneName)
            {
                //spawn theo vị trí prefab
                Instantiate(wave, wave.transform.position, wave.transform.rotation);

                startScene.SetActive(false);
            }
        }
    }

    public void ExitNoticeNullWave()
    {
        noticeNullWave.SetActive(false);
    }

    public void OutWave()
    {
        //xóa các object trong wave
        GameObject[] waveObject = GameObject.FindGameObjectsWithTag("Wave");
        foreach (GameObject wave in waveObject)
        {
            Destroy(wave);
        }

        quitWaveButton = null;
        startScene.SetActive(true);

        // active true cái bảng level
        if (inforSceneManager != null && inforSceneManager.levelSceneChoose != null)
        {
            Transform parent = inforSceneManager.levelSceneChoose.transform.parent;
            if (parent != null)
                parent.gameObject.SetActive(true);
        }

        Time.timeScale = 1f;
        BoneAward();
    }

    void BoneAward()
    {
        CountBoneItem countBoneItem = FindObjectOfType<CountBoneItem>();
        boneIncome.income += countBoneItem.count;
    }
}
