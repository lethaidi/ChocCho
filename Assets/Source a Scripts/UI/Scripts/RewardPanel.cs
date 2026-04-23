using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardPanel : MonoBehaviour
{
    public GameObject panel;

    public void ClosePanel()
    {
        DeleteCard();
        panel.SetActive(false);
    }

    public void OpenPanel()
    {
        panel.SetActive(true);
    }

    void DeleteCard()
    {
        GameObject[] allCards = GameObject.FindGameObjectsWithTag("Card");
        foreach (GameObject card in allCards)
        {
            Destroy(card);
        }

        GameObject[] allChests = GameObject.FindGameObjectsWithTag("Chest");
        foreach (GameObject chest in allChests)
        {
            Destroy(chest);
        }
    }
}
