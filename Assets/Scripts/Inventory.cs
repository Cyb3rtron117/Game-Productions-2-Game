using UnityEngine;

public class Inventory : MonoBehaviour
{
    public string[] playerInv = new string[7];


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddCard(int cardNum, string cardName)
    {
        playerInv[cardNum] = cardName;
    }
}
