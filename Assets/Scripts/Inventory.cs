using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public string playerInv;

    public GameObject CardHeld;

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

    public void AddCardToInv(string cardName, GameObject card)
    {
        playerInv = cardName;
        CardHeld = card;

        print(playerInv + " , " + CardHeld);
    }
}
