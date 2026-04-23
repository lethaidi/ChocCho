using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHide : MonoBehaviour
{
    public TrashBins trashBin;
    public bool isHidden = false;
    public GameObject hideButton, unhideButton;
    public GameObject player;

    void Update()
    {
        if (hideButton == null || unhideButton == null)
        {
            hideButton = GameObject.FindWithTag("HideButton");
            unhideButton = GameObject.FindWithTag("UnhideButton");
            //truyen su kien vao 2 nut
            hideButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(Hide);            
            unhideButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(Unhide);
           
            hideButton.SetActive(false);
            unhideButton.SetActive(false);
        }

        if (trashBin != null )
        {
            if (!isHidden)
            {
                hideButton.SetActive(true);
                unhideButton.SetActive(false);
            }
            else
            {
                hideButton.SetActive(false);
                unhideButton.SetActive(true);
            }
        }
        else
        {
            hideButton.SetActive(false);
            unhideButton.SetActive(false);
        }
    }
    public void ConditionHide(TrashBins hideSpot)
    {
        trashBin = hideSpot;
    }

    public void Hide()
    {
        isHidden = true;
        player.SetActive(false);
        trashBin.isHideSpot = true;
        
    }

    public void Unhide()
    {
        isHidden = false;
        player.SetActive(true);
        trashBin.isHideSpot = false;
    }

    public bool IsHiding()
    {
        return isHidden;
    }
}
