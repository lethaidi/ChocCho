using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CamManager : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    public CinemachineVirtualCamera introCam;
    public CinemachineVirtualCamera timingBarCam;
    public CinemachineVirtualCamera gameplayCam;
    public CinemachineVirtualCamera shootingCam;
    public GameObject  GamePlayUI, TimingBar1;
    public bool isPlay = false;

    [Header("Animate")]
    public Animator animator;

    void Awake()
    {
        //Spawn player
        if (playerPrefab != null && playerSpawnPoint != null)
        {
            Instantiate(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation);
        }
        introCam.Priority = 10;
        timingBarCam.Priority = 0;
        gameplayCam.Priority = 0;
        shootingCam.Priority = 0;

        StartCoroutine(changeFirstCam());
    }
    void Update()
    {
        if (animator == null)
        {
            animator = GameObject.FindWithTag("PlayerAnimate").GetComponent<Animator>();
        }
    }
    public void StartRun()
    {
        isPlay = true;

        introCam.Priority = 0;
        shootingCam.Priority = 0;

        // tăng priority của gameplay
        gameplayCam.Priority = 20;

        TimingBar1.SetActive(false);
        GamePlayUI.SetActive(true);

        animator.SetTrigger("Iddle");

        // tìm kiếm bossdog
        GameObject bossDog = GameObject.FindGameObjectWithTag("BossDog");
        DogControl dogControl = bossDog.GetComponent<DogControl>();
        if (dogControl != null)
        {
            StartCoroutine(dogControl.SpawnAllyLoop(10f));
        }
    }
    public void SwitchToMenu()
    {
        isPlay = false;
        // tăng priority của intro
        introCam.Priority = 20;
        // giảm priority của gameplay
        gameplayCam.Priority = 0;
        GamePlayUI.SetActive(false);
    }
    
    public void Quit()
    {
        Application.Quit();
    }
    public void Shooting()
    {
        shootingCam.Priority = 30;
    }
    IEnumerator changeFirstCam()
    {        
        yield return new WaitForSeconds(2f);
        // tăng priority của timing bar
        timingBarCam.Priority = 20;
        // giảm priority của intro
        introCam.Priority = 0;

        GamePlayUI.SetActive(false);
        TimingBar1.SetActive(true);

        TimingBar timingBar = FindObjectOfType<TimingBar>();
        timingBar.ResetBar();
    }
}
