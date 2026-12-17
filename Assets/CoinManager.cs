using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int coins = 0;
    public TMP_Text coinText;

    void Start()
    {
        UpdateUI();
    }

    public void AddCoin()
    {
        coins++;
        UpdateUI();
    }

    public void UpdateUI()
    {
        coinText.text = "Diamonds: " + coins;
    }
}