using UnityEngine;

public class Inventory : MonoBehaviour
{
    public string[] playerInv = new string[7];
    public GameObject[] UICard = new GameObject[7];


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

    public void AddCard(int cardNum, string cardName)
    {
        playerInv[cardNum] = cardName;
        UICard[cardNum].SetActive(true);
    }
}
