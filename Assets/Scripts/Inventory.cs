using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public List<string> playerInv = new List<string> (5);
    public List<GameObject> UICard = new List<GameObject> (5);
    public List<GameObject> PhysicalCard = new List<GameObject>(5);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var item in UICard)
        {
            if(item.activeSelf)
            {
                //print(item.name);
                item.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*public void AddCard(int cardNum, string cardName)
    {
        playerInv[cardNum] = cardName;
        UICard[cardNum].SetActive(true);
    }*/

    public void AddCardToInv(string cardName)
    {
        playerInv.Add(cardName);
        for(int i = 0; i < playerInv.Count; i++)
        {
            if (playerInv[i] == cardName)
            {
                if(i >= 1)
                {
                    UICard[(i - 1)].SetActive(false);
                    playerInv.RemoveAt((i - 1));
                    PhysicalCard[(i - 1)].SetActive(true);
                    PhysicalCard[(i - 1)].transform.position = this.transform.position;
                }
            }
        }
    }
}
