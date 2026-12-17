using UnityEngine;

public class TreasureShop : MonoBehaviour
{
    public CoinManager coinManager;
    public GameObject treasure;
    public int treasurePrice = 20;

    public void BuyTreasure()
    {
        if (coinManager.coins >= treasurePrice)
        {
            coinManager.coins -= treasurePrice;
            coinManager.UpdateUI();

            treasure.SetActive(true);

            Debug.Log("Treasure purchased!");
        }
        else
        {
            Debug.Log("You need 20 coins!");
        }
    }
}