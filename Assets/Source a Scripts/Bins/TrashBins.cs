using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashBins : MonoBehaviour
{
    public PlayerHide playerHide;
    public bool isHideSpot = false;
    void Update()
    {
        if(playerHide == null)
        {
            playerHide = FindObjectOfType<PlayerHide>();
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerHide != null)
            {
                playerHide.ConditionHide(this);
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerHide != null)
            {
                playerHide.ConditionHide(null);
            }
        }
    } 
}
